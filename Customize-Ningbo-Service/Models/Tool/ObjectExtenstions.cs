using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.Tool
{
    public static class ObjectExtenstions
    {
        public static bool IsNull(this object o) 
        {
            return (o == null);
        }
    }
}
