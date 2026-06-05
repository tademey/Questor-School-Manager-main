# SMS Infrastructure

This application includes offline SMS capabilities using a GSM modem connected via serial port.

## Quick Start

### 1. Database Migration

The messaging tables have been created with the migration `AddMessagingTables`. If you need to apply it manually:

```bash
cd /workspaces/FeeManager-PostgreSQL
dotnet ef database update --project FeeManagerInfrastructure --startup-project FeeManagerWeb
```

### 2. GSM Modem Configuration

#### appsettings.Development.json (or appsettings.json)

```json
{
  "Messaging": {
    "GsmModem": {
      "Enabled": true,
      "PortName": "/dev/ttyUSB0",
      "BaudRate": 115200,
      "ReadTimeoutMs": 3000,
      "WriteTimeoutMs": 3000
    }
  }
}
```

**Port Names:**
- **Linux/Mac**: `/dev/ttyUSB0`, `/dev/ttyUSB1`, `/dev/ttyACM0`
- **Windows**: `COM3`, `COM4`, `COM7`, etc.

**Finding Your Port:**

Linux/Mac:
```bash
ls -l /dev/tty*
# or
dmesg | grep tty
```

Windows (PowerShell):
```powershell
[System.IO.Ports.SerialPort]::getportnames()
```

#### Supported GSM Modems

Any modem that supports AT commands in text mode:
- Huawei USB modems (E1750, E173, E3131, etc.)
- ZTE USB modems
- SIM800/SIM900 modules
- Waveshare GSM/GPRS modules
- Most USB 3G/4G dongles

### 3. Testing

#### Manual Test UI

Navigate to `/Messaging/SendSms` to send a test SMS:

1. Enter phone number (with country code, e.g., +233244123456 for Ghana)
2. Enter message (max 160 characters for single SMS)
3. Click "Send SMS"

The message will be queued in the database and processed by the background worker.

#### Check SMS History

Navigate to `/Messaging/Index` to see:
- Outgoing messages with status (Pending, Sending, Sent, Failed)
- Incoming messages from the modem
- Statistics (Total Sent, Pending, Failed, Received)
- Retry failed messages

### 4. Architecture

#### Components

1. **SerialGsmSmsProvider** - Direct serial port communication using AT commands
2. **QueuedSmsProvider** - Default provider that queues messages in database
3. **SmsQueueProcessorService** - Background worker that processes queue every 10 seconds
4. **GsmIncomingSmsHostedService** - Background listener for incoming SMS
5. **MessageTemplateService** - Template rendering with student/guardian variables

#### Message Flow

**Outgoing:**
```
User/System → IMessagingService.SendFeeReminderAsync()
           → QueuedSmsProvider (creates OutgoingSmsMessage with Status=Pending)
           → SmsQueueProcessorService (fetches pending, batch of 5)
           → SerialGsmSmsProvider (sends via AT+CMGS)
           → Updates status to Sent or Failed
```

**Incoming:**
```
GSM Modem → +CMTI notification
          → GsmIncomingSmsHostedService reads AT+CMGR
          → Creates IncomingSmsMessage in database
          → Available in /Messaging/Index
```

#### Retry Policy

Failed messages are retried with exponential backoff:
- **Retry 1**: 1 minute after failure
- **Retry 2**: 5 minutes after failure
- **Retry 3**: 15 minutes after failure
- **After 3 retries**: Status = Failed (manual retry available)

### 5. Safety Features

#### Development Mode (Default)

By default, `Enabled=false` in GsmModemOptions. This means:
- No serial port access attempted
- Background services log but don't process
- SendAsync() returns false (no-op)
- Safe for dev/staging without hardware

#### Production Mode

Set `Enabled=true` in appsettings when GSM modem is connected.

### 6. Message Templates

Templates support variable substitution for personalized messages:

#### Available Variables

**Student:**
- `{student_name}` - Full name
- `{first_name}` - First name only
- `{last_name}` - Last name only
- `{student_number}` - Student number
- `{admission_number}` - Admission number
- `{grade}` - Current grade/level

**Guardian:**
- `{guardian_name}` - Guardian full name
- `{guardian_phone}` - Guardian contact
- `{student_phone}` - Student contact

**Finance:**
- `{balance}` - Current balance (from StudentAccount)

#### Example Templates

**Fee Reminder:**
```
Dear {guardian_name}, {student_name}'s school fees are due. Balance: GHS {balance}. Please pay to avoid penalties.
```

**Payment Confirmation:**
```
Payment received for {student_name}. Amount: GHS {amount}. New balance: GHS {balance}. Thank you.
```

**Balance Alert:**
```
Dear {guardian_name}, {student_name} has an outstanding balance of GHS {balance}. Please clear arrears.
```

### 7. AT Commands Reference

The system uses standard AT commands:

#### Initialization
```
AT          - Test modem
ATE0        - Disable echo
AT+CMGF=1   - Set text mode
```

#### Send SMS
```
AT+CMGS="+233244123456"  - Start send to number
> Hello World            - Message text
<Ctrl+Z> (0x1A)         - Send message
```

#### Receive SMS
```
AT+CNMI=2,1,0,0,0  - Configure new message indication
+CMTI: "SM",1      - New message at index 1
AT+CMGR=1          - Read message at index 1
```

### 8. Troubleshooting

#### Modem Not Detected

**Check port permissions (Linux):**
```bash
sudo usermod -a -G dialout $USER
sudo chmod 666 /dev/ttyUSB0
```

**Check if modem responds:**
```bash
sudo apt-get install minicom
sudo minicom -D /dev/ttyUSB0 -b 115200
# Type: AT
# Should respond: OK
```

#### Messages Stay Pending

- Check logs: `dotnet run` or application logs folder
- Verify `Enabled=true` in appsettings
- Check modem has SIM with credit/signal
- Verify phone number format (include country code)

#### Serial Port Already in Use

Another application may be using the port:
```bash
lsof /dev/ttyUSB0
# Kill the process or restart application
```

#### Message Sending Fails

- Check signal strength (AT+CSQ)
- Verify SIM has SMS credit
- Try shorter message (<160 chars)
- Check for special characters (may need GSM 7-bit encoding)

### 9. Performance Considerations

**Batch Size:** Default 5 messages per 10-second cycle = ~30 messages/minute

Increase for higher throughput:
```csharp
// In SmsQueueProcessorService.cs
const int batchSize = 10;  // Process 10 at a time
```

**Poll Interval:** Default 10 seconds

Adjust in SmsQueueProcessorService.cs:
```csharp
await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);  // Check every 5 seconds
```

**Connection Pooling:** SerialPort is reused within background service lifecycle for better performance.

### 10. Future Enhancements

**Optional: Add GsmComm Library**

For advanced features (PDU mode, delivery reports, multi-part):

```bash
dotnet add FeeManagerInfrastructure package GsmComm --version 1.0.0
```

This provides:
- PDU mode for international characters
- SMS delivery reports
- Multi-part message handling (>160 chars)
- Device interrogation (signal strength, network info)
- USSD support

## License

This SMS implementation is part of the FeeManager application.
