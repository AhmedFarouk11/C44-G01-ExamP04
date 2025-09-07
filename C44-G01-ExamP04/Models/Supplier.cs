using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_ExamP04.Models
{
    public class Supplier
    {
        public int SupplierId { get; set; }
        public string SuplierName { get; set; }
        public string SuplierAddress { get; set; }

        public ICollection<TapeDVD> SuppliedDVDs { get; set; }
    }
}
