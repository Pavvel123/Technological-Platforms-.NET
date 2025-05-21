using PT.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PT.Models
{
    [Serializable]
    public class HolidayModel : IComparable<HolidayModel>
    {
        public int PrimaryHoliday { get; set; }

		private int _additionalHoliday;
		public int AdditionalHoliday
        {
            get => _additionalHoliday;
            set
            {
                if (value < 1 || value > 10)
                {
                    throw new ArgumentOutOfRangeException(nameof(AdditionalHoliday), "Days of additional holiday must be between 1 and 10.");
                }
                _additionalHoliday = value;
            }
        }

        public Month HolidayMonth { get; set; }

        public HolidayModel(int primaryHoliday, int additionalHoliday, Month holidayMonth)
        {
            PrimaryHoliday = primaryHoliday;
            AdditionalHoliday = additionalHoliday;
            HolidayMonth = holidayMonth;
        }

        public override string ToString()
        {
            return $"Holiday: prim: {PrimaryHoliday}, add: {AdditionalHoliday}, month: {HolidayMonth}";
        }

        public int CompareTo(HolidayModel? other)
        {
            if (other == null)
            {
                return 1;
            }
            else
            {
                return PrimaryHoliday.CompareTo(other.PrimaryHoliday);
            }
        }
	}
}
