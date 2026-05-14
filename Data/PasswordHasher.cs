using GelebeApi.Data;
using Microsoft.EntityFrameworkCore;

namespace GelebeApi.Data;

/// <summary>
/// Genera el hash BCrypt para el usuario admin seed.
/// Ejecutar una vez si se necesita regenerar el hash del seed.
/// </summary>
public static class PasswordHasher
{
    /// <summary>
    /// Genera un hash BCrypt para usar en el seed de la DB.
    /// Password por defecto: GeLeBe2024!
    /// </summary>
    public static string HashPassword(string password)
        => BCrypt.Net.BCrypt.HashPassword(password, workFactor: 11);
}
