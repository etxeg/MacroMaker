using System;
using MacroMaker.Core;

class Program
{
    static void Main()
    {
        var keyManager = new KeyManager();

        keyManager.OnKeyPressed += vkCode =>
        {
            Console.WriteLine($"Key pressed: {vkCode}");
        };

        keyManager.Start();
        if (keyManager.HookId == IntPtr.Zero)
            Console.WriteLine("Hook failed to install!");
        Console.WriteLine("Listening for keys... Press ENTER to quit.");

        while (true)
        {
            Thread.Sleep(10); ;
        }

        //keyManager.Stop();
    }
}
