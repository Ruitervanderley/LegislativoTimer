using LegislativoTimer.Cli;

namespace LegislativoTimer.Cli.Commands;

public static class EditCommand
{
    public static async Task<int> RunAsync(SupabaseAdminClient client, Guid tenantId, string[] args)
    {
        if (args.Length == 0)
        {
            Console.Error.WriteLine("Uso: edit <email> [--name <nome>] [--admin true|false] [--valid-until <data>|vazio]");
            return 1;
        }
        var email = args[0];
        string? name = null;
        bool? admin = null;
        string? validUntil = null;
        for (var i = 1; i < args.Length; i++)
        {
            if (args[i].Equals("--name", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            { name = args[++i]; continue; }
            if (args[i].Equals("--admin", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            {
                var v = args[++i];
                if (v.Equals("true", StringComparison.OrdinalIgnoreCase)) admin = true;
                else if (v.Equals("false", StringComparison.OrdinalIgnoreCase)) admin = false;
                continue;
            }
            if (args[i].Equals("--valid-until", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            { validUntil = args[++i]; continue; }
        }
        if (name == null && admin == null && validUntil == null)
        {
            Console.Error.WriteLine("Informe ao menos uma opção: --name, --admin ou --valid-until");
            return 1;
        }
        await client.UpdateProfileByEmailAsync(tenantId, email, name, admin, validUntil);
        Console.WriteLine($"Perfil atualizado: {email}");
        return 0;
    }
}
