using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.Interop.Exceptions
{
    public class BusinessesExcepction : Exception
    {
        public BusinessesExcepction()
        {
        }

        public BusinessesExcepction(string message)
            : base(message)
        {
        }

        public BusinessesExcepction(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
