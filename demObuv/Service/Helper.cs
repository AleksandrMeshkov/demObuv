using demObuv.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Navigation;

namespace demObuv.Service
{
    public class Helper
    {
        private static ObuvEntities context;
        public static ObuvEntities GetContext()
        {
            if(context == null)
            {
                context = new ObuvEntities();
            }
            return context;
        }
        

    }
}
