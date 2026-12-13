using System;
using Npgsql;

namespace VeterinerKlinigi
{
    internal static class Veritabani
    {
        public static NpgsqlConnection BaglantiOlustur()
        {
            NpgsqlConnectionStringBuilder ayarlar =
                new NpgsqlConnectionStringBuilder();

            ayarlar.Host = "localhost";
            ayarlar.Port = 5432;
            ayarlar.Database = "VeterinerKlinigi";
            ayarlar.Username = "postgres";
            ayarlar.Password = Environment.GetEnvironmentVariable(
     "VETERINER_DB_PASSWORD",
     EnvironmentVariableTarget.User);

            return new NpgsqlConnection(ayarlar.ConnectionString);
        }
    }
}