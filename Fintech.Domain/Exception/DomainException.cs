using System;
using System.Collections.Generic;
using System.Text;

namespace Fintech.Domain.Exception;

public class DomainException : IOException
{
    public DomainException(string mesasge) : base(mesasge) { }
}
