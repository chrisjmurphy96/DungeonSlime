using System;
using Gum.DataTypes;
using Gum.Managers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using MonoGameGum;
using Gum.Forms.Controls;
using MonoGameGum.GueDeriving;
using MonoGameLibrary;
using MonoGameLibrary.Graphics;
using MonoGameLibrary.Audio;

namespace DungeonSlime.UI;

public class GameSceneUI : ContainerRuntime
{
    // The string format to use when updating the text for the score display.
    private static readonly string s_scoreFormat = "SCORE: {0:D6}";
    private readonly AudioController _audioController;

    // The sound effect to play for auditory feedback of the user interface.
    private SoundEffect _uiSoundEffect;
    private TextureAtlas _textureAtlas;

    // The pause panel
    private Panel _pausePanel;

    // The resume button on the pause panel. Field is used to track reference so
    // focus can be set when the pause panel is shown.
    private AnimatedButton _resumeButton;

    // The game over panel.
    private Panel _gameOverPanel;

    // The retry button on the game over panel. Field is used to track reference
    // so focus can be set when the game over panel is shown.
    private AnimatedButton _retryButton;

    // The text runtime used to display the players score on the game screen.
    private TextRuntime _scoreText;

    /// <summary>
    /// Event invoked when the Resume button on the Pause panel is clicked.
    /// </summary>
    public event EventHandler ResumeButtonClick;

    /// <summary>
    /// Event invoked when the Quit button on either the Pause panel or the
    /// Game Over panel is clicked.
    /// </summary>
    public event EventHandler QuitButtonClick;

    /// <summary>
    /// Event invoked when the Retry button on the Game Over panel is clicked.
    /// </summary>
    public event EventHandler RetryButtonClick;


    public GameSceneUI(ContentManager contentManager, AudioController audioController)
    {
        _audioController = audioController;
        // The game scene UI inherits from ContainerRuntime, so we set its
        // doc to fill so it fills the entire screen.
        Dock(Gum.Wireframe.Dock.Fill);

        // Add it to the root element.
        this.AddToRoot();

        // Use that content manager to load the sound effect and atlas for the
        // user interface elements
        _uiSoundEffect = contentManager.Load<SoundEffect>("audio/ui");
        _textureAtlas = contentManager.LoadTextureAtlas("images/atlas-definition.xml");

        // Create the text that will display the players score and add it as
        // a child to this container.
        _scoreText = CreateScoreText();
        AddChild(_scoreText);

        // Create the Pause panel that is displayed when the game is paused and
        // add it as a child to this container
        _pausePanel = CreatePausePanel(_textureAtlas);
        AddChild(_pausePanel.Visual);

        // Create the Game Over panel that is displayed when a game over occurs
        // and add it as a child to this container
        _gameOverPanel = CreateGameOverPanel(_textureAtlas);
        AddChild(_gameOverPanel.Visual);
    }

    private static TextRuntime CreateScoreText()
    {
        TextRuntime text = new();
        text.Anchor(Gum.Wireframe.Anchor.TopLeft);
        text.WidthUnits = DimensionUnitType.RelativeToChildren;
        text.X = 20.0f;
        text.Y = 5.0f;
        text.UseCustomFont = true;
        text.CustomFontFile = @"fonts/04b_30.fnt";
        text.FontScale = 0.25f;
        text.Text = string.Format(s_scoreFormat, 0);

        return text;
    }

    private Panel CreatePausePanel(TextureAtlas atlas)
    {
        Panel panel = new();
        panel.Anchor(Gum.Wireframe.Anchor.Center);
        panel.WidthUnits = DimensionUnitType.Absolute;
        panel.HeightUnits = DimensionUnitType.Absolute;
        panel.Width = 264.0f;
        panel.Height = 70.0f;
        panel.IsVisible = false;

        TextureRegion backgroundRegion = atlas.GetRegion("panel-background");

        NineSliceRuntime background = new();
        background.Dock(Gum.Wireframe.Dock.Fill);
        background.Texture = backgroundRegion.Texture;
        background.TextureAddress = TextureAddress.Custom;
        background.TextureHeight = backgroundRegion.Height;
        background.TextureWidth = backgroundRegion.Width;
        background.TextureTop = backgroundRegion.SourceRectangle.Top;
        background.TextureLeft = backgroundRegion.SourceRectangle.Left;
        panel.AddChild(background);

        TextRuntime text = new()
        {
            Text = "PAUSED",
            UseCustomFont = true,
            CustomFontFile = "fonts/04b_30.fnt",
            FontScale = 0.5f,
            X = 10.0f,
            Y = 10.0f
        };
        panel.AddChild(text);

        _resumeButton = new AnimatedButton(atlas);
        _resumeButton.Anchor(Gum.Wireframe.Anchor.BottomLeft);
        _resumeButton.Text = "RESUME";
        _resumeButton.X = 9.0f;
        _resumeButton.Y = -9.0f;

        _resumeButton.Click += OnResumeButtonClicked;
        _resumeButton.GotFocus += (_, _) => OnElementGotFocus();

        panel.AddChild(_resumeButton);

        AnimatedButton quitButton = new(atlas);
        quitButton.Anchor(Gum.Wireframe.Anchor.BottomRight);
        quitButton.Text = "QUIT";
        quitButton.X = -9.0f;
        quitButton.Y = -9.0f;

        quitButton.Click += OnQuitButtonClicked;
        quitButton.GotFocus += (_, _) => OnElementGotFocus();

        panel.AddChild(quitButton);

        return panel;
    }

