
using System;
using System.Linq;
using Windows.Gaming.Input;

namespace RetroBox.Controllers;

public class ControllerManager
{
    private Gamepad? _gamepad;

    public bool IsConnected => _gamepad != null;

    public ControllerManager()
    {
        Gamepad.GamepadAdded += OnGamepadAdded;
        Gamepad.GamepadRemoved += OnGamepadRemoved;

        _gamepad = Gamepad.Gamepads.FirstOrDefault();
    }

    private void OnGamepadAdded(
        object sender,
        Gamepad gamepad)
    {
        _gamepad ??= gamepad;
    }

    private void OnGamepadRemoved(
        object sender,
        Gamepad gamepad)
    {
        if (_gamepad == gamepad)
            _gamepad = Gamepad.Gamepads.FirstOrDefault();
    }

    public GamepadReading GetInput()
    {
        if (_gamepad == null)
            return default;

        return _gamepad.GetCurrentReading();
    }

    public void Dispose()
    {
        Gamepad.GamepadAdded -= OnGamepadAdded;
        Gamepad.GamepadRemoved -= OnGamepadRemoved;
        _gamepad = null;
    }
}
