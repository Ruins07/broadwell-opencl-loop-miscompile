using Silk.NET.OpenCL;
using System.Text;

unsafe {
    using var cl = CL.GetApi();

    // Поиск Intel GPU
    uint count;
    Test.Check(cl.GetPlatformIDs(0, null, &count));

    nint* platforms = stackalloc nint[(int)count];
    Test.Check(cl.GetPlatformIDs(count, platforms, null));

    nint device = 0;

    for (int i = 0; i < count; i++) {
        nint candidate;

        if (cl.GetDeviceIDs(platforms[i], DeviceType.Gpu,
            1, &candidate, null) != 0)
            continue;

        uint vendor;

        Test.Check(cl.GetDeviceInfo(candidate, DeviceInfo.VendorID,
             sizeof(uint), &vendor, null));

        if (vendor == 0x8086) {
            device = candidate;
            break;
        }
    }

    if (device == 0)
        throw new Exception("Intel GPU not found");

    // Создание контекста
    nint context = cl.CreateContext(
        null, 1, &device, null, null, out int error);

    Test.Check(error);

    try {
        string FileName;
        if (args.Length > 0) {
            var Found = Directory.GetFiles(Environment.CurrentDirectory, $"*{args[0]}*", SearchOption.AllDirectories)
                .Where(f => f.EndsWith(".cl"))
                .ToArray();
            if (Found.Length == 0) {
                Console.WriteLine("File not found\nExiting...");
                return;
            }
            else {
                Console.WriteLine($"Found: {Found[0]}");
                FileName = Found[0];
            }
        }
        else {
            var Found = Directory.GetFiles(Environment.CurrentDirectory, "*.cl");
            if (Found.Length == 0) {
                Console.WriteLine("No .cl files found\nExiting...");
                return;
            }
            FileName = Found[0];
        }
        var source = File.ReadAllText(FileName);
        nint program = cl.CreateProgramWithSource(
            context, 1, new[] { source }, null, out error);

        Test.Check(error);

        try {
            // Компиляция
            int result = cl.BuildProgram(
                program, 1, &device,
                "-cl-std=CL1.2",
                null, null);

            // Журнал компиляции, включая предупреждения
            nuint logSize;

            Test.Check(cl.GetProgramBuildInfo(
                 program, device, ProgramBuildInfo.BuildLog,
                 0, null, &logSize));

            byte[] log = new byte[(int)logSize];

            if (logSize != 0) {
                fixed (byte* ptr = log) {
                    Test.Check(cl.GetProgramBuildInfo(
                         program, device, ProgramBuildInfo.BuildLog,
                         logSize, ptr, null));
                }
            }

            Console.WriteLine(
                Encoding.UTF8.GetString(log).TrimEnd('\0'));

            Test.Check(result);

            // Размер бинарника
            nuint binarySize;

            Test.Check(cl.GetProgramInfo(
                 program, ProgramInfo.BinarySizes,
                 (nuint)sizeof(nuint), &binarySize, null));

            byte[] binary = new byte[(int)binarySize];

            // Получение бинарника
            fixed (byte* ptr = binary) {
                byte* destination = ptr;

                Test.Check(cl.GetProgramInfo(
                     program, ProgramInfo.Binaries,
                     (nuint)sizeof(nint), &destination, null));
            }

            File.WriteAllBytes($"{Test.KernelName}.bin", binary);
            Test.Kernel(cl, context, device, program);
            Test.DumpISA(cl, program, Test.KernelName);
            Test.RunDecoder(Test.KernelName);

            Console.WriteLine(
                $"Compiled successfully: {binarySize} bytes");
        }
        finally {
            cl.ReleaseProgram(program);
        }
    }
    finally {
        cl.ReleaseContext(context);
    }
    Console.WriteLine("Press any key to exit...");
    Console.ReadKey();
}