    private Panel CreateGameOverPanel(TextureAtlas atlas)
    {
        Panel panel = new();
        panel.Anchor(Gum.Wireframe.Anchor.Center);
        panel.WidthUnits = DimensionUnitType.Absolute;
        panel.HeightUnits = DimensionUnitType.Absolute;
        panel.Width = 264.0f;
        panel.Height = 70.0f;
        panel.IsVisible = false;

        TextureRegion backgroundRegion = atlas.GetRegion("panel-background");

        NineSliceRuntime background = new();
        background.Dock(Gum.Wireframe.Dock.Fill);
        background.Texture = backgroundRegion.Texture;
        background.TextureAddress = TextureAddress.Custom;
        background.TextureHeight = backgroundRegion.Height;
        background.TextureWidth = backgroundRegion.Width;
        background.TextureTop = backgroundRegion.SourceRectangle.Top;
        background.TextureLeft = backgroundRegion.SourceRectangle.Left;
        panel.AddChild(background);

        TextRuntime text = new()
        {
            Text = "GAME OVER",
            WidthUnits = DimensionUnitType.RelativeToChildren,
            UseCustomFont = true,
            CustomFontFile = "fonts/04b_30.fnt",
            FontScale = 0.5f,
            X = 10.0f,
            Y = 10.0f
        };
        panel.AddChild(text);

        _retryButton = new AnimatedButton(atlas);
        _retryButton.Anchor(Gum.Wireframe.Anchor.BottomLeft);
        _retryButton.Text = "RETRY";
        _retryButton.X = 9.0f;
        _retryButton.Y = -9.0f;

        _retryButton.Click += OnRetryButtonClicked;
        _retryButton.GotFocus += (_, _) => OnElementGotFocus();

        panel.AddChild(_retryButton);

        AnimatedButton quitButton = new(atlas);
        quitButton.Anchor(Gum.Wireframe.Anchor.BottomRight);
        quitButton.Text = "QUIT";
        quitButton.X = -9.0f;
        quitButton.Y = -9.0f;

        quitButton.Click += OnQuitButtonClicked;
        quitButton.GotFocus += (_, _) => OnElementGotFocus();

        panel.AddChild(quitButton);

        return panel;
    }

    private void OnResumeButtonClicked(object? sender, EventArgs args)
    {
        // Button was clicked, play the ui sound effect for auditory feedback.
        _audioController.PlaySoundEffect(_uiSoundEffect);

        // Since the resume button was clicked, we need to hide the pause panel.
        HidePausePanel();

        // Invoke the ResumeButtonClick event
        ResumeButtonClick?.Invoke(sender, args);
    }

    private void OnRetryButtonClicked(object? sender, EventArgs args)
    {
        // Button was clicked, play the ui sound effect for auditory feedback.
        _audioController.PlaySoundEffect(_uiSoundEffect);

        // Since the retry button was clicked, we need to hide the game over panel.
        HideGameOverPanel();

        // Invoke the RetryButtonClick event.
        RetryButtonClick?.Invoke(sender, args);
    }

    private void OnQuitButtonClicked(object? sender, EventArgs args)
    {
        // Button was clicked, play the ui sound effect for auditory feedback.
        _audioController.PlaySoundEffect(_uiSoundEffect);

        // Both panels have a quit button, so hide both panels
        HidePausePanel();
        HideGameOverPanel();

        // Invoke the QuitButtonClick event.
        QuitButtonClick?.Invoke(sender, args);
    }

    private void OnElementGotFocus()
    {
        // A ui element that can receive focus has received focus, play the
        // ui sound effect for auditory feedback.
        _audioController.PlaySoundEffect(_uiSoundEffect);
    }

    /// <summary>
    /// Updates the text on the score display.
    /// </summary>
    /// <param name="score">The score to display.</param>
    public void UpdateScoreText(int score) => _scoreText.Text = string.Format(s_scoreFormat, score);

    /// <summary>
    /// Tells the game scene ui to show the pause panel.
    /// </summary>
    public void ShowPausePanel()
    {
        _pausePanel.IsVisible = true;
        _pausePanel.IsEnabled = true;

        // Give the resume button focus for keyboard/gamepad input.
        _resumeButton.IsFocused = true;
    }

    /// <summary>
    /// Tells the game scene ui to hide the pause panel.
    /// </summary>
    public void HidePausePanel()
    {
        _pausePanel.IsVisible = false;
        _pausePanel.IsEnabled = false;
    }

    /// <summary>
    /// Tells the game scene ui to show the game over panel.
    /// </summary>
    public void ShowGameOverPanel()
    {
        _gameOverPanel.IsVisible = true;
        _gameOverPanel.IsEnabled = true;

        // Give the retry button focus for keyboard/gamepad input.
        _retryButton.IsFocused = true;
    }

    /// <summary>
    /// Tells the game scene ui to hide the game over panel.
    /// </summary>
    public void HideGameOverPanel()
    {
        _gameOverPanel.IsVisible = false;
        _gameOverPanel.IsEnabled = false;
    }

    /// <summary>
    /// Updates the game scene ui.
    /// </summary>
    /// <param name="gameTime">A snapshot of the timing values for the current update cycle.</param>
    public void Update(GameTime gameTime)
    {
        GumService.Default.Update(gameTime);
    }

    /// <summary>
    /// Draws the game scene ui.
    /// </summary>
    public void Draw()
    {
        GumService.Default.Draw();
    }
}
