using System.Diagnostics;

internal partial class Test {
    public static void RunDecoder(string Name) {
        Console.WriteLine("Disassembling...");
        if (!File.Exists("Tools\\iga64.exe")) {
            Console.WriteLine("iga64.exe not found in Tools folder\n Ignore Disassembly");
            return;
        }
        Process.Start(new ProcessStartInfo {
            FileName = "Tools\\iga64.exe",
            Arguments = $" -d -p 8 -n {Name}.isa -o {Name}.asm",
            UseShellExecute = false
        })?.WaitForExit();

        Console.WriteLine($"Disassembly completed: {Name}.asm");
    }
}