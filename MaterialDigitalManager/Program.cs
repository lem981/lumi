using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;

namespace MaterialDigitalManager
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        static void Main()
        {
            //DEBUG
            //MaterialDigitalManager service = new MaterialDigitalManager();
            //service.OnDebug();
            ServiceBase[] ServicesToRun;
            ServicesToRun = new ServiceBase[] 
			{ 
				new MaterialDigitalManager() 
			};
            ServiceBase.Run(ServicesToRun);
            
        }
    }
}
