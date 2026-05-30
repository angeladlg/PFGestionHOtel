using HOTEL.CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GestionDeHotel.Utilidades;

namespace HOTEL.CapaPresentacion
{
    public partial class FrmHabitacion : Form
    {
        HabitacionCN objetoCN = new HabitacionCN(); //Objeto de la capa negocio

        int idHabitacionSeleccionada = 0; //Variable para guardar el id seleccionado
        public FrmHabitacion()
        {
            InitializeComponent();
            TemaForm.AplicarTema(this); //Aplica el tema al formulario
        }

        private void FrmHabitacion_Load(object sender, EventArgs e)
        {
            MostrarHabitaciones(); //Muestra las habitaciones

            CargarHoteles();//Carga los nombres de los hoteles en el comboBox

            CargarHotelesFiltro(); //Carga los hoteles en el filtro

            CargarTipos(); //Carga los tipos de Habitaciones en el comoBox

            CargarTiposFiltro(); //Carga los tipo de hoteles en el Filtro

            CargarEstados(); //Carga los Estados de Habitaciones en el ComboBoz

            CargarEstadosFiltro(); //Carga los Estados de Habitaciones en el filtro
        }

        //Metodo para mostrar las habitaciones
        private void MostrarHabitaciones()
        {
            dgvHabitaciones.DataSource = objetoCN.MostrarHabitaciones();
        }

        //Metodo para cargar los hoteles
        private void CargarHoteles()
        {
            //Cargar datos desde base de datos
            cbHotel.DataSource = objetoCN.ComboHoteles();

            //Mostrar nombre del hotel
            cbHotel.DisplayMember = "nombre";

            //Guardar id del hotel
            cbHotel.ValueMember = "id_hotel";
        }

        //Metodo para cargar los hoteles en filtros
        private void CargarHotelesFiltro()
        {
            //Tabla para guardar los hoteles
            DataTable tabla = objetoCN.ComboHoteles();

            //Fila para opcion todos
            DataRow fila = tabla.NewRow();

            fila["nombre"] = "Todos";
            
            tabla.Rows.InsertAt(fila, 0); //Inserta la  opcion

            cbFiltroHotel.DataSource = tabla; //Asigna al combobox

            //Muestrar el nombre
            cbFiltroHotel.DisplayMember = "nombre";

            //Guarda el nombre
            cbFiltroHotel.ValueMember = "nombre";
        }

        //Metodo para cargar tipos de habitaciones
        private void CargarTipos()
        {
            cbTipo.Items.Add("Simple");

            cbTipo.Items.Add("Doble");

            cbTipo.Items.Add("Suite");

            cbTipo.Items.Add("Familiar");

            cbTipo.Items.Add("Presidencial");

            cbTipo.SelectedIndex = 0;
        }


        //Metodo para cargar filtros de tipos de la habitaciones al ComoBox
        private void CargarTiposFiltro()
        {
            cbFiltroTipo.Items.Add("Todos");

            cbFiltroTipo.Items.Add("Simple");

            cbFiltroTipo.Items.Add("Doble");

            cbFiltroTipo.Items.Add("Suite");

            cbFiltroTipo.Items.Add("Familiar");

            cbFiltroTipo.Items.Add("Presidencial");

            cbFiltroTipo.SelectedIndex = 0;
        }


        //Metodo para cargar los estados de las habitaciones
        private void CargarEstados()
        {
            cbEstado.Items.Add("Disponible");

            cbEstado.Items.Add("Ocupada");

            cbEstado.SelectedIndex = 0;
        }

        //Metodo para cargar los estados en el filtro
        private void CargarEstadosFiltro()
        {
            cbFiltroEstado.Items.Add("Todos");

            cbFiltroEstado.Items.Add("Disponible");

            cbFiltroEstado.Items.Add("Ocupada");

            cbFiltroEstado.SelectedIndex = 0;
        }

        private void btnGuardarHabitacion_Click(object sender, EventArgs e)
        {
            //Guardar habitación
            int resultado = objetoCN.GuardarHabitacion(
            Convert.ToInt32(cbHotel.SelectedValue),
            txtNumero.Text,
            cbTipo.Text,
            Convert.ToDecimal(txtPrecio.Text),
            cbEstado.Text);

            //Verifica el resultado
            if (resultado > 0)
            {
                MessageBox.Show("Habitación guardada");

                //Actualiza la tabla
                MostrarHabitaciones();
            }
        }


