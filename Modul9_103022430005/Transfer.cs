using System;
using System.Collections.Generic;
using System.Text;

namespace Modul9_103022430005
{
    public class Transfer
    {
        public int tracehold { get; set; }
        public int low_fee { get; set; }
        public int high_fee { get; set; }
        public Transfer() { }

        public Transfer(int tracehold, int low_fee, int high_fee) 
        {
            this.tracehold = tracehold;
            this.low_fee = low_fee;
            this.high_fee = high_fee;
        }
    }
}
