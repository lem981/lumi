using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace FrontEndDRM.Entities
{
    [Serializable()]
    public class EnvioEntityDRMFrontEnd
    {
        public bool Modified {get; protected set;}
        protected void SetModified()
        {
            this.Modified = true;
        }

        public void SetUnModified()
        {
            this.Modified = false;
        }
    }
}
