using System;
using DungeonSlime.GameObjects;
using DungeonSlime.UI;
using Gum.DataTypes;
using Gum.Forms.Controls;
using Gum.Managers;
using Gum.Wireframe;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using MonoGameGum;
using MonoGameGum.GueDeriving;
using MonoGameLibrary;
using MonoGameLibrary.Audio;
using MonoGameLibrary.Graphics;
using MonoGameLibrary.Input;
using MonoGameLibrary.Scenes;

namespace DungeonSlime.Scenes;

public class GameScene(
    ContentManager contentManager,
    AudioController audioController,
    Action exitGame,
    GraphicsDevice graphicsDevice,
    InputManager inputManager,
    SpriteBatch spriteBatch) : Scene(contentManager)
{
    private AudioController Audio => audioController;
    private Action ExitGame => exitGame;
    private GraphicsDevice GraphicsDevice => graphicsDevice;
    private readonly GameController _gameController = new(inputManager);
    // private InputManager Input => inputManager;
    private SpriteBatch SpriteBatch => spriteBatch;
    public Action ChangeToTitleScene { get; set; } = () => throw new NotImplementedException();

    private enum GameState
    {
        Playing,
        Paused,
        GameOver
    }

    // Reference to the slime.
    private Slime _slime;

    // Reference to the bat.
    private Bat _bat;

    // Defines the tilemap to draw.
    private Tilemap _tilemap;

    // Defines the bounds of the room that the slime and bat are contained within.
    private Rectangle _roomBounds;

    // The sound effect to play when the slime eats a bat.
    private SoundEffect _collectSoundEffect;

    // The SpriteFont Description used to draw text.
    private SpriteFont _font;

    // Tracks the players score.
    private int _score;

    private GameSceneUI _ui;

    private GameState _state;

    // The grayscale shader effect.
    private Effect _grayscaleEffect;

    // The amount of saturation to provide the grayscale shader effect.
    private float _saturation = 1.0f;

    // The speed of the fade to grayscale effect.
    private const float FADE_SPEED = 0.02f;


    public override void Initialize()
    {
        base.Initialize();
    }

    public override void LoadContent()
    {
        // Create the texture atlas from the XML configuration file
        TextureAtlas atlas = LoadAsset<TextureAtlas>("images/atlas-definition.xml", assetName => Content.LoadTextureAtlas(assetName));

        // Create the tilemap from the XML configuration file.
        _tilemap = LoadAsset<Tilemap>("images/tilemap-definition.xml", assetName => Content.LoadTilemap(assetName));
        _tilemap.Scale = new Vector2(4.0f, 4.0f);

        // Create the animated sprite for the slime from the atlas.
        AnimatedSprite slimeAnimation = atlas.CreateAnimatedSprite("slime-animation");
        slimeAnimation.Scale = new Vector2(4.0f, 4.0f);

        // Create the slime.
        _slime = new Slime(slimeAnimation, SpriteBatch, _gameController);

        // Create the animated sprite for the bat from the atlas.
        AnimatedSprite batAnimation = atlas.CreateAnimatedSprite("bat-animation");
        batAnimation.Scale = new Vector2(4.0f, 4.0f);

        // Load the bounce sound effect for the bat.
        SoundEffect bounceSoundEffect = LoadAsset<SoundEffect>("audio/bounce", assetName => Content.Load<SoundEffect>(assetName));

        // Create the bat.
        _bat = new Bat(batAnimation, bounceSoundEffect, Audio, SpriteBatch);

        // Load the collect sound effect.
        _collectSoundEffect = LoadAsset<SoundEffect>("audio/collect", assetName => Content.Load<SoundEffect>(assetName));

        // Load the grayscale effect.
        _grayscaleEffect = LoadAsset<Effect>("effects/grayscaleEffect", assetName => Content.Load<Effect>(assetName));

        _roomBounds = GraphicsDevice.PresentationParameters.Bounds;
        _roomBounds.Inflate(-_tilemap.TileWidth, -_tilemap.TileHeight);

        _slime.BodyCollision += (_, _) => OnSlimeBodyCollision();

        // Initialize the user interface for the game scene.
        InitializeUI();

        // Initialize a new game to be played.
        InitializeNewGame();
    }

    private void InitializeUI()
    {
        // Create the game scene ui instance.
        _ui = new GameSceneUI(Content, Audio);

        // Subscribe to the events from the game scene ui.
        _ui.ResumeButtonClick += (_, _) => OnResumeButtonClicked();
        _ui.RetryButtonClick += (_, _) => OnRetryButtonClicked();
        _ui.QuitButtonClick += (_, _) => OnQuitButtonClicked();
    }

    private void OnResumeButtonClicked() => _state = GameState.Playing;

    private void OnRetryButtonClicked() => InitializeNewGame();

    private void OnQuitButtonClicked() => ChangeToTitleScene();

    private void InitializeNewGame()
    {
        // Calculate the position for the slime, which will be at the center
        // tile of the tile map.
        Vector2 slimePos = new()
        {
            X = (_tilemap.Columns / 2) * _tilemap.TileWidth,
            Y = (_tilemap.Rows / 2) * _tilemap.TileHeight
        };

        // Initialize the slime.
        _slime.Initialize(slimePos, _tilemap.TileWidth);

        // Initialize the bat.
        _bat.RandomizeVelocity();
        PositionBatAwayFromSlime();

        // Reset the score.
        _score = 0;
        _ui.UpdateScoreText(_score);

        // Set the game state to playing.
        _state = GameState.Playing;
    }


    public override void UnloadContent()
    {
        GumService.Default.Root.Children.Clear();
        base.UnloadContent();
    }

    public override void Update(GameTime gameTime)
    {
        // Ensure the UI is always updated.
        _ui.Update(gameTime);

        if (_state is not GameState.Playing)
        {
            // The game is in either a paused or game over state, so
            // gradually decrease the saturation to create the fading grayscale.
            _saturation = Math.Max(0.0f, _saturation - FADE_SPEED);
        }

        // If the game is in a game over state, immediately return back
        // here.
        if (_state is GameState.GameOver)
        {
            return;
        }

        // If the pause button is pressed, toggle the pause state.
        if (_gameController.Pause())
        {
            TogglePause();
        }

        // At this point, if the game is paused, just return back early.
        if (_state is GameState.Paused)
        {
            return;
        }

        // Update the slime.
        _slime.Update(gameTime);

        // Update the bat.
        _bat.Update(gameTime);

        // Perform collision checks.
        CollisionChecks();
    }

    private void CollisionChecks()
    {
        // Capture the current bounds of the slime and bat.
        Circle slimeBounds = _slime.GetBounds();
        Circle batBounds = _bat.GetBounds();

        // FIrst perform a collision check to see if the slime is colliding with
        // the bat, which means the slime eats the bat.
        if (slimeBounds.Intersects(batBounds))
        {
            // Move the bat to a new position away from the slime.
            PositionBatAwayFromSlime();

            // Randomize the velocity of the bat.
            _bat.RandomizeVelocity();

            // Tell the slime to grow.
            _slime.Grow();

            // Increment the score.
            _score += 100;

            // Update the score display on the UI.
            _ui.UpdateScoreText(_score);

            // Play the collect sound effect.
            Audio.PlaySoundEffect(_collectSoundEffect);
        }

        // Next check if the slime is colliding with the wall by validating if
        // it is within the bounds of the room.  If it is outside the room
        // bounds, then it collided with a wall which triggers a game over.
        if (slimeBounds.Top < _roomBounds.Top ||
        slimeBounds.Bottom > _roomBounds.Bottom ||
        slimeBounds.Left < _roomBounds.Left ||
        slimeBounds.Right > _roomBounds.Right)
        {
            GameOver();
            return;
        }

        // Finally, check if the bat is colliding with a wall by validating if
        // it is within the bounds of the room.  If it is outside the room
        // bounds, then it collided with a wall, and the bat should bounce
        // off of that wall.
        if (batBounds.Top < _roomBounds.Top)
        {
            _bat.Bounce(Vector2.UnitY);
        }
        else if (batBounds.Bottom > _roomBounds.Bottom)
        {
            _bat.Bounce(-Vector2.UnitY);
        }

        if (batBounds.Left < _roomBounds.Left)
        {
            _bat.Bounce(Vector2.UnitX);
        }
        else if (batBounds.Right > _roomBounds.Right)
        {
            _bat.Bounce(-Vector2.UnitX);
        }
    }

    private void PositionBatAwayFromSlime()
    {
        // Calculate the position that is in the center of the bounds
        // of the room.
        float roomCenterX = _roomBounds.X + _roomBounds.Width * 0.5f;
        float roomCenterY = _roomBounds.Y + _roomBounds.Height * 0.5f;
        Vector2 roomCenter = new(roomCenterX, roomCenterY);

        // Get the bounds of the slime and calculate the center position.
        Circle slimeBounds = _slime.GetBounds();
        Vector2 slimeCenter = new(slimeBounds.X, slimeBounds.Y);

        // Calculate the distance vector from the center of the room to the
        // center of the slime.
        Vector2 centerToSlime = slimeCenter - roomCenter;

        // Get the bounds of the bat.
        Circle batBounds =_bat.GetBounds();

        // Calculate the amount of padding we will add to the new position of
        // the bat to ensure it is not sticking to walls
        int padding = batBounds.Radius * 2;

        // Calculate the new position of the bat by finding which component of
        // the center to slime vector (X or Y) is larger and in which direction.
        Vector2 newBatPosition = Vector2.Zero;
        if (Math.Abs(centerToSlime.X) > Math.Abs(centerToSlime.Y))
        {
            // The slime is closer to either the left or right wall, so the Y
            // position will be a random position between the top and bottom
            // walls.
            newBatPosition.Y = Random.Shared.Next(
                _roomBounds.Top + padding,
                _roomBounds.Bottom - padding
            );

            if (centerToSlime.X > 0)
            {
                // The slime is closer to the right side wall, so place the
                // bat on the left side wall.
                newBatPosition.X = _roomBounds.Left + padding;
            }
            else
            {
                // The slime is closer ot the left side wall, so place the
                // bat on the right side wall.
                newBatPosition.X = _roomBounds.Right - padding * 2;
            }
        }
        else
        {
            // The slime is closer to either the top or bottom wall, so the X
            // position will be a random position between the left and right
            // walls.
            newBatPosition.X = Random.Shared.Next(
                _roomBounds.Left + padding,
                _roomBounds.Right - padding
            );

            if (centerToSlime.Y > 0)
            {
                // The slime is closer to the top wall, so place the bat on the
                // bottom wall.
                newBatPosition.Y = _roomBounds.Top + padding;
            }
            else
            {
                // The slime is closer to the bottom wall, so place the bat on
                // the top wall.
                newBatPosition.Y = _roomBounds.Bottom - padding * 2;
            }
        }

        // Assign the new bat position.
        _bat.Position = newBatPosition;
    }

    private void OnSlimeBodyCollision() => GameOver();

    private void TogglePause()
    {
        if (_state is GameState.GameOver)
            return;

        if (_state is GameState.Paused)
        {
            // We're now unpausing the game, so hide the pause panel.
            _ui.HidePausePanel();

            // And set the state back to playing.
            _state = GameState.Playing;
        }
        else
        {
            // We're now pausing the game, so show the pause panel.
            _ui.ShowPausePanel();

            // And set the state to paused.
            _state = GameState.Paused;

            // Set the grayscale effect saturation to 1.0f
            _saturation = 1.0f;
        }
    }

    private void GameOver()
    {
        // Show the game over panel.
        _ui.ShowGameOverPanel();

        // Set the game state to game over.
        _state = GameState.GameOver;

        // Set the grayscale effect saturation to 1.0f
        _saturation = 1.0f;
    }


    public override void Draw(GameTime gameTime)
    {
        // Clear the back buffer.
        GraphicsDevice.Clear(Color.CornflowerBlue);

        if (_state is not GameState.Playing)
        {
            _grayscaleEffect.Parameters["Saturation"].SetValue(_saturation);

            // Begin the sprite batch using the grayscale effect.
            SpriteBatch.Begin(samplerState: SamplerState.PointClamp, effect: _grayscaleEffect);
        }
        else
        {
            // Otherwise, just begin the sprite batch as normal.
            SpriteBatch.Begin(samplerState: SamplerState.PointClamp);
        }

        // Draw the tilemap
        SpriteBatch.Draw(_tilemap);

        // Draw the slime.
        _slime.Draw();

        // Draw the bat.
        _bat.Draw();

        // Always end the sprite batch when finished.
        SpriteBatch.End();

        // Draw the UI.
        _ui.Draw();
    }
}
