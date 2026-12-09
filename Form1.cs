namespace Proyecto_de_Ventas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            

            // Al iniciar el programa mostramos Pantalla1
            MostrarPantalla(new Pantalla1());

        }  

              //============================================================//
             //                I M P O R T A N T I S I M O  ! ! !          //    
            //                                                            //
           //    RECORDAR QUE FORM 1 PRINCIPALMENTE SE ENCARGA           //
          //     DE LO QUE ES MOSTRAR LAS PANTALLAS A TRAVES DEL PANEL   //
         //                                                            //
        //============================================================//


        // Este método se encarga de mostrar la pantalla

        // COMO VEMOS AQUI ES UN METODO PRIVADO CON LOS PARAMETROS DE UN USER CONTROL

        private void MostrarPantalla(UserControl pantalla)   
        {
            panelContenido.Controls.Clear();           // ESTO LIMPIA EL PANEL 

            pantalla.Dock = DockStyle.Fill;           // AL PONERLO EN FILL HACE QUE OCUPE TODA LA PANTALLA

            panelContenido.Controls.Add(pantalla);  // AGREGAMOS "PANTALLA" AL PANEL
        }

        // Este método será llamado desde Pantalla1
        public void IrAPantalla2()
        {
            MostrarPantalla(new Pantalla2());
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


    }
}
 



