using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Proyecto_de_Ventas
{

    // =========================================//
    //     I M P O R T A N T I S I M O  ! ! !   //
    // =========================================//

    /* TENER EN CUENTA QUE PANTALLA1 SE REFIERE AL FRAME PRINCIPAL DE INCIO CON LOS 3 BOTONES*/
    public partial class Pantalla1 : UserControl

    {
        public Pantalla1()
        {
            InitializeComponent();
        }

        // BOTÓN NUEVA VENTA
        private void button1_Click(object sender, EventArgs e)
        {
            Form1 formulario = (Form1)this.ParentForm;

            formulario.IrAPantalla2();
        }


        // ESTO ES SOLO UN LABEL 
        private void label1_Click(object sender, EventArgs e)
        {
        }






        // EN ESTE CODIGO DE AQUI SE PROGAMARA TODA LA LOGICA DE EL BOTON 
        // NUEVA VENTA

        //========================================================//
        //         B O T O N   N U E V A    V E N T A             //
        //========================================================//

        /*                     |
         *                     |
         *                    \|/
         *                     V                                     */

        private void button1_Click_1(object sender, EventArgs e)
        {

            // 1. Buscamos el Panel contenedor en el formulario principal (Form1)
            // 'this.Parent' hace referencia al panel donde está metido este Frame 1

            Control panelPrincipal = this.Parent;

            if (panelPrincipal != null)
            {
                // 2. Limpiamos el Frame 1 del panel
                panelPrincipal.Controls.Clear();

                // 3. Instanciamos el Frame 2 (la pantalla de la venta)
                Pantalla2 miFrame2 = new Pantalla2();
                miFrame2.Dock = DockStyle.Fill;

                // 4. Agregamos el Frame 2 al panel principal
                panelPrincipal.Controls.Add(miFrame2);
            }











            // EN ESTE CODIGO DE AQUI SE PROGAMARA TODA LA LOGICA DE EL BOTON 
            // ELIMINAR PRODUCTO

            //==========================================================//
            //    B O T O N   E L I M I N A R   P R O D U C T O        //
            //========================================================//

            /*                     |
             *                     |
             *                    \|/
             *                     V                                        */
        }

        private void button2_Click(object sender, EventArgs e)
        {

            // 1. Buscamos el Panel contenedor en el formulario principal (Form1)
            // 'this.Parent' hace referencia al panel donde está metido este Frame 1

            Control panelPrincipal = this.Parent;

            if (panelPrincipal != null)
            {
                // 2. Limpiamos el Frame 1 del panel
                panelPrincipal.Controls.Clear();

                // 3. Instanciamos el Frame 2 (la pantalla de la venta)
                Frame_ELIMINAR_PRODUCTO_ Frame_ELIMINAR_PRODUCTO_ = new Frame_ELIMINAR_PRODUCTO_();
                Frame_ELIMINAR_PRODUCTO_.Dock = DockStyle.Fill;

                // 4. Agregamos el Frame 2 al panel principal
                panelPrincipal.Controls.Add(Frame_ELIMINAR_PRODUCTO_);
            }

        }










        // EN ESTE CODIGO DE AQUI SE PROGAMARA TODA LA LOGICA DE EL BOTON 
        // FINALIZAR VENTA

        //==========================================================//
        //    B O T O N   F I N A L I Z A R    V E N T A           //
        //========================================================//

        /*                     |
         *                     |
         *                    \|/
         *                     V                                   */

        private void button3_Click(object sender, EventArgs e)
        {

            // 1. Buscamos el Panel contenedor en el formulario principal (Form1)
            // 'this.Parent' hace referencia al panel donde está metido este Frame 1

            Control panelPrincipal = this.Parent;

            if (panelPrincipal != null)
            {
                // 2. Limpiamos el Frame 1 del panel
                panelPrincipal.Controls.Clear();

                // 3. Instanciamos el Frame 2 (la pantalla de la venta)
                Frame_Finalizar_Venta Frame_Finalizar_Venta = new Frame_Finalizar_Venta();
                Frame_Finalizar_Venta.Dock = DockStyle.Fill;

                // 4. Agregamos el Frame 2 al panel principal
                panelPrincipal.Controls.Add(Frame_Finalizar_Venta);
            }

        }

        private void Pantalla1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
