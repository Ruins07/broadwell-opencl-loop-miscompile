# Intel Broadwell OpenCL: silent miscompilation of loop-carried scalar dependencies
Note: it's LLM generated work description

A minimal OpenCL C kernel produces incorrect integer results on Intel HD Graphics 5600 (Broadwell, Gen8), driver **20.19.15.5171**. The compiler silently removes a required state from a scalar shift-register recurrence inside nested loops.

The failure reproduces in all 40 work-items. For five iterations, the expected sum is **31**, but the observed sum is **39**. The generated GEN ISA explains the discrepancy exactly: the load of the fourth input value is missing.

## Tested environment

| Property | Value |
| --- | --- |
| GPU | Intel(R) HD Graphics 5600 |
| Architecture | Broadwell / Gen8 |
| Driver | 20.19.15.5171 |
| Platform | Intel(R) OpenCL |
| Platform/device version | OpenCL 2.0, Full profile |
| OpenCL C version | OpenCL C 2.0 |
| SPIR | 1.2 |
| Compute units | 24 |
| Maximum device clock | 1050 MHz |
| Address width | 64 bits |
| OpenCL loader | opencl.dll 3.0.2.0 |
| Host application | Windows x64, .NET 11, Silk.NET.OpenCL 2.23.0 |

Changing the OpenCL C language version between 1.2 and 2.0, and disabling optimizations with `-cl-opt-disable`, did not change the incorrect output in the reported experiments.

## Reproducer

The complete kernel is in [CLCheck/ReproG7_MinimalScalar.cl](CLCheck/ReproG7_MinimalScalar.cl).

```c
__attribute__((reqd_work_group_size(8, 1, 1)))
__kernel void Repro(
    __global const uint* Input,
    __global uint* Output,
    uint Rows,
    uint Pairs)
{
    uint Lane = get_local_id(0);
    uint Groups = get_num_groups(0);

    for (uint Row = get_group_id(0); Row < Rows; Row += Groups)
    {
        __global const uint* Ptr = Input + Row * 40 + Lane;
        uint A = Ptr[0];
        uint B = Ptr[8];
        uint C = Ptr[16];
        uint D = Ptr[24];
        uint Tail = Ptr[32];
        uint Sum = 0;

        __attribute__((opencl_unroll_hint(1)))
        for (uint P = 0; P < Pairs; ++P)
        {
            Sum += A;
            A = B;
            B = C;
            C = D;
            D = Tail;
        }

        Output[Row * 8 + Lane] = Sum;
    }
}
```

The kernel uses only ordinary scalar integer loads, additions, assignments and control flow. There are no subgroup operations, images, vector types, floating-point calculations, vendor-specific intrinsics or inter-work-item dependencies.

### Input and launch configuration

The [host test](CLCheck/TestClass/TestKernel.cs) allocates 200 input elements and 40 output elements (both unsigned 32-bit integers). For each of five rows, the input is arranged as five consecutive eight-element blocks:

| Block | Element offset within row | Value in each lane |
| --- | ---: | ---: |
| A | 0–7 | 1 |
| B | 8–15 | 2 |
| C | 16–23 | 4 |
| D | 24–31 | 8 |
| Tail | 32–39 | 16 |

- Rows: 5; Pairs: 5 by default, passed as a runtime kernel argument.
- One-dimensional NDRange: global size 40, local size 8.
- Five work-groups, each processing one row.
- Every work-item writes a distinct output element. All input accesses are within the allocated buffer.

The outer loop executes once per work-group in this configuration. Its presence in the compiled control-flow graph is relevant even without multiple outer-loop iterations at runtime.

## Build and run

### Prebuilt Windows package and CI

