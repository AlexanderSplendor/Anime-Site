using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimeLibrary.Domain.Exceptions
{
    public class AnimeNotFoundException : Exception
    {
        public AnimeNotFoundException(Guid id)
        : base($"The anime with the id = {id} was not found")
        {

        }
    }
}
