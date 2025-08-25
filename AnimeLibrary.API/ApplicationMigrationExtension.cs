using AnimeLibrary.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

internal static class ApplicationMigrationsExtension
{
    public static void ApplyMigrations(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();

        using var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        dbContext.Database.Migrate();
    }
}
