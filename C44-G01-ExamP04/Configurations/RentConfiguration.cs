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
    public class RentConfiguration : IEntityTypeConfiguration<Rent>
    {
        public void Configure(EntityTypeBuilder<Rent> R)
        {
          R.HasKey(r => r.RentId);
            R.HasOne(r => r.Member)
                .WithMany(m => m.Rents)
                .HasForeignKey(r => r.MemberId);
            R.HasOne(r => r.TapeDVD)
                .WithMany(t => t.Rents)
                .HasForeignKey(r => r.CopyId);
        }
    }
}
