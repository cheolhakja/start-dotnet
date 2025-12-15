using Microsoft.EntityFrameworkCore;
using MyTest.Models;  // Movie 엔티티가 여기에 있음

namespace MyTest.Data; // ⚠️ 여기 반드시 MyTest.Data 여야 함!

public class MovieDbContext : DbContext
{
    public MovieDbContext(DbContextOptions<MovieDbContext> options) : base(options) { }

    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Reservation> Reservations => Set<Reservation>(); // 🔥 추가
}