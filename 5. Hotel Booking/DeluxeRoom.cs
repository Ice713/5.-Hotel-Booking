using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5.Hotel_Booking
{
    internal class DeluxeRoom : Room
    {
        public string Amenities { get; set; }

        public DeluxeRoom(string room, decimal price, string amenities) : base(room, price)
        { 
            Amenities = amenities;
        }

        public override string ShowDetails()
        {
            return base.ShowDetails() + $"\nAmenities: {Amenities}";
        }


    }
}
