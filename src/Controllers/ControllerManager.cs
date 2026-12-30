using System;

namespace RetroBox.Controllers;

public class ControllerManager : IDisposable

{

    public bool IsConnected { get; private set; }

    public ControllerManager()

    {

        IsConnected = false;

    }

    public void SetConnectionStatus(bool connected)

    {

        IsConnected = connected;

    }

    public void Dispose()

    {

        IsConnected = false;

    }

}