using Mala3bi.Core.Entities;
using Mala3bi.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace Mala3bi.Infrastructure.Data
{
    public static  class DbSeeder
    {

        public static async Task SeedAsync(AppDbContext db)
        {
            if (await db.Fields.AnyAsync())
                return;


            var owner = new User
            {
                GoogleSubject = "Seed-Owner-1",
                Email = "owner@mala3bi.test",
                Name = "Seed Owner",
                Role = UserRole.Owner

            };

            var fields = new List<Fields>
        {
            new()
            {
                Owner = owner,
                Name = "ملعب النجوم",
                Area = "المزة",
                Address = "قرب جسر المزة",
                Description = "ملعب مضاء بالكامل مع مواقف سيارات.",
                Surface = FieldSurface.Artificial,
                PlayersPerSide = 7,
                Facilities = new List<string> { "إضاءة ليلية", "مواقف سيارات", "غرف تبديل" },
                PricePerSlot = 150,
                Currency = "SYP",
                OpeningTime = new TimeOnly(15, 0),
                ClosingTime = new TimeOnly(22, 30),
                Photos = new List<FieldPhoto>
                {
                    new() { Url = "https://picsum.photos/seed/najoum1/800/500", SortOrder = 0 },
                    new() { Url = "https://picsum.photos/seed/najoum2/800/500", SortOrder = 1 }
                }
            },
            new()
            {
                Owner = owner,
                Name = "ملعب الأبطال",
                Area = "كفرسوسة",
                Surface = FieldSurface.Natural,
                PlayersPerSide = 6,
                Facilities = new List<string> { "إضاءة ليلية" },
                PricePerSlot = 100,
                Currency = "SYP",
                OpeningTime = new TimeOnly(9, 0),
                ClosingTime= new TimeOnly(22, 30),
                Photos = new List<FieldPhoto>
                {
                    new() { Url = "https://picsum.photos/seed/abtal1/800/500", SortOrder = 0 }
                }
            },
            new()
            {
                Owner = owner,
                Name = "ملعب الشام",
                Area = "المالكي",
                Surface = FieldSurface.Artificial,
                PlayersPerSide = 5,
                Facilities = new List<string> { "مواقف سيارات" },
                PricePerSlot = 80,
                Currency = "SYP",
                OpeningTime = new TimeOnly(16, 0),
                ClosingTime = new TimeOnly(23, 30),
                Photos = new List<FieldPhoto>
                {
                    new() { Url = "https://picsum.photos/seed/sham1/800/500", SortOrder = 0 }
                }
            }
        };

            db.Fields.AddRange(fields);
            await db.SaveChangesAsync();
        }







    }
}
