using LegislativoTimer.Cli;

namespace LegislativoTimer.Cli.Commands;

public static class ListCommand
{
    public static async Task<int> RunAsync(SupabaseAdminClient client, Guid tenantId, string[] args)
    {
        var list = await client.ListProfilesAsync(tenantId);
        if (list.Count == 0)
        {
            Console.WriteLine("Nenhum usuário neste tenant.");
            return 0;
        }
        Console.WriteLine($"{"E-mail",-40} {"Nome",-25} Admin  Validade");
        Console.WriteLine(new string('-', 85));
        foreach (var p in list)
        {
            var admin = p.IsAdmin ? "Sim" : "Não";
            var valid = p.ValidUntil ?? "-";
            Console.WriteLine($"{p.Email,-40} {(p.DisplayName ?? ""),-25} {admin,-5} {valid}");
        }
        return 0;
    }
}
