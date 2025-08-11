using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.Interop.Exceptions
{
    public class TemplateException : Exception
    {
        public TemplateException()
        {
        }

        public TemplateException(string message)
            : base(message)
        {
        }

        public TemplateException(string message, Exception inner)
            : base(message, inner)
        {
        }
    }
}
