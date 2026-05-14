using GelebeApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GelebeApi.Data;

/// <summary>
/// Inicializa el usuario admin con un hash real de BCrypt
/// si no existe o si el seed dejó un hash placeholder.
/// Se ejecuta al arrancar la app.
/// </summary>
public static class DbInitializer
{
    public static async Task InitializeAsync(GelebeDbContext db)
    {
        var admin = await db.Usuarios.FirstOrDefaultAsync(u => u.Username == "admin");
        if (admin is null)
        {
            // Crear usuario admin si no existe
            admin = new Usuario
            {
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("GeLeBe2024!", workFactor: 11)
            };
            db.Usuarios.Add(admin);
            await db.SaveChangesAsync();
        }
        else if (!VerifyDefaultPassword(admin.PasswordHash))
        {
            // Si el hash no corresponde a la contraseña por defecto, regenerar
            admin.PasswordHash = BCrypt.Net.BCrypt.HashPassword("GeLeBe2024!", workFactor: 11);
            await db.SaveChangesAsync();
        }
    }

    private static bool VerifyDefaultPassword(string hash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify("GeLeBe2024!", hash);
        }
        catch
        {
            return false;
        }
    }
}
