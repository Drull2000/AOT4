using System;
using System.Runtime.InteropServices;
using System.Threading;

class WinAPI
{
    [DllImport("kernel32.dll")]
    public static extern bool Beep(int frequency, int duration);

    [DllImport("user32.dll")]
    public static extern bool MessageBeep(uint type);
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Генерація звуків...");

        WinAPI.Beep(500, 300);
        Thread.Sleep(200);

        WinAPI.Beep(700, 300);
        Thread.Sleep(200);

        WinAPI.Beep(900, 300);
        Thread.Sleep(200);

        WinAPI.Beep(700, 300);
        Thread.Sleep(500);

        WinAPI.MessageBeep(0x00000040); 
        Thread.Sleep(500);

        WinAPI.MessageBeep(0x00000030); 
        Thread.Sleep(500);

        WinAPI.MessageBeep(0x00000010); 

        Console.WriteLine("Готово!");
    }
}