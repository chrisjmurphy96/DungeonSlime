using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;

namespace MonoGameLibrary.Input;

public class InputManager
{
    /// <summary>
    /// Gets the state information of keyboard input.
    /// </summary>
    public KeyboardInfo Keyboard { get; init; } = new KeyboardInfo();

    /// <summary>
    /// Gets the state information of mouse input.
    /// </summary>
    public MouseInfo Mouse { get; init; } = new MouseInfo();

    public Dictionary<PlayerIndex, GamePadInfo> GamePads { get; init; } = CreateGamePadInfos();

    private static Dictionary<PlayerIndex, GamePadInfo> CreateGamePadInfos()
    {
        Dictionary<PlayerIndex, GamePadInfo> gamePads = [];
        PlayerIndex[] playerIndices = Enum.GetValues<PlayerIndex>();
        foreach (PlayerIndex playerIndex in playerIndices)
        {
            gamePads.Add(playerIndex, new GamePadInfo(playerIndex));
        }
        return gamePads;
    }

    /// <summary>
    /// Updates the state information for the keyboard, mouse, and gamepad inputs.
    /// </summary>
    /// <param name="gameTime">A snapshot of the timing values for the current frame.</param>
    public void Update(GameTime gameTime)
    {
        Keyboard.Update();
        Mouse.Update();
        foreach (GamePadInfo gamePad in GamePads.Select(g => g.Value))
            gamePad.Update(gameTime);
    }
}