[GitHub Actions](https://github.com/Ruins07/broadwell-opencl-loop-miscompile/actions) builds the Windows x64 host on pushes, pull requests and manual runs. Successful builds provide the `CLCheck-win-x64` artifact. Version tags matching `v*` publish a [GitHub Release](https://github.com/Ruins07/broadwell-opencl-loop-miscompile/releases) containing `CLCheck-win-x64.zip` and its SHA-256 checksum.

The release package is self-contained: no separate .NET installation is required. Extract it into a directory and run `Run.bat` from that directory. An appropriate Intel OpenCL driver is still required.

CI compiles and packages the host application only. The OpenCL kernel is compiled by the target device driver at runtime; the hosted build is not a Broadwell GPU regression test.

Requirements: Windows x64, a working Intel GPU OpenCL driver and a .NET SDK supporting the project's `net11.0` target. The host uses Silk.NET.OpenCL, restored from NuGet.

From the repository root, in PowerShell:

```powershell
dotnet build .\CLCheck\CLCheck.csproj -c Debug
Set-Location .\CLCheck\bin\Debug\net11.0
.\CLCheck.exe ReproG7_MinimalScalar.cl
```

Alternatively, use Visual Studio to open [CLCheck.slnx](CLCheck.slnx), build the project, and run the executable from the output directory with the kernel source file present. The repository also includes [Run.bat](CLCheck/Run.bat).

The working directory matters: the application locates the OpenCL source and IGA relative to it. On systems with more than one Intel GPU, check which device is selected; the current host selects the first GPU returned per platform whose vendor ID is `0x8086`.

### Changing the test parameters

In [CLCheck/TestClass/TestKernel.cs](CLCheck/TestClass/TestKernel.cs), change the constant `Pairs` to 3, 4 or 5 and rebuild the host. The input layout and buffer size remain fixed.

The OpenCL build options are set in [CLCheck/Program.cs](CLCheck/Program.cs). The checked-in default is:

```text
-cl-std=CL1.2
```

To reproduce the optimization-disabled configuration, use:

```text
-cl-std=CL1.2 -cl-opt-disable
```

The reported failure also occurs with the OpenCL C 2.0 language setting.

### Generated diagnostics

The host writes the following files into its working directory:

| File | Contents |
| --- | --- |
| Repro.bin | OpenCL program binary |
| Repro.isa | Raw kernel ISA, obtained through Intel kernel-info selector 0x407D |
| Repro.asm | Gen8 assembly produced by the bundled IGA executable |

The disassembly step is optional for testing the numerical result. [Decode.cs](CLCheck/TestClass/Decode.cs) uses the following command when `Tools\iga64.exe` is available:

```powershell
.\Tools\iga64.exe -d -p 8 -n Repro.isa -o Repro.asm
```

The current host logs OpenCL API errors rather than terminating on them. A valid reproduction should have no unexpected OpenCL API errors.

## Observed results

The following results were recorded on the affected driver:

| Pairs | Expected per work-item | Observed per work-item | Correct work-items |
| ---: | ---: | ---: | ---: |
| 3 | 7 | 7 | 40/40 |
| 4 | 15 | 23 | 0/40 |
| 5 | 31 | 39 | 0/40 |

With `Pairs = 5`, the current host's expected diagnostic output on the affected compiler is:

```text
Row 0:   39   39   39   39   39   39   39   39
Row 1:   39   39   39   39   39   39   39   39
Row 2:   39   39   39   39   39   39   39   39
Row 3:   39   39   39   39   39   39   39   39
Row 4:   39   39   39   39   39   39   39   39

Expected:       31
Passed:         0/40
Failed:         40/40
Predicted bug:  40/40
Unwritten:      0/40

[FAIL] Incorrect execution
```

The current host counts a predicted bug only when the output is incorrect and matches the reconstructed faulty recurrence. For three iterations, both recurrences produce 7, so the corrected diagnostic counter remains zero.

## Machine-code evidence

Captured GPU outputs: [assembly](CLCheck/OutGpu/Repro.asm), [raw ISA](CLCheck/OutGpu/Repro.isa), [program binary](CLCheck/OutGpu/Repro.bin).

The captured assembly of the minimal kernel contains only four input loads instead of five. The following excerpt omits unrelated instructions and formatting details:

```asm
add (8|M0) r17.0<1>:q r15.0<4;4,1>:q 0x20:ud
add (8|M0) r19.0<1>:q r15.0<4;4,1>:q 0x40:ud
add (8|M0) r21.0<1>:q r15.0<4;4,1>:q 0x80:ud

send (8|M0) r25 r15 0xC 0x04146EFF
send (8|M0) r26 r17 0xC 0x04146EFF
send (8|M0) r28 r19 0xC 0x04146EFF
send (8|M0) r24 r21 0xC 0x04146EFF
```

| Source value | Byte offset from lane base | Destination GRF |
| --- | ---: | --- |
| A | 0x00 | r25 |
| B | 0x20 | r26 |
| C | 0x40 | r28 |
| D | 0x60 | **Missing** |
| Tail | 0x80 | r24 |

The inner-loop data movement and accumulation are:

```asm
mov (8|M0) r27.0<1>:ud r25.0<8;8,1>:ud
mov (8|M0) r25.0<1>:ud r26.0<8;8,1>:ud
mov (8|M0) r26.0<1>:ud r28.0<8;8,1>:ud
mov (8|M0) r28.0<1>:ud r24.0<8;8,1>:ud
// Loop condition omitted
add (8|M0) r40.0<1>:d r40.0<8;8,1>:d r27.0<8;8,1>:d
```

Thus the emitted recurrence is equivalent to:

```c
Sum += A;
A = B;
B = C;
C = Tail;
```

The required intermediate state D is absent. The compiler has shortened the shift register by one stage:

| Iteration | Correct value consumed | Emitted value consumed |
| ---: | ---: | ---: |
| 0 | 1 | 1 |
| 1 | 2 | 2 |
| 2 | 4 | 4 |
| 3 | 8 | 16 |
| 4 | 16 | 16 |
| **Sum** | **31** | **39** |

The first divergence is predicted to occur at the fourth iteration, yielding 23 instead of 15. This was confirmed experimentally by changing the runtime Pairs argument.

## Investigation and localization

The defect was originally found in a quantized matrix-vector kernel. Successive reductions removed image sampling, floating-point arithmetic, half conversion, subgroup block reads, subgroup reduction and vector-valued state. The scalar reproducer above preserves the failure.

Three earlier manifestations were observed:

| Representation | Faulty values consumed | Machine-code symptom |
| --- | --- | --- |
| Original vector queue | A, B, C, Tail, Tail | Overlapping SEND destination registers |
| Scalar queue initialized from block read | B, C, Tail, Tail, Tail | Loaded A and D are unused |
| Scalar queue initialized by ordinary loads | B, C, Tail, Tail, Tail | Loads of A and D are absent |
| Standalone integer sum (this repository) | A, B, C, Tail, Tail | Load of D is absent |

In earlier integer reduction tests, removing the outer loop, consuming the tail separately, or rotating the tail instead of keeping it invariant each eliminated the observed failure. These are observations from the reduction process, not claims that every equivalent change will repair all variants.

The likely defect concerns preservation of initial and loop-carried definitions across nested control flow, such as PHI lowering, copy propagation or live-range coalescing. A wrong transformation can make a required initial value appear dead and allow its load to be removed.

**The missing load and shortened recurrence are established by the emitted ISA. The exact faulty internal compiler pass is a hypothesis.** The failure is established on the legacy Broadwell driver identified above; it is not a claim about current Intel compiler releases.

## Expected behavior

The compiler must preserve the original scalar recurrence for every valid runtime iteration count. The supplied kernel must return 31 for all 40 work-items at Pairs = 5, and 15 at Pairs = 4. The OpenCL program must not silently discard the initial value D.
