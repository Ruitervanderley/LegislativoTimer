using System.Text.Json;
using LegislativoTimer.Cli;
using LegislativoTimer.Cli.Commands;

var argsList = args.Where(a => !a.StartsWith("--config=", StringComparison.OrdinalIgnoreCase)).ToArray();
var configPath = args.FirstOrDefault(a => a.StartsWith("--config=", StringComparison.OrdinalIgnoreCase))?.Split('=')[1];
if (string.IsNullOrWhiteSpace(configPath))
{
    var baseDir = AppDomain.CurrentDomain.BaseDirectory;
    var curDir = Directory.GetCurrentDirectory();
    configPath = File.Exists(Path.Combine(curDir, "supabase-cli.json")) ? Path.Combine(curDir, "supabase-cli.json")
        : Path.Combine(baseDir, "supabase-cli.json");
}
if (argsList.Length == 0 || argsList[0] == "--help" || argsList[0] == "-h")
{
    PrintHelp();
    return 0;
}

if (!File.Exists(configPath))
{
    Console.Error.WriteLine($"Arquivo de config não encontrado: {configPath}");
    Console.Error.WriteLine("Crie um arquivo supabase-cli.json com: supabaseUrl, supabaseServiceRoleKey e tenantId (ou licenseKey).");
    return 1;
}

CliConfig? config;
try
{
    var json = await File.ReadAllTextAsync(configPath);
    config = JsonSerializer.Deserialize<CliConfig>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
}
catch (Exception ex)
{
    Console.Error.WriteLine("Erro ao ler config: " + ex.Message);
    return 1;
}

if (config == null || string.IsNullOrWhiteSpace(config.SupabaseUrl) || string.IsNullOrWhiteSpace(config.SupabaseServiceRoleKey))
{
    Console.Error.WriteLine("Config inválido: informe supabaseUrl e supabaseServiceRoleKey.");
    return 1;
}

var client = new SupabaseAdminClient(config.SupabaseUrl.TrimEnd('/'), config.SupabaseServiceRoleKey!);
Guid? tenantId = Guid.TryParse(config.TenantId?.Trim(), out var parsedTid) ? parsedTid : null;
if (tenantId == null && !string.IsNullOrWhiteSpace(config.LicenseKey))
{
    tenantId = await client.GetTenantIdByLicenseKeyAsync(config.LicenseKey!);
    if (tenantId == null)
    {
        Console.Error.WriteLine($"Tenant não encontrado para a chave: {config.LicenseKey}");
        return 1;
    }
}
if (tenantId == null)
{
    Console.Error.WriteLine("Config inválido: informe tenantId ou licenseKey.");
    return 1;
}

var cmd = argsList[0].ToLowerInvariant();
var cmdArgs = argsList.Skip(1).ToArray();

try
{
    return cmd switch
    {
        "list" or "lista" => await ListCommand.RunAsync(client, tenantId.Value, cmdArgs),
        "add" or "adicionar" => await AddCommand.RunAsync(client, tenantId.Value, cmdArgs),
        "edit" or "editar" => await EditCommand.RunAsync(client, tenantId.Value, cmdArgs),
        "reset-password" or "senha" => await ResetPasswordCommand.RunAsync(client, tenantId.Value, cmdArgs),
        "delete" or "remover" => await DeleteCommand.RunAsync(client, tenantId.Value, cmdArgs),
        _ => UnknownCommand(cmd)
    };
}
catch (Exception ex)
{
    Console.Error.WriteLine("Erro: " + ex.Message);
    return 1;
}

static void PrintHelp()
{
    Console.WriteLine(@"LegislativoTimer – CLI de usuários (Windows)
Uso: lt-users <comando> [opções]

Comandos:
  list                    Lista usuários do tenant
  add <email> [opções]     Adiciona usuário
      --password <senha>   Senha (obrigatório em add)
      --name <nome>       Nome de exibição
      --admin             Marcar como administrador
      --valid-until <data> Validade (yyyy-MM-dd)

  edit <email> [opções]    Edita perfil do usuário
      --name <nome>       Nome de exibição
      --admin true|false  É administrador
      --valid-until <data> Validade (yyyy-MM-dd) ou vazio para remover

  reset-password <email> <nova_senha>   Redefine a senha

  delete <email>          Remove usuário (Auth + perfil)

Config: supabase-cli.json (na pasta do exe ou --config=C:\caminho\arquivo.json)
Exemplo de supabase-cli.json:
  {
    ""supabaseUrl"": ""https://xxx.supabase.co"",
    ""supabaseServiceRoleKey"": ""sua-service-role-key"",
    ""tenantId"": ""uuid-do-tenant""
  }
  Ou use ""licenseKey"": ""legislativo-timer-ouvidor-2025"" em vez de tenantId.");
}

static int UnknownCommand(string cmd)
{
    Console.Error.WriteLine($"Comando desconhecido: {cmd}. Use --help.");
    return 1;
}

/// <summary>Config do CLI (supabase-cli.json).</summary>
public class CliConfig
{
    public string? SupabaseUrl { get; set; }
    public string? SupabaseServiceRoleKey { get; set; }
    public string? TenantId { get; set; }
    public string? LicenseKey { get; set; }
}
