using System;
using System.Collections.Generic;
using System.Text;

namespace AutoService.Domain.Common
{
    public class DomainException : Exception
    {
        public DomainException(string message) : base(message) { }
    }
}
