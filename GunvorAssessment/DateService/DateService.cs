using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GunvorAssessment.DateService
{
    public class DateService : IDateService
    {
        public DateTimeOffset GetCurrentDateTime()
        {
            return DateTimeOffset.Now;
        }
    }
}
