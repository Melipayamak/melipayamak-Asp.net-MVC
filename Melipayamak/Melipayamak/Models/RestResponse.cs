using System;
using System.Collections.Generic;
using System.Text;

namespace Melipayamak
{
    public class RestResponse
    {
        public string Value { get; set; } = string.Empty;
        public int RetStatus { get; set; }
        public string StrRetStatus { get; set; } = string.Empty;
    }
}
