using C44_G01_ExamP04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_ExamP04.Configurations
{
    public class TapeDVDConfiguration : IEntityTypeConfiguration<TapeDVD>
    {
        public void Configure(EntityTypeBuilder<TapeDVD> TD)
        {
            TD.HasKey(td => td.CopyId);
           TD.HasOne(t => t.Supplier)
               .WithMany(s => s.SuppliedDVDs)
               .HasForeignKey(t => t.SupplierId);
        }
    }
}
