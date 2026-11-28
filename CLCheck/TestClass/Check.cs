internal partial class Test {
    public const string KernelName = @"Repro";
    public static void Check(int error) {
        if (error != 0)
            Console.WriteLine($"Unexpected OpenCL error: {error}");
    }
}