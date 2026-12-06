
using PastelcaseApp.Connection;
using PastelcaseApp.Models;
using Microsoft.Data.Sqlite;

namespace PastelcaseApp.Repository
{
    public class PastelRepository(AppDbCon dbCon)
    {
      private readonly AppDbCon _dbCon = dbCon;
      public List<Pastel> FindAll()
      {
        List<Pastel> Pastel = new();

        using var connection = _dbCon.GetConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM pastel";

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            Pastel.Add(new Pastel
            {
                idPastel = reader.GetInt32(reader.GetOrdinal("id_pastel")),
                Nombre = reader.GetString(reader.GetOrdinal("nombre")),
                Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion"))
                    ? ""
                    : reader.GetString(reader.GetOrdinal("descripcion")),
                Precio = reader.GetString(reader.GetOrdinal("precio"))
            });
        }

        return Pastel;
      }
      public bool ExistOne()
      {
        using var connection = _dbCon.GetConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT EXISTS(SELECT 1 FROM pastel)";

        return Convert.ToBoolean(command.ExecuteScalar());
      }

      public int Delete(int id)
      {
        using var connection = _dbCon.GetConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM pastel WHERE id_pastel = @id";
        command.Parameters.AddWithValue("@id", id);

        return command.ExecuteNonQuery();
      }

      public int Create(string nombre, string descripcion, int precio)
      {
        using var connection = _dbCon.GetConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = @"INSERT INTO pastel (nombre, descripcion, precio)
                                VALUES (@nombre, @descripcion, @precio)";

        command.Parameters.AddWithValue("@nombre", nombre);
        command.Parameters.AddWithValue("@descripcion", descripcion);
        command.Parameters.AddWithValue("@precio", precio);

        return command.ExecuteNonQuery();
      }

      public int Update(int id, string nombre, string descripcion, int precio)
      {
        using var connection = _dbCon.GetConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = @"UPDATE pastel
                                SET nombre = @nombre,
                                    descripcion = @descripcion,
                                    precio = @precio
                                WHERE id_pastel = @id";

        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@nombre", nombre);
        command.Parameters.AddWithValue("@descripcion", descripcion);
        command.Parameters.AddWithValue("@precio", precio);

        return command.ExecuteNonQuery();
      }

        internal int Create(string name, string description, decimal price) {
            throw new NotImplementedException();
        }
    }
}
