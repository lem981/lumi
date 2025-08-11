namespace MaterialDigital.Eliminador
{
    partial class Eliminador
    {
        /// <summary> 
        /// Variable del diseñador requerida.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén utilizando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben eliminar; false en caso contrario, false.</param>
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
        /// el contenido del método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.tm_spleep = new System.Timers.Timer();
            ((System.ComponentModel.ISupportInitialize)(this.tm_spleep)).BeginInit();
            // 
            // tm_spleep
            // 
            this.tm_spleep.Enabled = true;
            this.tm_spleep.Elapsed += new System.Timers.ElapsedEventHandler(this.tm_spleep_Elapsed);
            // 
            // Eliminador
            // 
            this.ServiceName = "Eliminador";
            ((System.ComponentModel.ISupportInitialize)(this.tm_spleep)).EndInit();

        }

        #endregion

        private System.Timers.Timer tm_spleep;
    }
}
