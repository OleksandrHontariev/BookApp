using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceLayer.BookServices
{
    public class DropdownTuple
    {
        public string Value { get; set; } = null!;
        public string Text { get; set; } = null!;

        public override string ToString ()
        {
            return $"{nameof(Value)}: {Value}, {nameof(Text)}: {Text}";
        }
    }
}
