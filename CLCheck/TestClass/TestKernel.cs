using Silk.NET.OpenCL;

internal partial class Test {
    public static unsafe void Kernel(
    CL cl,
    nint context,
    nint device,
    nint program) {

        uint Expected = 0;
        uint PredictedWrong = 0;
        // Каждая lane получает пять значений:
        // A    = 1
        // B    = 2
        // C    = 4
        // D    = 8
        // Tail = 16

        const uint Rows = 5;
        const uint Pairs = 5;       // Изменяемый параметр эксперимента
        const int Lanes = 8;
        const int QueueSize = 5;    // Фиксированный размер очереди
        const int RowStride = QueueSize * Lanes;

        uint[] input = new uint[Rows * RowStride];
        uint[] output = new uint[Rows * Lanes];

        Array.Fill(output, uint.MaxValue);

        for (int row = 0; row < Rows; row++) {
            for (int p = 0; p < QueueSize; p++) {
                for (int lane = 0; lane < Lanes; lane++) {
                    input[row * RowStride + p * Lanes + lane] = 1u << p;
                }
            }
        }

        for (uint p = 0; p < Pairs; p++) {
            Expected += 1u << (int)Math.Min(p, 4u);
            PredictedWrong += 1u << (int)(p < 3u ? p : 4u);
        }

        nint queue = 0;
        nint kernel = 0;
        nint inputBuffer = 0;
        nint outputBuffer = 0;

        try {
            queue = cl.CreateCommandQueue(
                context,
                device,
                (CommandQueueProperties)0,
                out int error);

            Test.Check(error);

            kernel = cl.CreateKernel(
                program, Test.KernelName, out error);

            Test.Check(error);

            // Input.

            fixed (uint* ptr = input) {
                inputBuffer = cl.CreateBuffer(
                    context,
                    MemFlags.ReadOnly | MemFlags.CopyHostPtr,
                    (nuint)(input.Length * sizeof(uint)),
                    ptr,
                    out error);

                Test.Check(error);
            }

            // Output.

            fixed (uint* ptr = output) {
                outputBuffer = cl.CreateBuffer(
                    context,
                    MemFlags.WriteOnly | MemFlags.CopyHostPtr,
                    (nuint)(output.Length * sizeof(uint)),
                    ptr,
                    out error);

                Test.Check(error);
            }

            // Аргументы Repro.

            Test.Check(cl.SetKernelArg(
                kernel,
                0,
                (nuint)sizeof(nint),
                &inputBuffer));

            Test.Check(cl.SetKernelArg(
                kernel,
                1,
                (nuint)sizeof(nint),
                &outputBuffer));

            uint rows = Rows;
            uint pairs = Pairs;

            Test.Check(cl.SetKernelArg(
                kernel,
                2,
                (nuint)sizeof(uint),
                &rows));

            Test.Check(cl.SetKernelArg(
                kernel,
                3,
                (nuint)sizeof(uint),
                &pairs));

            // Пять рабочих групп по восемь work-items.

            nuint globalSize = Rows * Lanes;
            nuint localSize = Lanes;

            Test.Check(cl.EnqueueNdrangeKernel(
                queue,
                kernel,
                1,
                null,
                &globalSize,
                &localSize,
                0,
                null,
                null));

            // Блокирующее чтение результата.

            fixed (uint* ptr = output) {
                Test.Check(cl.EnqueueReadBuffer(
                    queue,
                    outputBuffer,
                    true,
                    0,
                    (nuint)(output.Length * sizeof(uint)),
                    ptr,
                    0,
                    null,
                    null));
            }

            // Проверка каждого work-item.

            int passed = 0;
            int failed = 0;
            int predicted = 0;
            int unwritten = 0;

            for (int row = 0; row < Rows; row++) {
                Console.Write($"Row {row}: ");

                for (int lane = 0; lane < Lanes; lane++) {
                    uint value = output[row * Lanes + lane];

                    if (value == Expected)
                        passed++;
                    else
                        failed++;

                    if (value != Expected && value == PredictedWrong)
                        predicted++;

                    if (value == uint.MaxValue)
                        unwritten++;

                    Console.Write($"{value,4} ");
                }

                Console.WriteLine();
            }

            Console.WriteLine();
            Console.WriteLine($"Expected:       {Expected}");
            Console.WriteLine($"Passed:         {passed}/{output.Length}");
            Console.WriteLine($"Failed:         {failed}/{output.Length}");
            Console.WriteLine($"Predicted bug:  {predicted}/{output.Length}");
            Console.WriteLine($"Unwritten:      {unwritten}/{output.Length}");
            Console.WriteLine();

            Console.WriteLine(
                failed == 0
                    ? "[PASS] Correct execution"
                    : "[FAIL] Incorrect execution");
        }
        finally {
            if (kernel != 0)
                cl.ReleaseKernel(kernel);

            if (inputBuffer != 0)
                cl.ReleaseMemObject(inputBuffer);

            if (outputBuffer != 0)
                cl.ReleaseMemObject(outputBuffer);

            if (queue != 0)
                cl.ReleaseCommandQueue(queue);
        }
    }
}