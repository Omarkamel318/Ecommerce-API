using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string entityType , int id):base($"{entityType} with ID {id} is not found")
        {
            
        }
        public NotFoundException(string message) : base(message) 
        {
            
        }
    }
}
