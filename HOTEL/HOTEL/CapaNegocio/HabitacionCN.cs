using HOTEL.CapaDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace HOTEL.CapaNegocio
{
    public class HabitacionCN
    {
        //Objeto DAO
        HabitacionDAO objetoDAO = new HabitacionDAO();

        //Metodo para guardar una habitacion 
        public int GuardarHabitacion(int idHotel, string numero, string tipo, decimal precio, string estado)
        {
            return objetoDAO.GuardarHabitacion(idHotel, numero, tipo, precio, estado);
        }

        //Metodo para modificar una habitacion
        public int ModificarHabitacion(int idHabitacion, int idHotel, string numero, string tipo, decimal precio, string estado)
        {
            return objetoDAO.ModificarHabitacion(idHabitacion, idHotel, numero, tipo, precio, estado);
        }

        //Metodo para eliminar una habitacion
        public int EliminarHabitacion(int idHabitacion)
        {
            return objetoDAO.EliminarHabitacion(idHabitacion);
        }

        //Metodo para mostrar las habitaciones
        public DataTable MostrarHabitaciones()
        {
            return objetoDAO.ListaHabitaciones();
        }

        //Metodo para cargar los hoteles
        public DataTable ComboHoteles()
        {
            return objetoDAO.ComboHoteles();
        }

        //Metodo para buscar  las habitaciones
        public DataTable BuscarHabitaciones(string hotel, string estado, string tipo)
        {
            return objetoDAO.BuscarHabitaciones(hotel, estado, tipo);
        }

        //Metodo para buscar con hash
        public bool BuscarNumeroHash(string numero)
        {
            return objetoDAO.BuscarNumeroHash(numero);
        }
    }
}
