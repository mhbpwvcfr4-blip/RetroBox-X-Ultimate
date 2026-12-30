
using System;
using System.Threading.Tasks;

namespace RetroBox.Core;

public enum EmulatorStatus
{
    Stopped,
    Ready,
    Running,
    Paused,
    Error
}

public interface IEmulatorCore
{
    string Name { get; }

    string Platform { get; }

    EmulatorStatus Status { get; }

    Task<bool> InitializeAsync();

    Task<bool> LoadGameAsync(string romPath);

    void Run();

    void Pause();

    void Stop();

    void Dispose();
}
