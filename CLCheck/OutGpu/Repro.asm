        cmp (8|M0)    (ge)f0.0   r2.0<1>:ud    r0.1<0;1,0>:ud    r6.0<0;1,0>:ud   {Compacted}
(W)     and (1|M0)               r4.6<1>:ud    r0.5<0;1,0>:ud    0x1FF:ud             
(~f0.0) if (8|M0)                            536                  536                
        mov (8|M0)               r32.0<1>:ud   r1.0<8;8,1>:uw                  
(W)     mov (8|M0)               r41.0<1>:ud   r0.1<0;1,0>:ud                   {Compacted}
        mov (8|M0)               r23.0<1>:ud   0x0:ud                              {Compacted}
        mov (8|M0)               r9.0<1>:q     r32.0<8;8,1>:ud                 
(W)     mul (8|M0)               r4.0<1>:d     r41.0<0;1,0>:d    0x28:uw             
        cmp (8|M0)    (eq)f0.0   r3.0<1>:d     r6.1<0;1,0>:d     0:d               {Compacted}
        mov (8|M0)               r40.0<1>:ud   r23.0<8;8,1>:ud                  {Compacted}
(W)     mov (8|M0)               r7.0<1>:q     r4.0<0;1,0>:ud                  
        add (8|M0)               r11.0<1>:q    r7.0<0;1,0>:q     r9.0<4;4,1>:q   
        shl (8|M0)               r13.0<1>:uq   r11.0<4;4,1>:uq   0x2:ud             
        add (8|M0)               r15.0<1>:q    r5.0<0;1,0>:q     r13.0<4;4,1>:q  
        add (8|M0)               r17.0<1>:q    r15.0<4;4,1>:q    0x20:ud             
        add (8|M0)               r19.0<1>:q    r15.0<4;4,1>:q    0x40:ud             
        add (8|M0)               r21.0<1>:q    r15.0<4;4,1>:q    0x80:ud             
        send (8|M0)              r25      r15     0xC            0x04146EFF           // wr:2+0, rd:1; hdc.dc1; a64 untyped surface read with x
        send (8|M0)              r26      r17     0xC            0x04146EFF           // wr:2+0, rd:1; hdc.dc1; a64 untyped surface read with x
        send (8|M0)              r28      r19     0xC            0x04146EFF           // wr:2+0, rd:1; hdc.dc1; a64 untyped surface read with x
        send (8|M0)              r24      r21     0xC            0x04146EFF           // wr:2+0, rd:1; hdc.dc1; a64 untyped surface read with x
(~f0.0) if (8|M0)                            120                  120                
        mov (8|M0)               r40.0<1>:ud   r23.0<8;8,1>:ud                  {Compacted}
        mov (8|M0)               r29.0<1>:ud   r23.0<8;8,1>:ud                  {Compacted}
        add (8|M0)               r29.0<1>:d    r29.0<8;8,1>:d    1:d               {Compacted}
        mov (8|M0)               r27.0<1>:ud   r25.0<8;8,1>:ud                  {Compacted}
        mov (8|M0)               r25.0<1>:ud   r26.0<8;8,1>:ud                  {Compacted}
        mov (8|M0)               r26.0<1>:ud   r28.0<8;8,1>:ud                  {Compacted}
        mov (8|M0)               r28.0<1>:ud   r24.0<8;8,1>:ud                  {Compacted}
        cmp (8|M0)    (ne)f0.0   r30.0<1>:d    r29.0<8;8,1>:d    r6.1<0;1,0>:d    {Compacted}
        add (8|M0)               r40.0<1>:d    r40.0<8;8,1>:d    r27.0<8;8,1>:d   {Compacted}
(~f0.0) break (8|M0)                         16                  16                
        while (8|M0)                         -72                                
        endif (8|M0)                         128                                
(W)     shl (8|M0)               r31.0<1>:ud   r41.0<0;1,0>:ud   0x3:ud              {Compacted}
(W)     add (8|M0)               r41.0<1>:d    r41.0<0;1,0>:d    r6.2<0;1,0>:d    {Compacted}
        add (8|M0)               r33.0<1>:d    r31.0<0;1,0>:d    r32.0<8;8,1>:d   {Compacted}
        cmp (8|M0)    (lt)f0.0   r42.0<1>:ud   r41.0<0;1,0>:ud   r6.0<0;1,0>:ud   {Compacted}
        mov (8|M0)               r34.0<1>:q    r33.0<8;8,1>:ud                 
        shl (8|M0)               r36.0<1>:uq   r34.0<4;4,1>:uq   0x2:ud             
        add (8|M0)               r38.0<1>:q    r5.1<0;1,0>:q     r36.0<4;4,1>:q  
        send (8|M0)              null     r38     0xC            0x06066EFF           // wr:3+0, rd:0; hdc.dc1; a64 untyped surface write with x
(~f0.0) break (8|M0)                         16                  16                
        while (8|M0)                         -456                                
        endif (8|M0)                         16                                
(W)     mov (8|M0)               r127.0<1>:ud  r0.0<8;8,1>:ud                   {Compacted}
        send (8|M0)              null     r127    0x27            0x02000010           {EOT} // wr:1+0, rd:0; spawner; end of thread
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
        illegal                