        private void btnEliminarHabitacion_Click(object sender, EventArgs e)
        {
            //Verifica si se selecciono una habitación
            if (idHabitacionSeleccionada > 0)
            {
                //Elimina la habitacion
                int resultado = objetoCN.EliminarHabitacion(idHabitacionSeleccionada);

                //Verifica el resultado
                if (resultado > 0)
                {
                    MessageBox.Show("Habitación eliminada");

                    //Actualiza la tabla
                    MostrarHabitaciones();
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar");
                }
            }
            else
            {
                MessageBox.Show("Seleccione una habitación para eliminar");
            }
        }
        

        private void btnModificarHabitacion_Click(object sender, EventArgs e)
        {
            //Verificar si se selecciono una habitacion
            if (idHabitacionSeleccionada > 0)
            {
                //Modifica la habitacion
                int resultado = objetoCN.ModificarHabitacion(
                idHabitacionSeleccionada,
                Convert.ToInt32(cbHotel.SelectedValue),
                txtNumero.Text,
                cbTipo.Text,
                Convert.ToDecimal(txtPrecio.Text),
                cbEstado.Text);

                //Verifica el resultado
                if (resultado > 0)
                {
                    MessageBox.Show("Habitación modificada");

                    //Actualiza la tabla
                    MostrarHabitaciones();
                }
                else
                {
                    MessageBox.Show("Error al modificar");
                }
            }
            else
            {
                MessageBox.Show("Seleccione una habitación para modificar");
            }
        }

        private void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            //Muestra todas las habitaciones
            MostrarHabitaciones();
        }
        //Botón para buscar habitaciones
        private void btnBuscarHotel_Click(object sender, EventArgs e)
        {

            //Guarda resultados
            DataTable tabla = objetoCN.BuscarHabitaciones(txtBuscarHabitacion.Text,
            cbFiltroEstado.Text == "Todos" ? "" : cbFiltroEstado.Text,
            cbFiltroTipo.Text == "Todos" ? "" : cbFiltroTipo.Text);

            //Mostrar resultados
            dgvHabitaciones.DataSource = tabla;

            //Verifica si no encontro resultados
            if (tabla.Rows.Count == 0)
            {
                MessageBox.Show("No se encontraron habitaciones");
            }
        }
        
        //ComboBox que ayuda a filtrar el nombre del hotel 
        private void cbFiltroHotel_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Filtra las habitaciones
            dgvHabitaciones.DataSource = objetoCN.BuscarHabitaciones(
            cbFiltroHotel.Text == "Todos" ? "" : cbFiltroHotel.Text,
            cbFiltroEstado.Text == "Todos" ? "" : cbFiltroEstado.Text,
            cbFiltroTipo.Text == "Todos" ? "" : cbFiltroTipo.Text);
        }
        //ComboBox que ayuda a fiiltrar el Estado de la habitación 
        private void cbFiltroEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Filtra las  habitaciones
            dgvHabitaciones.DataSource = objetoCN.BuscarHabitaciones(
            cbFiltroHotel.Text == "Todos" ? "" : cbFiltroHotel.Text,
            cbFiltroEstado.Text == "Todos" ? "" : cbFiltroEstado.Text,
            cbFiltroTipo.Text == "Todos" ? "" : cbFiltroTipo.Text);
        }

        //ComboBox que ayuda a filtrar el Tipo de habitación 
        private void cbFiltroTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Filtra las  habitaciones
            dgvHabitaciones.DataSource = objetoCN.BuscarHabitaciones(
            cbFiltroHotel.Text == "Todos" ? "" : cbFiltroHotel.Text,
            cbFiltroEstado.Text == "Todos" ? "" : cbFiltroEstado.Text,
            cbFiltroTipo.Text == "Todos" ? "" : cbFiltroTipo.Text);
        }

        private void dgvHabitaciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //Verifica si hay una fila seleccionada
            if (e.RowIndex >= 0)
            {
                //Guarda la  fila
                DataGridViewRow fila = dgvHabitaciones.Rows[e.RowIndex];

                //Guarda el  id seleccionado
                idHabitacionSeleccionada = Convert.ToInt32(fila.Cells["id_habitacion"].Value);

                //Muestra los datos
                txtNumero.Text = fila.Cells["numero"].Value.ToString();

                cbTipo.Text = fila.Cells["tipo"].Value.ToString();

                txtPrecio.Text = fila.Cells["precio"].Value.ToString();

                cbEstado.Text = fila.Cells["estado"].Value.ToString();
            }
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close(); //Cierra el formulario actual para regresar al menú principal
        }
    }
}
