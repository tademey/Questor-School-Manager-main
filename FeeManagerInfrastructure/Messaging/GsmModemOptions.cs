namespace FeeManagerInfrastructure.Messaging;

public sealed class GsmModemOptions
{
    public string? PortName { get; set; } // e.g., COM7 on Windows or /dev/ttyUSB0 on Linux
    public int BaudRate { get; set; } = 115200;
    public int ReadTimeoutMs { get; set; } = 3000;
    public int WriteTimeoutMs { get; set; } = 3000;
    public bool Enabled { get; set; } = false; // safe default: off
}
