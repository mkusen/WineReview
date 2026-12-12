using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WineReview.Model
{
    internal class EventPlace : Entity
    {
        public string Country { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string PlaceName { get; set; } = string.Empty;
        public string EventName { get; set; } = string.Empty;


        public override string ToString()
        {
            return "Id: " +  Id +  ", Country: " + Country + ", City: " + City + ", PlaceName: " + PlaceName + 
                ", EventName: " + EventName + " ";
        }


    }



}
