using System;
using System.Collections.Generic;
using System.Text;

namespace MyAPI.Core.Options
{
    public class ConnectionStringOptions
    {
        public const string SectionName = "ConnectionStrings";

        public required string DefaultConnection { get; set; }
    }
}
