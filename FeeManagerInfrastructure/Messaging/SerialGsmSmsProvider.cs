using System.IO.Ports;
using System.Text;
using FeeManagerDomain.Common.Messaging;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FeeManagerInfrastructure.Messaging;

public sealed class SerialGsmSmsProvider : ISmsProvider, IDisposable
{
    private readonly ILogger<SerialGsmSmsProvider> _logger;
    private readonly GsmModemOptions _options;
    private SerialPort? _port;

    public SerialGsmSmsProvider(IOptions<GsmModemOptions> options, ILogger<SerialGsmSmsProvider> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    private bool EnsureOpen()
    {
        try
        {
            if (!_options.Enabled)
            {
                _logger.LogInformation("GSM modem disabled. Skipping actual send.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(_options.PortName))
            {
                _logger.LogWarning("GSM modem PortName not configured.");
                return false;
            }

            if (_port == null)
            {
                _port = new SerialPort(_options.PortName!, _options.BaudRate)
                {
                    Encoding = Encoding.ASCII,
                    NewLine = "\r\n",
                    ReadTimeout = _options.ReadTimeoutMs,
                    WriteTimeout = _options.WriteTimeoutMs
                };
            }
            if (!_port.IsOpen)
            {
                _port.Open();
                // Basic init to text mode
                WriteCommand("AT");
                WriteCommand("ATE0"); // echo off
                WriteCommand("AT+CMGF=1"); // SMS text mode
            }
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to open GSM serial port {Port}", _options.PortName);
            return false;
        }
    }

    private void WriteCommand(string cmd)
    {
        if (_port == null) return;
        _logger.LogDebug("-> {Cmd}", cmd);
        _port.Write(cmd + "\r");
        // Optionally read response; keep minimal to avoid blocking
    }

    public Task<bool> SendAsync(string toPhone, string message, CancellationToken ct = default)
    {
        try
        {
            if (!EnsureOpen())
            {
                // Consider this a no-op success when disabled to avoid breaking flows in dev
                return Task.FromResult(false);
            }
            if (_port == null) return Task.FromResult(false);

            // Send SMS in text mode
            WriteCommand($"AT+CMGS=\"{toPhone}\"");
            // Modems typically expect message then Ctrl+Z (ASCII 26)
            _port.Write(message + "\x1A");
            _logger.LogInformation("SMS queued to modem for {Phone}", toPhone);
            return Task.FromResult(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send SMS to {Phone}", toPhone);
            return Task.FromResult(false);
        }
    }

    public void Dispose()
    {
        try { _port?.Dispose(); } catch { }
    }
}
