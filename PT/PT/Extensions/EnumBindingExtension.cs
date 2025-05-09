using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace PT.Extensions
{
    public class EnumBindingExtension : MarkupExtension
    {
        public Type EnumType { get; }

        public EnumBindingExtension(Type enumType)
        {
            if (!enumType.IsEnum || enumType is null)
            {
                throw new ArgumentException("Type must be an enum.");
            }
            EnumType = enumType;
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return Enum.GetValues(EnumType);
        }
    }
}
