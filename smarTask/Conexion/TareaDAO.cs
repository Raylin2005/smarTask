using Microsoft.Data.SqlClient;
using smarTask.Datos.Conexion;
using smarTask.Negocio.Models;
using System;
using System.Collections.Generic;

namespace smarTask.Datos
{
    public class TareaDAO
    {
        public List<Tarea> ObtenerTodas()
        {
            List<Tarea> lista = new();

            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                conn.Open();

                string sql = "SELECT * FROM Tareas";
                SqlCommand cmd = new(sql, conn);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader["Id"]);
                    string nombre = reader["Titulo"].ToString();
                    string descripcion = reader["Descripcion"].ToString();
                    DateTime fecha = Convert.ToDateTime(reader["Fecha"]);
                    string prioridad = reader["Prioridad"].ToString();
                    string tipo = reader["Tipo"].ToString();

                    if (tipo == "Recurrente")
                    {
                        int frecuencia = reader["FrecuenciaDias"] != DBNull.Value
                            ? Convert.ToInt32(reader["FrecuenciaDias"])
                            : 0;

                        lista.Add(new TareaRecurrente(id, nombre, descripcion, fecha, prioridad, frecuencia));
                    }
                    else
                    {
                        lista.Add(new TareaNormal(id, nombre, descripcion, fecha, prioridad));
                    }
                }
            }

            return lista;
        }

        public Tarea ObtenerPorId(int id)
        {
            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                conn.Open();

                string sql = "SELECT * FROM Tareas WHERE Id = @id";
                SqlCommand cmd = new(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    string nombre = reader["Titulo"].ToString();
                    string descripcion = reader["Descripcion"].ToString();
                    DateTime fecha = Convert.ToDateTime(reader["Fecha"]);
                    string prioridad = reader["Prioridad"].ToString();
                    string tipo = reader["Tipo"].ToString();

                    if (tipo == "Recurrente")
                    {
                        int frecuencia = reader["FrecuenciaDias"] != DBNull.Value
                            ? Convert.ToInt32(reader["FrecuenciaDias"])
                            : 0;

                        return new TareaRecurrente(id, nombre, descripcion, fecha, prioridad, frecuencia);
                    }

                    return new TareaNormal(id, nombre, descripcion, fecha, prioridad);
                }
            }

            return null;
        }

        public void Insertar(Tarea tarea)
        {
            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                conn.Open();

                string sql = @"INSERT INTO Tareas 
                (Titulo, Descripcion, Fecha, Prioridad, Tipo, FrecuenciaDias)
                VALUES (@titulo, @desc, @fecha, @prio, @tipo, @freq)";

                SqlCommand cmd = new(sql, conn);

                cmd.Parameters.AddWithValue("@titulo", tarea.Nombre);
                cmd.Parameters.AddWithValue("@desc", tarea.Descripcion);
                cmd.Parameters.AddWithValue("@fecha", tarea.Fecha);
                cmd.Parameters.AddWithValue("@prio", tarea.Prioridad);
                cmd.Parameters.AddWithValue("@tipo", tarea.ObtenerTipo());

                if (tarea is TareaRecurrente tr)
                    cmd.Parameters.AddWithValue("@freq", tr.FrecuenciaDias);
                else
                    cmd.Parameters.AddWithValue("@freq", DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Tarea tarea)
        {
            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                conn.Open();

                string sql = @"UPDATE Tareas SET 
                    Titulo=@titulo,
                    Descripcion=@desc,
                    Fecha=@fecha,
                    Prioridad=@prio,
                    Tipo=@tipo,
                    FrecuenciaDias=@freq
                    WHERE Id=@id";

                SqlCommand cmd = new(sql, conn);

                cmd.Parameters.AddWithValue("@id", tarea.Id);
                cmd.Parameters.AddWithValue("@titulo", tarea.Nombre);
                cmd.Parameters.AddWithValue("@desc", tarea.Descripcion);
                cmd.Parameters.AddWithValue("@fecha", tarea.Fecha);
                cmd.Parameters.AddWithValue("@prio", tarea.Prioridad);
                cmd.Parameters.AddWithValue("@tipo", tarea.ObtenerTipo());

                if (tarea is TareaRecurrente tr)
                    cmd.Parameters.AddWithValue("@freq", tr.FrecuenciaDias);
                else
                    cmd.Parameters.AddWithValue("@freq", DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection conn = ConexionBD.ObtenerConexion())
            {
                conn.Open();

                string sql = "DELETE FROM Tareas WHERE Id=@id";
                SqlCommand cmd = new(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }
        }
    }
}