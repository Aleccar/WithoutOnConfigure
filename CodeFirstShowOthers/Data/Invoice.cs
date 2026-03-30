using System;
using System.Collections.Generic;
using System.Text;

namespace CodeFirstShowOthers.Data
{
    internal class Invoice
    {
        public int Id { get; set; }

        public decimal Amount { get; set; }

        public DateTime DueDateUtc { get; set; }

    }
}
