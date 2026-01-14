using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MvcMovie.Data;
using System;
using System.Linq;

namespace MvcMovie.Models
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new MvcMovieContext(
                serviceProvider.GetRequiredService<DbContextOptions<MvcMovieContext>>()))
            {
                // Look for any movies.
                if (context.Movie.Any())
                {
                    return;   // DB has been seeded
                }
                context.Movie.AddRange(
                    new Movie
                    {
                        Title = "Hapiness Adventure",
                        ReleaseDate = DateTime.Parse("2022-5-10"),
                        Genre = "Adventure",
                        Price = 12.99M,
                        Rating = "PG-13"
                    },
                    new Movie
                    {
                        Title = "The Joyful Code",
                        ReleaseDate = DateTime.Parse("2021-11-20"),
                        Genre = "Drama",
                        Price = 10.99M,
                        Rating = "PG"
                    },
                    new Movie
                    {
                        Title = "Sunshine Dreams",
                        ReleaseDate = DateTime.Parse("2023-3-15"),
                        Genre = "Family",
                        Price = 8.99M,
                        Rating = "G"
                    }
                );
                context.SaveChanges();
            }
        }
    }
}
