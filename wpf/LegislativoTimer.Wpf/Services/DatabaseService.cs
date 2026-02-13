using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using BCrypt.Net;
using LegislativoTimer.Wpf.Models;
using Microsoft.Data.Sqlite;

namespace LegislativoTimer.Wpf.Services;

public sealed class DatabaseService
{
    private readonly string _dbPath;

    public DatabaseService(string dbPath)
    {
        _dbPath = dbPath;
    }

    public bool ValidateLogin(string username, string password, out string message)
    {
        message = string.Empty;
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            message = "Usuario e senha obrigatorios.";
            return false;
        }

        if (!File.Exists(_dbPath))
        {
            message = "Banco de dados nao encontrado.";
            return false;
        }

        try
        {
            using var connection = new SqliteConnection($"Data Source={_dbPath}");
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT senha, data_expiracao FROM usuarios WHERE usuario = $usuario";
            command.Parameters.AddWithValue("$usuario", username);

            using var reader = command.ExecuteReader();
            if (!reader.Read())
            {
                message = "Usuario nao encontrado.";
                return false;
            }

            var senhaDb = reader.IsDBNull(0) ? string.Empty : reader.GetString(0);
            var dataExp = reader.IsDBNull(1) ? string.Empty : reader.GetString(1);

            var senhaValida = false;
            if (senhaDb.StartsWith("$2"))
            {
                senhaValida = BCrypt.Net.BCrypt.Verify(password, senhaDb);
            }
            else
            {
                senhaValida = password == senhaDb;
            }

            if (!senhaValida)
            {
                message = "Senha invalida.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(dataExp))
            {
                if (DateTime.TryParseExact(dataExp, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var exp))
                {
                    if (DateTime.Now.Date > exp.Date)
                    {
                        message = "Licenca expirada.";
                        return false;
                    }
                }
            }

            return true;
        }
        catch
        {
            message = "Erro ao validar credenciais.";
            return false;
        }
    }

    /// <summary>Retorna true se o usuário tem perfil de administrador (pode gerenciar usuários e configurações).</summary>
    public bool IsUserAdmin(string username)
    {
        if (string.IsNullOrWhiteSpace(username) || !File.Exists(_dbPath))
            return false;
        try
        {
            using var connection = new SqliteConnection($"Data Source={_dbPath}");
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT admin FROM usuarios WHERE usuario = $usuario";
            command.Parameters.AddWithValue("$usuario", username.Trim());
            var obj = command.ExecuteScalar();
            return obj != null && obj != DBNull.Value && Convert.ToInt32(obj) == 1;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Retorna a data de expiracao do usuario formatada para exibicao (Validade: dd/MM/yyyy ou Sem restricao).</summary>
    public string GetUserExpirationDisplay(string username)
    {
        if (string.IsNullOrWhiteSpace(username) || !File.Exists(_dbPath))
            return "Validade: --";

        try
        {
            using var connection = new SqliteConnection($"Data Source={_dbPath}");
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT data_expiracao FROM usuarios WHERE usuario = $usuario";
            command.Parameters.AddWithValue("$usuario", username);
            var obj = command.ExecuteScalar();
            if (obj == null || obj == DBNull.Value || string.IsNullOrWhiteSpace(obj.ToString()))
                return "Validade: Sem restricao";

            if (DateTime.TryParseExact(obj.ToString()!, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var exp))
                return $"Validade: {exp:dd/MM/yyyy}";
            return "Validade: --";
        }
        catch
        {
            return "Validade: --";
        }
    }

    public IReadOnlyList<UserRecord> ListUsers()
    {
        var result = new List<UserRecord>();
        if (!File.Exists(_dbPath))
        {
            return result;
        }

        using var connection = new SqliteConnection($"Data Source={_dbPath}");
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, usuario, admin, data_expiracao FROM usuarios ORDER BY usuario";
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            DateTime? expiration = null;
            var expirationText = reader.IsDBNull(3) ? string.Empty : reader.GetString(3);
            if (DateTime.TryParseExact(expirationText, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
            {
                expiration = parsed;
            }

            result.Add(new UserRecord
            {
                Id = reader.GetInt32(0),
                Username = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                IsAdmin = !reader.IsDBNull(2) && reader.GetInt32(2) == 1,
                ExpirationDate = expiration
            });
        }

        return result;
    }

    public bool CreateUser(string username, string password, bool isAdmin, DateTime expirationDate, out string message)
    {
        message = string.Empty;
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            message = "Usuario e senha obrigatorios.";
            return false;
        }

        try
        {
            using var connection = new SqliteConnection($"Data Source={_dbPath}");
            connection.Open();

            using var checkCommand = connection.CreateCommand();
            checkCommand.CommandText = "SELECT COUNT(1) FROM usuarios WHERE usuario = $usuario";
            checkCommand.Parameters.AddWithValue("$usuario", username.Trim());
            var exists = Convert.ToInt32(checkCommand.ExecuteScalar()) > 0;
            if (exists)
            {
                message = "Usuario ja existe.";
                return false;
            }

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(password.Trim());

            using var insertCommand = connection.CreateCommand();
            insertCommand.CommandText = @"
                INSERT INTO usuarios (usuario, senha, admin, data_expiracao)
                VALUES ($usuario, $senha, $admin, $expiracao)";
            insertCommand.Parameters.AddWithValue("$usuario", username.Trim());
            insertCommand.Parameters.AddWithValue("$senha", passwordHash);
            insertCommand.Parameters.AddWithValue("$admin", isAdmin ? 1 : 0);
            insertCommand.Parameters.AddWithValue("$expiracao", expirationDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            insertCommand.ExecuteNonQuery();
            return true;
        }
        catch
        {
            message = "Erro ao criar usuario.";
            return false;
        }
    }

    public bool DeleteUser(int userId, out string message)
    {
        message = string.Empty;
        try
        {
            using var connection = new SqliteConnection($"Data Source={_dbPath}");
            connection.Open();

            using var deleteCommand = connection.CreateCommand();
            deleteCommand.CommandText = "DELETE FROM usuarios WHERE id = $id";
            deleteCommand.Parameters.AddWithValue("$id", userId);
            var rows = deleteCommand.ExecuteNonQuery();
            if (rows == 0)
            {
                message = "Usuario nao encontrado.";
                return false;
            }

            return true;
        }
        catch
        {
            message = "Erro ao remover usuario.";
            return false;
        }
    }

    public bool UpdateUserPassword(int userId, string newPassword, out string message)
    {
        message = string.Empty;
        if (string.IsNullOrWhiteSpace(newPassword))
        {
            message = "Nova senha obrigatoria.";
            return false;
        }

        try
        {
            using var connection = new SqliteConnection($"Data Source={_dbPath}");
            connection.Open();
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(newPassword.Trim());

            using var updateCommand = connection.CreateCommand();
            updateCommand.CommandText = "UPDATE usuarios SET senha = $senha WHERE id = $id";
            updateCommand.Parameters.AddWithValue("$senha", passwordHash);
            updateCommand.Parameters.AddWithValue("$id", userId);
            var rows = updateCommand.ExecuteNonQuery();
            if (rows == 0)
            {
                message = "Usuario nao encontrado.";
                return false;
            }

            return true;
        }
        catch
        {
            message = "Erro ao atualizar senha.";
            return false;
        }
    }
}
