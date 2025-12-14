using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Web.DomainLayer.Models
{
    public class BaseEntity<TK>
    {
        public TK Id { get; set; }
         
    }
}
