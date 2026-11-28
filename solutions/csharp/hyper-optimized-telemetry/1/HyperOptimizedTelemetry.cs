using System;

public static class TelemetryBuffer
{
    public static byte[] ToBuffer(long reading)
    {
        var signed = false;
        var data = new byte[8]; // Max payload is 8

        switch (reading)
        {
            // long
            case >= -9223372036854775808 and <= -2147483649:
                data = BitConverter.GetBytes(reading);
                signed = true;
                break;
            // int
            case >= -2147483648 and <= -32769:
                data = BitConverter.GetBytes((int)reading);
                signed = true;
                break;
            // short
            case >= -32768 and <= -1:
                data = BitConverter.GetBytes((short)reading);
                signed = true;
                break;
            // ushort
            case >= 0 and <= 65535:
                data = BitConverter.GetBytes((ushort)reading);
                signed = false;
                break;
            // int
            case >= 65536 and <= 2147483647:
                data = BitConverter.GetBytes((int)reading);
                signed = true;
                break;
            // uint
            case >= 2147483648 and <= 4294967295:
                data = BitConverter.GetBytes((uint)reading);
                signed = false;
                break;
            // long
            case >= 4294967296 and <= 9223372036854775807:
                data = BitConverter.GetBytes(reading);
                signed = true;
                break;
        }

        var returnBuffer = new byte[9];

        // Set first position based on signed or unsigned
        if (!signed) // Unsigned
        {
            returnBuffer[0] = (byte)data.Length;
        } else { // Signed
            returnBuffer[0] = (byte)(256 - data.Length);
        }

        // Copy data into the return buffer
        for (var i = 0; i < data.Length; i++)
        {
            returnBuffer[i + 1] = data[i];
        }

        return returnBuffer;
    }

    public static long FromBuffer(byte[] buffer) => buffer[0] switch
        {
            2 => BitConverter.ToUInt16(buffer, 1),
            4 => BitConverter.ToUInt32(buffer, 1),
            254 => BitConverter.ToInt16(buffer, 1),
            252 => BitConverter.ToInt32(buffer, 1),
            248 => BitConverter.ToInt64(buffer, 1),
            _ => 0
        };
}