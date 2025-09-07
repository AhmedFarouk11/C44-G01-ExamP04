using C44_G01_ExamP04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_ExamP04.Configurations
{
    public class MemberConfiguration : IEntityTypeConfiguration<Member>
    {
       

        public void Configure(EntityTypeBuilder<Member> M)
        {
            M.HasKey(m => m.MemberId);
            
        }
    }
}
