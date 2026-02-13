using LegislativoTimer.Cli;

namespace LegislativoTimer.Cli.Commands;

public static class AddCommand
{
    public static async Task<int> RunAsync(SupabaseAdminClient client, Guid tenantId, string[] args)
    {
        if (args.Length == 0)
        {
            Console.Error.WriteLine("Uso: add <email> --password <senha> [--name <nome>] [--admin] [--valid-until <yyyy-MM-dd>]");
            return 1;
        }
        var email = args[0];
        string? password = null;
        string? name = null;
        bool admin = false;
        string? validUntil = null;
        for (var i = 1; i < args.Length; i++)
        {
            if (args[i].Equals("--password", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            { password = args[++i]; continue; }
            if (args[i].Equals("--name", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            { name = args[++i]; continue; }
            if (args[i].Equals("--admin", StringComparison.OrdinalIgnoreCase))
            { admin = true; continue; }
            if (args[i].Equals("--valid-until", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            { validUntil = args[++i]; continue; }
        }
        if (string.IsNullOrWhiteSpace(password))
        {
            Console.Error.WriteLine("Obrigatório: --password <senha>");
            return 1;
        }
        var id = await client.CreateUserAsync(tenantId, email, password, name, admin, validUntil);
        Console.WriteLine($"Usuário criado: {email} (id: {id})");
        return 0;
    }
}
