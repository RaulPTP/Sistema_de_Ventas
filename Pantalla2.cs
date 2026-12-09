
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
        // Lista que almacenará los productos seleccionados
        private BindingList<Producto_Carrito> carrito =
            new BindingList<Producto_Carrito>();

        public Pantalla2()
        {
            InitializeComponent();


            productoCarritoBindingSource.DataSource = carrito;

            productoDataGridViewTextBoxColumn.DataPropertyName = "NombreProducto";

            cantidadDataGridViewTextBoxColumn.DataPropertyName = "Cantidad";

            subtotalDataGridViewTextBoxColumn.DataPropertyName = "Subtotal";



            this.Load += Pantalla2_Load;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        //==========================================================//
        //                    BOTON ATRAS                           //
        //==========================================================//

        private void button1_Click(object sender, EventArgs e)
        {
            Control panelPrincipal = this.Parent;

            if (panelPrincipal != null)
            {
                panelPrincipal.Controls.Clear();

                Pantalla1 Frame_Inicial = new Pantalla1();
                Frame_Inicial.Dock = DockStyle.Fill;

                panelPrincipal.Controls.Add(Frame_Inicial);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        //==========================================================//
        //                    CARGAR PRODUCTOS                      //
        //==========================================================//

        private void CargarProductos()
        {
            try
            {
                ProductoDatos datos = new ProductoDatos();

                List<Producto> productos = datos.ObtenerProductos();

                MostrarProductos(productos);

                ConfigurarBotonesCarrito(productos);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        //==========================================================//
        //                    MOSTRAR PRODUCTOS                     //
        //==========================================================//

        private void MostrarProductos(List<Producto> productos)
        {
            // HOGAR
            AsignarProductosCategoria(
                productos,
                "Hogar",
                new Label[] {
                    nombre_H5, NOMBRE_h2, NOMBRE_H3,
                    nombre_ph4, nombre_ph5, NOMBRE_H6
                },
                new Label[] {
                    precio_h1, precio_h2, precio_h3,
                    precio_h6, precio_h5, label_precio_H6
                }
            );

            // ALIMENTOS
            AsignarProductosCategoria(
                productos,
                "Alimentos",
                new Label[] {
                    nombre_alimentos_p1, nombre_alimentos_p2,
                    nombre_alimentos_p3, nombre_alimentos_p4,
                    nombre_alimentos_p5, nombre_alimentos_p6
                },
                new Label[] {
                    precio_alimeentos_p1, precio_alimeentos_p2,
                    precio_alimeentos_p3, precio_alimeentos_p4,
                    precio_alimeentos_p5, precio_alimeentos_p6
                }
            );

            // ELECTRODOMÉSTICOS
            AsignarProductosCategoria(
                productos,
                "Electrodomésticos",
                new Label[] {
                    nombre_p_elec4, nombre_p_elec2,
                    nombre_p_elec3, label12,
                    nombre_p_elec5, nombre_p_elec6
                },
                new Label[] {
                    precio_p_elec1, precio_p_elec2,
                    precio_p_elec3, precio_p_elec4,
                    precio_p_elec5, precio_p_elec6
                }
            );

            // GENERAL
            AsignarProductosCategoria(
                productos,
                "General",
                new Label[] {
                    nombre_producto_general_4, // Jugo
                    nombre_producto_general_5, // Planta
                    nombre_producto_general_3, // Maggi
                    nombre_producto_general_2, // Estufa
                    nombre_producto_general_1, // Lampara
                    nombre_producto_general_6  // Plato
                },
                new Label[] {
                    precio_producto_general_4,
                    precio_producto_general_5,
                    precio_producto_general_3,
                    precio_producto_general_2,
                    precio_producto_general_1,
                    precio_producto_general_6
                }
            );
        }

        //==========================================================//
        //                  CONFIGURAR BOTONES                      //
        //==========================================================//

        private void ConfigurarBotonesCarrito(List<Producto> productos)
        {
            // HOGAR
            AsignarBotonesCategoria(
                productos,
                "Hogar",
                new Button[] {
                    Boton_carrito_1, button4, button3,
                    button8, button7, button6
                },
                new Label[] {
                    nombre_H5, NOMBRE_h2, NOMBRE_H3,
                    nombre_ph4, nombre_ph5, NOMBRE_H6
                }
            );

            // ALIMENTOS
            AsignarBotonesCategoria(
                productos,
                "Alimentos",
                new Button[] {
                    button16, button15, button14,
                    button19, button18, button17
                },
                new Label[] {
                    nombre_alimentos_p1, nombre_alimentos_p2,
                    nombre_alimentos_p3, nombre_alimentos_p4,
                    nombre_alimentos_p5, nombre_alimentos_p6
                }
            );

            // ELECTRODOMÉSTICOS
            AsignarBotonesCategoria(
                productos,
                "Electrodomésticos",
                new Button[] {
                    button10, button9, button2,
                    button13, button12, button11
                },
                new Label[] {
                    nombre_p_elec4, nombre_p_elec2,
                    nombre_p_elec3, label12,
                    nombre_p_elec5, nombre_p_elec6
                }
            );

            // GENERAL
            AsignarBotonesCategoria(
                productos,
                "General",
                new Button[] {
                    button22, button21, button20,
                    button25, button24, button23
                },
                new Label[] {
                    nombre_producto_general_1,
                    nombre_producto_general_2,
                    nombre_producto_general_3,
                    nombre_producto_general_4,
                    nombre_producto_general_5,
                    nombre_producto_general_6
                }
            );
        }

        //==========================================================//
        //              ASIGNAR PRODUCTOS A BOTONES                 //
        //==========================================================//

        private void AsignarBotonesCategoria(
    List<Producto> productos,
    string categoria,
    Button[] botones,
    Label[] nombres)
        {
            List<Producto> productosCategoria = new List<Producto>();

            // Obtener los productos de la categoría
            foreach (Producto producto in productos)
            {
                if (string.Equals(
                    producto.CategoriaProducto?.Trim(),
                    categoria.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                {
                    productosCategoria.Add(producto);
                }
            }

            // Asignar cada producto a su botón correspondiente
            for (int i = 0; i < botones.Length; i++)
            {
                botones[i].Tag = null;

                if (i < productosCategoria.Count && nombres[i].Text != "")
                {
                    botones[i].Tag = productosCategoria[i];
                }

                botones[i].Click -= Boton_carrito_1_Click;
                botones[i].Click += Boton_carrito_1_Click;
            }
        }

        //==========================================================//
        //          ASIGNAR PRODUCTOS A LABELS Y PRECIOS             //
        //==========================================================//

        private void AsignarProductosCategoria(
            List<Producto> productos,
            string categoria,
            Label[] nombres,
            Label[] precios)
        {
            List<Producto> productosCategoria = new List<Producto>();

            // Buscar los productos de la categoría
            foreach (Producto producto in productos)
            {
                if (string.Equals(
                    producto.CategoriaProducto,
                    categoria,
                    StringComparison.OrdinalIgnoreCase))
                {
                    productosCategoria.Add(producto);
                }
            }

            // Asignar nombre y precio a cada tarjeta
            for (int i = 0; i < nombres.Length; i++)
            {
                if (i < productosCategoria.Count)
                {
                    nombres[i].Text =
                        productosCategoria[i].NombreProducto;

                    precios[i].Text =
                        productosCategoria[i].PrecioProducto.ToString("N2");
                }
                else
                {
                    nombres[i].Text = "";
                    precios[i].Text = "";
                }
            }
        }

        //==========================================================//
        //                    EVENTO LOAD                            //
        //==========================================================//

        private void Pantalla2_Load(object sender, EventArgs e)
        {
            CargarProductos();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click_1(object sender, EventArgs e)
        {

        }

        //==========================================================//
        //                    AGREGAR AL CARRITO                     //
        //==========================================================//

        private void Boton_carrito_1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("EL BOTÓN SÍ ESTÁ EJECUTANDO EL EVENTO");

            Button boton = (Button)sender;

            Producto producto = (Producto)boton.Tag;

            MessageBox.Show(producto.NombreProducto);

            if (producto == null)
            {
                MessageBox.Show(
                    "El botón no tiene un producto asignado en Tag");

                return;
            }

            Producto_Carrito producto_existente = null;

            // Comprobar si el producto ya existe en el carrito
            foreach (Producto_Carrito item in carrito)
            {
                if (item.Producto != null &&
                    item.Producto.IdProducto == producto.IdProducto)
                {
                    producto_existente = item;
                    break;
                }
            }

            // Si existe, aumentar cantidad
            if (producto_existente != null)
            {
                producto_existente.Cantidad++;
            }
            else
            {
                // Si no existe, crear un nuevo registro
                Producto_Carrito nuevoProducto = new Producto_Carrito();

                nuevoProducto.Producto = producto;
                nuevoProducto.Cantidad = 1;

                carrito.Add(nuevoProducto);
            }

            Actualizar_Carrito();
        }

        //==========================================================//
        //                    ACTUALIZAR CARRITO                     //
        //==========================================================//

        private void Actualizar_Carrito()
        {
            productoCarritoBindingSource.ResetBindings(false);
        }
    }
}
