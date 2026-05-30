using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace HOTEL.CapaDatos
{
    //Clase para manejar las consultas de habitaciones
    public class HabitacionDAO
    {
        //Objeto tabla hash para buscar habitaciones rápidamente
        HabitacionHash hashHabitaciones = new HabitacionHash();

        //Metodo para guardar habitaciones
        public int GuardarHabitacion(int idHotel, string numero, string tipo, decimal precio, string estado)
        {
           
            int resultado = 0; //Variable para guardar resultado

            SqlConnection conex = Conexion.GetConexion().crearConexion();//Conexion a la base de datos

            //Consulta insertar
            string query = @"INSERT INTO Habitaciones(id_hotel,numero,tipo,precio,estado)
            VALUES(@idHotel,@numero,@tipo,@precio,@estado)";

            SqlCommand cmd = new SqlCommand(query, conex); //Comando SQL

            //Los Parametros
            cmd.Parameters.AddWithValue("@idHotel", idHotel);

            cmd.Parameters.AddWithValue("@numero", numero);

            cmd.Parameters.AddWithValue("@tipo", tipo);

            cmd.Parameters.AddWithValue("@precio", precio);

            cmd.Parameters.AddWithValue("@estado", estado);

           
            conex.Open(); //Abrir conexion

            resultado = cmd.ExecuteNonQuery(); //Ejecutar consulta

            conex.Close(); //Cerrar conexion

            //Crear objeto habitacion para agregarlo a la tabla hash
            Habitacion nueva = new Habitacion();

            nueva.IdHotel = idHotel;

            nueva.Numero = numero;

            nueva.Tipo = tipo;

            nueva.Precio = precio;

            nueva.Estado = estado;

            
            hashHabitaciones.AgregarHabitacion(nueva); //Guardar habitacion en tabla hash


            return resultado; //Retornar resultado
        }

        //Metodo para modificar habitaciones
        public int ModificarHabitacion(int idHabitacion, int idHotel, string numero, string tipo, decimal precio, string estado)
        {
 
            int resultado = 0; //Variable resultado

            
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion

            //Consulta update
            string query = @"UPDATE Habitaciones
            SET id_hotel=@idHotel,
            numero=@numero,
            tipo=@tipo,
            precio=@precio,
            estado=@estado
            WHERE id_habitacion=@id";

            SqlCommand cmd = new SqlCommand(query, conex); //Comando SQL

            //Parametros
            cmd.Parameters.AddWithValue("@idHotel", idHotel);

            cmd.Parameters.AddWithValue("@numero", numero);

            cmd.Parameters.AddWithValue("@tipo", tipo);

            cmd.Parameters.AddWithValue("@precio", precio);

            cmd.Parameters.AddWithValue("@estado", estado);

            cmd.Parameters.AddWithValue("@id", idHabitacion);

            conex.Open(); //Abrir conexion

            //Ejecutar consulta
            resultado = cmd.ExecuteNonQuery();

            //Cerrar conexion
            conex.Close();

            //Retornar resultado
            return resultado;
        }

        //Metodo para eliminar habitaciones
        public int EliminarHabitacion(int idHabitacion)
        {
            
            int resultado = 0; //Variable resultado

            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion

            //Consulta delete
            string query = "DELETE FROM Habitaciones WHERE id_habitacion=@id";

            SqlCommand cmd = new SqlCommand(query, conex); //Comando SQL

            //Parametro id
            cmd.Parameters.AddWithValue("@id", idHabitacion);

            conex.Open(); //Abre conexion

            resultado = cmd.ExecuteNonQuery(); //Ejecuta consulta

            conex.Close(); //Cierra conexion

            return resultado; //Retornar resultado
        }

        //Metodo para mostrar habitaciones
        public DataTable ListaHabitaciones()
        {
            //Conexion
            SqlConnection conex = Conexion.GetConexion().crearConexion();

            //Tabla para guardar datos
            DataTable tabla = new DataTable();

            //Consulta select
            string consulta = @"SELECT h.id_habitacion,
            ho.nombre AS Hotel,
            h.numero,
            h.tipo,
            h.precio,
            h.estado
            FROM Habitaciones h
            INNER JOIN Hoteles ho
            ON h.id_hotel = ho.id_hotel";

            SqlDataAdapter da = new SqlDataAdapter(consulta, conex);//Adaptador


            da.Fill(tabla); //Llenar tabla

            return tabla; //Retornar tabla
        }

        //Metodo para cargar hoteles en combobox
        public DataTable ComboHoteles()
        {
            SqlConnection conex = Conexion.GetConexion().crearConexion(); //Conexion

            DataTable tabla = new DataTable(); //Tabla

            //Consulta
            string consulta = "SELECT * FROM Hoteles";

            //Adaptador
            SqlDataAdapter da = new SqlDataAdapter(consulta, conex);

            da.Fill(tabla); //Llenar tabla

           
            return tabla; //Retornar tabla
        }

        //Metodo para buscar habitaciones utilizando filtros
        public DataTable BuscarHabitaciones(string buscar, string estado, string tipo)
        {
            //Conexion
            SqlConnection conex = Conexion.GetConexion().crearConexion();

            //Tabla
            DataTable tabla = new DataTable();

            //Consulta SQL
            string consulta = @"SELECT h.id_habitacion,
                                ho.nombre AS Hotel,
                                h.numero,
                                h.tipo,
                                h.precio,
                                h.estado
                                FROM Habitaciones h
                                INNER JOIN Hoteles ho
                                ON h.id_hotel = ho.id_hotel
                                WHERE (h.numero LIKE @buscar OR ho.nombre LIKE @buscar)
                                AND h.estado LIKE @estado AND h.tipo LIKE @tipo";
            
            SqlCommand cmd = new SqlCommand(consulta, conex);//Comando SQL

            //Parametro buscar
            cmd.Parameters.AddWithValue("@buscar", "%" + buscar.Trim() + "%");

            //Parametro estado
            cmd.Parameters.AddWithValue("@estado", "%" + estado.Trim() + "%");

            //Parametro tipo
            cmd.Parameters.AddWithValue("@tipo", "%" + tipo.Trim() + "%");

            //Adaptador
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            //Llenar tabla
            da.Fill(tabla);

            //Retornar tabla
            return tabla;
        }

        //Metodo para buscar habitaciones utilizando tabla hash
        public bool BuscarNumeroHash(string numero)
        {
            return hashHabitaciones.BuscarHabitacion(numero);//Retornar resultado de busqueda
        }
    }
}
