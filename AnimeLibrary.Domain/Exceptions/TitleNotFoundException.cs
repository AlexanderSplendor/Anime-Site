using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimeLibrary.Domain.Exceptions
{
    public class TitleNotFoundException : Exception
    {
        public TitleNotFoundException(string title)
        : base($"No anime found with title '{title}'")
        {
        }
    }
}