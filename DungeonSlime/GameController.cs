using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using MonoGameLibrary.Input;

namespace DungeonSlime;

/// <summary>
/// Provides a game-specific input abstraction that maps physical inputs
/// to game actions, bridging our input system with game-specific functionality.
/// </summary>
public class GameController(InputManager inputManager)
{
    private KeyboardInfo Keyboard => inputManager.Keyboard;
    private GamePadInfo GamePad => inputManager.GamePads[(int)PlayerIndex.One];

    /// <summary>
    /// Returns true if the player has triggered the "move up" action.
    /// </summary>
    public bool MoveUp()
    {
        return Keyboard.WasKeyJustPressed(Keys.Up) ||
               Keyboard.WasKeyJustPressed(Keys.W) ||
               GamePad.WasButtonJustPressed(Buttons.DPadUp) ||
               GamePad.WasButtonJustPressed(Buttons.LeftThumbstickUp);
    }

    /// <summary>
    /// Returns true if the player has triggered the "move down" action.
    /// </summary>
    public bool MoveDown()
    {
        return Keyboard.WasKeyJustPressed(Keys.Down) ||
               Keyboard.WasKeyJustPressed(Keys.S) ||
               GamePad.WasButtonJustPressed(Buttons.DPadDown) ||
               GamePad.WasButtonJustPressed(Buttons.LeftThumbstickDown);
    }

    /// <summary>
    /// Returns true if the player has triggered the "move left" action.
    /// </summary>
    public bool MoveLeft()
    {
        return Keyboard.WasKeyJustPressed(Keys.Left) ||
               Keyboard.WasKeyJustPressed(Keys.A) ||
               GamePad.WasButtonJustPressed(Buttons.DPadLeft) ||
               GamePad.WasButtonJustPressed(Buttons.LeftThumbstickLeft);
    }

    /// <summary>
    /// Returns true if the player has triggered the "move right" action.
    /// </summary>
    public bool MoveRight()
    {
        return Keyboard.WasKeyJustPressed(Keys.Right) ||
               Keyboard.WasKeyJustPressed(Keys.D) ||
               GamePad.WasButtonJustPressed(Buttons.DPadRight) ||
               GamePad.WasButtonJustPressed(Buttons.LeftThumbstickRight);
    }

    /// <summary>
    /// Returns true if the player has triggered the "pause" action.
    /// </summary>
    public bool Pause()
    {
        return Keyboard.WasKeyJustPressed(Keys.Escape) ||
               GamePad.WasButtonJustPressed(Buttons.Start);
    }

    /// <summary>
    /// Returns true if the player has triggered the "action" button,
    /// typically used for menu confirmation.
    /// </summary>
    public bool Action()
    {
        return Keyboard.WasKeyJustPressed(Keys.Enter) ||
               GamePad.WasButtonJustPressed(Buttons.A);
    }
}
