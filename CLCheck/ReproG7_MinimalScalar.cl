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
