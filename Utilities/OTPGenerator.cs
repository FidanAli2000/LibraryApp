using System;

namespace LibraryApp.Utilities;

public static class OTPGenerator
{
    public static string GenerateOTP()
    {
        Random random = new Random();
        return random.Next(100000, 999999).ToString();
    }
}