using System;
using DungeonSlime.UI;
using Gum.Forms.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using MonoGameGum;
using MonoGameGum.GueDeriving;
using MonoGameLibrary.Audio;
using MonoGameLibrary.Graphics;
using MonoGameLibrary.Input;
using MonoGameLibrary.Scenes;

namespace DungeonSlime.Scenes;

public class TitleScene(
    ContentManager contentManager,
    InputManager inputManager,
    GraphicsDevice graphicsDevice,
    SpriteBatch spriteBatch,
    AudioController audioController) : Scene(contentManager)
{
    private InputManager InputManager => inputManager;
    public Action ChangeToGameScene { get; set; } = () => throw new NotImplementedException();
    private GraphicsDevice GraphicsDevice => graphicsDevice;
    private SpriteBatch SpriteBatch => spriteBatch;
    private AudioController Audio => audioController;

    private const string DUNGEON_TEXT = "Dungeon";
    private const string SLIME_TEXT = "Slime";
    private static readonly Color DROPSHADOW_COLOR = Color.Black * 0.5f;

    // The font to use to render normal text.
    private SpriteFont _font;

    // The font used to render the title text.
    private SpriteFont _font5x;

    // The position to draw the dungeon text at.
    private Vector2 _dungeonTextPos;

    // The origin to set for the dungeon text.
    private Vector2 _dungeonTextOrigin;

    // The position to draw the slime text at.
    private Vector2 _slimeTextPos;

    // The origin to set for the slime text.
    private Vector2 _slimeTextOrigin;

    // The texture used for the background pattern.
    private Texture2D _backgroundPattern;

    // The destination rectangle for the background pattern to fill.
    private Rectangle _backgroundDestination;

    // The offset to apply when drawing the background pattern so it appears to
    // be scrolling.
    // This could probably be done as a Point directly, I'm not sure why
    // we made this a vector?
    private Vector2 _backgroundOffset = Vector2.Zero;

    // The speed that the background pattern scrolls.
    private const float SCROLL_SPEED = 50.0f;

    private SoundEffect _uiSoundEffect;
    private Panel _titleScreenButtonsPanel;
    private Panel _optionsPanel;
    // private Button _optionsButton;
    // private Button _optionsBackButton;

    // The options button used to open the options menu.
    private AnimatedButton _optionsButton;

    // The back button used to exit the options menu back to the title menu.
    private AnimatedButton _optionsBackButton;

    // Reference to the texture atlas that we can pass to UI elements when they
    // are created.
    private TextureAtlas _atlas;

    public override void LoadContent()
    {
        // Load the font for the standard text.
        _font = LoadAsset<SpriteFont>("fonts/04B_30", (assetName) => Content.Load<SpriteFont>(assetName));

        // Load the font for the title text.
        _font5x = LoadAsset<SpriteFont>("fonts/04B_30_5x", (assetName) => Content.Load<SpriteFont>(assetName));

        // Set the position and origin for the Dungeon text.
        Vector2 size = _font5x.MeasureString(DUNGEON_TEXT);
        _dungeonTextPos = new Vector2(640, 100);
        _dungeonTextOrigin = size * 0.5f;

        // Set the position and origin for the Slime text.
        size = _font5x.MeasureString(SLIME_TEXT);
        _slimeTextPos = new Vector2(757, 207);
        _slimeTextOrigin = size * 0.5f;

        // Load the background pattern texture.
        _backgroundPattern = LoadAsset<Texture2D>("images/background-pattern", assetName => Content.Load<Texture2D>(assetName));

        // Load the sound effect to play when ui actions occur.
        _uiSoundEffect = LoadAsset<SoundEffect>("audio/ui", assetName => Content.Load<SoundEffect>(assetName));

        _atlas = LoadAsset<TextureAtlas>("images/atlas-definition.xml", assetName => Content.LoadTextureAtlas(assetName));

        // Set the background pattern destination rectangle to fill the entire
        // screen background.
        _backgroundDestination = GraphicsDevice.PresentationParameters.Bounds;

        InitializeUI();
    }

    public override void UnloadContent()
    {
        GumService.Default.Root.Children.Clear();
        base.UnloadContent();
    }

    public override void Update(GameTime gameTime)
    {
        // Update the offsets for the background pattern wrapping so that it
        // scrolls down and to the right.
        float offset = SCROLL_SPEED * (float)gameTime.ElapsedGameTime.TotalSeconds;
        _backgroundOffset.X -= offset;
        _backgroundOffset.Y -= offset;

        // Ensure that the offsets do not go beyond the texture bounds so it is
        // a seamless wrap.
        _backgroundOffset.X %= _backgroundPattern.Width;
        _backgroundOffset.Y %= _backgroundPattern.Height;

        GumService.Default.Update(gameTime);
    }

    public override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(new Color(32, 40, 78, 255));

        // Draw the background pattern first using the PointWrap sampler state.
        SpriteBatch.Begin(samplerState: SamplerState.PointWrap);
        SpriteBatch.Draw(_backgroundPattern, _backgroundDestination, new Rectangle(_backgroundOffset.ToPoint(), _backgroundDestination.Size), Color.White * 0.5f);
        SpriteBatch.End();

        if (_titleScreenButtonsPanel.IsVisible)
        {
            // Begin the sprite batch to prepare for rendering.
            SpriteBatch.Begin(samplerState: SamplerState.PointClamp);
            DrawStringWithDropShadow(_font5x, DUNGEON_TEXT, _dungeonTextPos, Color.White, 0.0f, _dungeonTextOrigin, 1.0f, SpriteEffects.None, 1.0f);
            DrawStringWithDropShadow(_font5x, SLIME_TEXT, _slimeTextPos, Color.White, 0.0f, _slimeTextOrigin, 1.0f, SpriteEffects.None, 1.0f);
            SpriteBatch.End();
        }

        GumService.Default.Draw();
    }

    /// <summary>
    /// Quite possible this would be a nice <see cref="SpriteBatch" /> extension, but for now leaving this here.
    /// </summary>
    private void DrawStringWithDropShadow(
        SpriteFont spriteFont,
        string text,
        Vector2 position,
        Color color,
        float rotation,
        Vector2 origin,
        float scale,
        SpriteEffects spriteEffects,
        float layerDepth)
    {
        // draw the dropshadow first. Then the regular text will render over it.
        SpriteBatch.DrawString(spriteFont, text, position + new Vector2(10, 10), DROPSHADOW_COLOR, rotation, origin, scale, spriteEffects, layerDepth);
        // draw the regular text
        SpriteBatch.DrawString(spriteFont, text, position, color, rotation, origin, scale, spriteEffects, layerDepth);
    }

    private void CreateTitlePanel()
    {
        // Create a container to hold all of our buttons
        _titleScreenButtonsPanel = new Panel();
        _titleScreenButtonsPanel.Dock(Gum.Wireframe.Dock.Fill);

        AnimatedButton startButton = new(_atlas);
        startButton.Anchor(Gum.Wireframe.Anchor.BottomLeft);
        startButton.X = 50;
        startButton.Y = -12;
        startButton.Width = 70;
        startButton.Text = "Start";
        startButton.Click += (_, _) => HandleStartClicked();
        _titleScreenButtonsPanel.AddChild(startButton);

        _optionsButton = new AnimatedButton(_atlas);
        _optionsButton.Anchor(Gum.Wireframe.Anchor.BottomRight);
        _optionsButton.X = -50;
        _optionsButton.Y = -12;
        _optionsButton.Width = 70;
        _optionsButton.Text = "Options";
        _optionsButton.Click += (_, _) => HandleOptionsClicked();
        _titleScreenButtonsPanel.AddChild(_optionsButton);

        startButton.IsFocused = true;
    }

    private void HandleStartClicked()
    {
        // A UI interaction occurred, play the sound effect
        Audio.PlaySoundEffect(_uiSoundEffect);

        // Change to the game scene to start the game.
        ChangeToGameScene();
    }

    private void HandleOptionsClicked()
    {
        // A UI interaction occurred, play the sound effect
        Audio.PlaySoundEffect(_uiSoundEffect);
        
        // Swap active panels
        _titleScreenButtonsPanel.RemoveFromRoot();
        _optionsPanel.AddToRoot();

        // Give the back button on the options panel focus.
        _optionsBackButton.IsFocused = true;
    }

    private void CreateOptionsPanel()
    {
        _optionsPanel = new Panel();
        _optionsPanel.Dock(Gum.Wireframe.Dock.Fill);

        TextRuntime optionsText = new()
        {
            X = 10,
            Y = 10,
            Text = "OPTIONS",
            UseCustomFont = true,
            FontScale = 0.5f,
            CustomFontFile = @"fonts/04b_30.fnt"
        };
        _optionsPanel.AddChild(optionsText);

        OptionsSlider musicSlider = new(_atlas);
        musicSlider.Anchor(Gum.Wireframe.Anchor.Top);
        musicSlider.Name = "MusicSlider";
        musicSlider.Text = "MUSIC";
        musicSlider.Y = 30f;
        musicSlider.Minimum = 0;
        musicSlider.Maximum = 1;
        musicSlider.Value = Audio.SongVolume;
        musicSlider.SmallChange = .1;
        musicSlider.LargeChange = .2;
        musicSlider.ValueChanged += HandleMusicSliderValueChanged;
        musicSlider.ValueChangeCompleted += (_, _) => HandleMusicSliderValueChangeCompleted();
        _optionsPanel.AddChild(musicSlider);

        OptionsSlider sfxSlider = new(_atlas);
        sfxSlider.Anchor(Gum.Wireframe.Anchor.Top);
        sfxSlider.Name = "SfxSlider";
        sfxSlider.Text = "SFX";
        sfxSlider.Y = 93;
        sfxSlider.Minimum = 0;
        sfxSlider.Maximum = 1;
        sfxSlider.Value = Audio.SoundEffectVolume;
        sfxSlider.SmallChange = .1;
        sfxSlider.LargeChange = .2;
        sfxSlider.ValueChanged += HandleSfxSliderChanged;
        sfxSlider.ValueChangeCompleted += (_, _) => HandleSfxSliderChangeCompleted();
        _optionsPanel.AddChild(sfxSlider);

        _optionsBackButton = new AnimatedButton(_atlas);
        _optionsBackButton.Anchor(Gum.Wireframe.Anchor.BottomRight);
        _optionsBackButton.Text = "BACK";
        _optionsBackButton.X = -28f;
        _optionsBackButton.Y = -10f;
        _optionsBackButton.Click += (_, _) => HandleOptionsButtonBack();
        _optionsPanel.AddChild(_optionsBackButton);
    }

    private void HandleSfxSliderChanged(object? sender, EventArgs args)
    {
        // Intentionally not playing the UI sound effect here so that it is not
        // constantly triggered as the user adjusts the slider's thumb on the
        // track.

        // Get a reference to the sender as a Slider.
        if (sender is not Slider slider)
            throw new ArgumentException($"{nameof(sender)} is not a valid {nameof(Slider)}");

        // Set the global sound effect volume to the value of the slider.;
        Audio.SoundEffectVolume = (float)slider.Value;
    }

    private void HandleSfxSliderChangeCompleted()
    {
        // Play the UI Sound effect so the player can hear the difference in audio.
        Audio.PlaySoundEffect(_uiSoundEffect);
    }

    private void HandleMusicSliderValueChanged(object? sender, EventArgs args)
    {
        // Intentionally not playing the UI sound effect here so that it is not
        // constantly triggered as the user adjusts the slider's thumb on the
        // track.

        // Get a reference to the sender as a Slider.
        if (sender is not Slider slider)
            throw new ArgumentException($"{nameof(sender)} is not a valid {nameof(Slider)}");

        // Set the global song volume to the value of the slider.
        Audio.SongVolume = (float)slider.Value;
    }

    private void HandleMusicSliderValueChangeCompleted()
    {
        // A UI interaction occurred, play the sound effect
        Audio.PlaySoundEffect(_uiSoundEffect);
    }

    private void HandleOptionsButtonBack()
    {
        // A UI interaction occurred, play the sound effect
        Audio.PlaySoundEffect(_uiSoundEffect);

        // Swap active panels
        _optionsPanel.RemoveFromRoot();
        _titleScreenButtonsPanel.AddToRoot();

        // Give the options button on the title panel focus since we are coming
        // back from the options screen.
        _optionsButton.IsFocused = true;
    }

    private void InitializeUI()
    {
        CreateTitlePanel();
        _titleScreenButtonsPanel.AddToRoot();
        CreateOptionsPanel();
    }
}
