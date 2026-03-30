using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CodeFirstShowOthers.Data
{
    internal class Person
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int Age { get; set; }

        public List<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}
