using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AspNetMvcCore.Models
{
    public class VmBookMonth
    {
        public int RoomNum { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public DateTime BookDate { get; set; }
        public string BookStatus { get; set; }
        public string WeekDay { get; set; }
    }
}
