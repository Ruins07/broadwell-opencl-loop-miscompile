using Silk.NET.OpenCL;

internal partial class Test {
    public static unsafe void DumpISA(CL cl, nint program, string name) {
        const KernelInfo BinaryISA = (KernelInfo)0x407D;

        nint kernel = cl.CreateKernel(program, name, out int error);
        Check(error);

        try {
            nuint size;

            Check(cl.GetKernelInfo(
                kernel, BinaryISA, 0, null, &size));

            byte[] binary = new byte[(int)size];

            fixed (byte* ptr = binary) {
                Check(cl.GetKernelInfo(
                    kernel, BinaryISA, size, ptr, null));
            }

            File.WriteAllBytes(name + ".isa", binary);

            Console.WriteLine($"{name}: {size} ISA bytes");
        }
        finally {
            cl.ReleaseKernel(kernel);
        }
    }
}