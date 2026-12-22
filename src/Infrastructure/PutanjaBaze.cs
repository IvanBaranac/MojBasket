using Microsoft.Extensions.Configuration;

namespace Infrastructure;

public static class PutanjaBaze
{
    public const string NazivFajla = "basket.db";

    public static string Odredi(IConfiguration configuration, string contentRoot)
    {
        var zadata = configuration["DB_PATH"];
        if (!string.IsNullOrWhiteSpace(zadata)) return zadata;

        var uAplikaciji = Path.Combine(contentRoot, NazivFajla);
        return MozeSePisati(contentRoot) ? uAplikaciji : Path.Combine(Path.GetTempPath(), NazivFajla);
    }

    private static bool MozeSePisati(string folder)
    {
        try
        {
            var probni = Path.Combine(folder, $".pisanje-{Guid.NewGuid():N}.tmp");
            File.WriteAllText(probni, "");
            File.Delete(probni);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
