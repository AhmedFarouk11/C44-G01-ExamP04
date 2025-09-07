using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_ExamP04.Models
{
    public class Movie
    {
        public int MovieId { get; set; }
        public string Title { get; set; }
        public decimal Rating { get; set; }

        public ICollection<TapeDVD> Copies { get; set; }
    }
}
