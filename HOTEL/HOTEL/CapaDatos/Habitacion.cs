using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HOTEL.CapaDatos
{
    //Clase para guardar los datos de las habitaciones
    public class Habitacion
    {
        public int IdHabitacion; //Id de la habitacion

        public int IdHotel;    //Id del hotel

        public string Numero; //Numero de habitacion

        public string Tipo; //Tipo de habitacion

        public decimal Precio; //Precio

        public string Estado; //Estado

        //Constructor vacio
        public Habitacion()
        {

        }
    }
}
