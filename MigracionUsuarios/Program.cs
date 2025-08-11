namespace MigracionUsuarios
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        static void Main()
        {
            MigracionUsuarios service = new MigracionUsuarios();
            service.Procesar();
        }
    }
}
