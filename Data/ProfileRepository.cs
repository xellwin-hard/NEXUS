using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using NexusForms.Gameplay;

namespace NexusV2.Data;

/// <summary>
/// Persiste la progresión global del jugador en SQL Server.
/// El guardado local JSON sigue siendo la copia de seguridad para jugar sin conexión.
/// </summary>
public sealed class ProfileRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = false
    };

    public void Save(int playerId, GameProfile profile)
    {
        if (playerId <= 0)
            throw new ArgumentOutOfRangeException(nameof(playerId));
        ArgumentNullException.ThrowIfNull(profile);

        profile.Normalize();
        profile.Settings.Normalize();
        string json = JsonSerializer.Serialize(profile, JsonOptions);

        using SqlConnection connection = NexusDbConnectionFactory.Create();
        connection.Open();
        using SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            using SqlCommand command = new("""
                UPDATE dbo.PerfilesNEXUS WITH (UPDLOCK, HOLDLOCK)
                SET DatosPerfil = @DatosPerfil,
                    FechaActualizacion = SYSUTCDATETIME()
                WHERE IdJugador = @IdJugador;

                IF @@ROWCOUNT = 0
                BEGIN
                    INSERT INTO dbo.PerfilesNEXUS (IdJugador, DatosPerfil)
                    VALUES (@IdJugador, @DatosPerfil);
                END;
                """, connection, transaction);

            command.Parameters.Add("@IdJugador", SqlDbType.Int).Value = playerId;
            command.Parameters.Add("@DatosPerfil", SqlDbType.NVarChar, -1).Value = json;
            command.ExecuteNonQuery();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public GameProfile? Load(int playerId)
    {
        if (playerId <= 0)
            throw new ArgumentOutOfRangeException(nameof(playerId));

        using SqlConnection connection = NexusDbConnectionFactory.Create();
        connection.Open();

        using SqlCommand command = new("""
            SELECT DatosPerfil
            FROM dbo.PerfilesNEXUS
            WHERE IdJugador = @IdJugador;
            """, connection);
        command.Parameters.Add("@IdJugador", SqlDbType.Int).Value = playerId;

        object? result = command.ExecuteScalar();
        if (result is not string json || string.IsNullOrWhiteSpace(json))
            return null;

        GameProfile? profile = JsonSerializer.Deserialize<GameProfile>(json, JsonOptions);
        if (profile is null || profile.SchemaVersion != 1)
            throw new InvalidDataException("El perfil SQL no tiene una versión compatible.");

        profile.Normalize();
        profile.Settings.Normalize();
        return profile;
    }
}
