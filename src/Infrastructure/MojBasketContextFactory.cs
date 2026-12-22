using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Infrastructure;

public class MojBasketContextFactory : IDesignTimeDbContextFactory<MojBasketContext>
{
    public MojBasketContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<MojBasketContext>()
            .UseSqlite("Data Source=basket-design.db")
            .Options;
        return new MojBasketContext(options);
    }
}
