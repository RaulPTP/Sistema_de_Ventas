namespace Proyecto_de_Ventas
{
    partial class Pantalla1
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            label2 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(158, 37);
            label1.Name = "label1";
            label1.Size = new Size(213, 22);
            label1.TabIndex = 0;
            label1.Text = "SISTEMA DE VENTAS";
            label1.Click += label1_Click;
            // 
            // button1
            // 
            button1.Location = new Point(21, 271);
            button1.Name = "button1";
            button1.Size = new Size(139, 160);
            button1.TabIndex = 1;
            button1.Text = "Nueva Venta";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // button2
            // 
            button2.Location = new Point(189, 271);
            button2.Name = "button2";
            button2.Size = new Size(139, 160);
            button2.TabIndex = 2;
            button2.Text = "Eliminar Producto";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(354, 271);
            button3.Name = "button3";
            button3.Size = new Size(139, 160);
            button3.TabIndex = 3;
            button3.Text = "Finalizar Venta";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(113, 63);
            label2.Name = "label2";
            label2.Size = new Size(291, 15);
            label2.TabIndex = 4;
            label2.Text = "A continuación seleccione la opcion de su preferencia";
            // 
            // Pantalla1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label2);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label1);
            Name = "Pantalla1";
            Size = new Size(516, 444);
            Load += Pantalla1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Label label2;
    }
}
