using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Proyecto_de_Ventas
{
    public partial class Pantalla2 : UserControl
    {
        public Pantalla2()
        {
            InitializeComponent();

            this.Load += Pantalla2_Load;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }



        // EN ESTE CODIGO DE AQUI SE PROGAMARA TODA LA LOGICA DE EL BOTON 
        // BOTON ATRAS

        //==========================================================//
        //                B O T O N     A T R A S                  //
        //========================================================//

        /*                     |
         *                     |
         *                    \|/
         *                     V                                   */

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Buscamos el Panel contenedor en el formulario principal (Form1)
            // 'this.Parent' hace referencia al panel donde está metido este Frame 1

            Control panelPrincipal = this.Parent;

            if (panelPrincipal != null)
            {
                // 2. Limpiamos el Frame 1 del panel
                panelPrincipal.Controls.Clear();

                // 3. Instanciamos el Frame 2 (la pantalla de la venta)
                Pantalla1 Frame_Inicial = new Pantalla1();
                Frame_Inicial.Dock = DockStyle.Fill;

                // 4. Agregamos el Frame 2 al panel principal
                panelPrincipal.Controls.Add(Frame_Inicial);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // que debo de hacer si quuero configurar esto para que me de los datos de 
            // la base de datos

        }

        // se encarg de obtener los productos   

        private void CargarProductos()
        {
            try
            {
                ProductoDatos datos = new ProductoDatos();

                var productos = datos.ObtenerProductos();

                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }




        // este sera el evento qu usaremos para cargar pantalla 2 pero no ncesariamente los productos 
        private void Pantalla2_Load(object sender, EventArgs e)
        {
            CargarProductos();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }



        // este se encarga de obtener los productos 



    }
}
