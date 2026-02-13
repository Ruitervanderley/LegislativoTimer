using LegislativoTimer.Cli;

namespace LegislativoTimer.Cli.Commands;

public static class ResetPasswordCommand
{
    public static async Task<int> RunAsync(SupabaseAdminClient client, Guid tenantId, string[] args)
    {
        if (args.Length < 2)
        {
            Console.Error.WriteLine("Uso: reset-password <email> <nova_senha>");
            return 1;
        }
        var email = args[0];
        var newPassword = args[1];
        var userId = await client.GetUserIdByEmailAsync(tenantId, email);
        if (userId == null)
        {
            Console.Error.WriteLine($"Usuário não encontrado: {email}");
            return 1;
        }
        await client.UpdateUserPasswordAsync(userId, newPassword);
        Console.WriteLine($"Senha redefinida para: {email}");
        return 0;
    }
}
