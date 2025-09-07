using C44_G01_ExamP04.Context;
using C44_G01_ExamP04.Models;
using Microsoft.EntityFrameworkCore;

namespace C44_G01_ExamP04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new CinemaDb();

            
            var member = context.Members.FirstOrDefault(m => m.MemberId == 1);
            if (member == null)
            {
                member = new Member { Name = "Ahmed Ali", Address = "Cairo" };
                context.Members.Add(member);
                context.SaveChanges();
            }

           
            var movie = context.Movies.FirstOrDefault(m => m.MovieId == 1);
            if (movie == null)
            {
                movie = new Movie { Title = "The Matrix", Rating = 4.5M };
                context.Movies.Add(movie);
                context.SaveChanges();
            }

            var supplier = context.Suppliers.FirstOrDefault(s => s.SupplierId == 1);
            if (supplier == null)
            {
                supplier = new Supplier { SuplierName = "Warner Bros", SuplierAddress = "USA" };
                context.Suppliers.Add(supplier);
                context.SaveChanges();
            }

            var tape = context.TapeDVDs.FirstOrDefault(t => t.CopyId == 1);
            if (tape == null)
            {
                tape = new TapeDVD
                {
                    PurchasedPrice = 200,
                    PurchaseDate = DateTime.Now,
                    MovieId = movie.MovieId,
                    SupplierId = supplier.SupplierId
                };
                context.TapeDVDs.Add(tape);
                context.SaveChanges();
            }

          
            var rent = new Rent
            {
                RentedDate = DateTime.Now,
                ReturnDate = null,
                Charge = 50,
                MemberId = member.MemberId,
                CopyId = tape.CopyId
            };

            context.Rents.Add(rent);
            context.SaveChanges();

            Console.WriteLine(" Rent Added Successfully!");
            Console.WriteLine("\n All Rents:");
            var rents = context.Rents
                .Include(r => r.Member)
                .Include(r => r.TapeDVD)
                .ToList();

            foreach (var r in rents)
            {
                Console.WriteLine($"RentID: {r.RentId}, Member: {r.Member?.Name}, CopyID: {r.CopyId}, Charge: {r.Charge}");
            }

          
            var oneRent = context.Rents.FirstOrDefault();
            if (oneRent != null)
            {
                oneRent.Charge = 75; 
                oneRent.ReturnDate = DateTime.Now.AddDays(3);
                context.SaveChanges();
                Console.WriteLine($"\n Rent {oneRent.RentId} Updated!");
            }

          
            var deleteRent = context.Rents.FirstOrDefault();
            if (deleteRent != null)
            {
                context.Rents.Remove(deleteRent);
                context.SaveChanges();
                Console.WriteLine($"\n Rent {deleteRent.RentId} Deleted!");
            }
        }

    }
    }

