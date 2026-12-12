using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WineReview.Model
{
    internal class Wine : Entity
    {
        public string Maker { get; set; } = string.Empty;
        public string WineName { get; set; } = string.Empty;
        public string YearOfHarvest { get; set; } = string.Empty;
        public float Price { get; set; }
    }
}
