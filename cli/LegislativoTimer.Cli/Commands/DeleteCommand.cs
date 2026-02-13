using LegislativoTimer.Cli;

namespace LegislativoTimer.Cli.Commands;

public static class DeleteCommand
{
    public static async Task<int> RunAsync(SupabaseAdminClient client, Guid tenantId, string[] args)
    {
        if (args.Length == 0)
        {
            Console.Error.WriteLine("Uso: delete <email>");
            return 1;
        }
        var email = args[0];
        var userId = await client.GetUserIdByEmailAsync(tenantId, email);
        if (userId == null)
        {
            Console.Error.WriteLine($"Usuário não encontrado: {email}");
            return 1;
        }
        await client.DeleteUserAsync(userId);
        Console.WriteLine($"Usuário removido: {email}");
        return 0;
    }
}
