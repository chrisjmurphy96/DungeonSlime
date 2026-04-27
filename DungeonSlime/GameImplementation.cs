using System;
using System.Security;
using DungeonSlime.Scenes;
using Gum.Forms.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using MonoGameGum;
using MonoGameLibrary;
using MonoGameLibrary.Audio;
using MonoGameLibrary.Graphics;
using MonoGameLibrary.Input;

namespace DungeonSlime;

/// <summary>
/// Right now the Sprite animation isn't frame rate dependent,
/// but the speed of the bat and the slime are. We would want to
/// switch to delta time instead. Think "unit(s) of movement per time"
/// instead of "unit(s) movement per frame". An actual speed.
/// </summary>
public class GameImplementation : Core
{
    // The background theme song.
    private Song _themeSong;

    private GumService GumUI => GumService.Default;

    public GameImplementation() : base(title: "Dungeon Slime", width: 1280, height: 720, fullScreen: false)
    {
        // By default MonoGame tries to run at 60 fps. If you want to allow other framerates,
        // you have to set `IsFixedTimeStep` to false
        // https://jgke.fi/blog/monogame-unlimited-fps-with-fixed-update/
    }

    protected override void Initialize()
    {   
        base.Initialize();
    }

    protected override void LoadContent()
    {
        // Load the background theme music.
        _themeSong = Content.Load<Song>("audio/theme");

        // Start playing the background music.
        Audio.PlaySong(_themeSong);

        InitializeGum();

        GameScene gameScene = new (Content, Audio, Exit, GraphicsDevice, Input, SpriteBatch);
        TitleScene titleScene = new (Content, Input, GraphicsDevice, SpriteBatch, Audio);
        gameScene.ChangeToTitleScene = () =>
        {
            ExitOnEscape = true;
            ChangeScene(titleScene);
        };
        titleScene.ChangeToGameScene = () => 
        {
            ExitOnEscape = false;
            ChangeScene(gameScene);
        };
        // Start the game with the title scene.
        ExitOnEscape = true;
        ChangeScene(titleScene);
    }

    private void InitializeGum()
    {
        GumUI.Initialize(this);

        if (GumUI.ContentLoader is null)
            throw new Exception("ContentLoader is null for GumUI. Panic!");
        // Tell the Gum service which content manager to use. We will tell it to
        // use the global content manager from our Core.
        GumUI.ContentLoader.XnaContentManager = Content;

        // Register keyboard input for UI control.
        FrameworkElement.KeyboardsForUiControl.Add(GumUI.Keyboard);

        // Register gamepad input for Ui control.
        FrameworkElement.GamePadsForUiControl.AddRange(GumUI.Gamepads);

        // Customize the tab reverse UI navigation to also trigger when the keyboard
        // Up arrow key is pushed.
        FrameworkElement.TabReverseKeyCombos.Add(new KeyCombo() { PushedKey = Keys.Up });

        // Customize the tab UI navigation to also trigger when the keyboard
        // Down arrow key is pushed.
        FrameworkElement.TabKeyCombos.Add(new KeyCombo() { PushedKey = Keys.Down });

        // The assets created for the UI were done so at 1/4th the size to keep the size of the
        // texture atlas small.  So we will set the default canvas size to be 1/4th the size of
        // the game's resolution then tell gum to zoom in by a factor of 4.
        GumUI.CanvasWidth = GraphicsDevice.PresentationParameters.BackBufferWidth / 4.0f;
        GumUI.CanvasHeight = GraphicsDevice.PresentationParameters.BackBufferHeight / 4.0f;
        GumUI.Renderer.Camera.Zoom = 4.0f;
    }
}