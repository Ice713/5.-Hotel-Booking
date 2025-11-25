using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _5.Hotel_Booking
{
    internal class Room
    {
        public string RoomNumber { get; set; }
        public decimal Price { get; set; }

        public Room(string roomNumber, decimal price)
        {
            RoomNumber = roomNumber;
            Price = price;
        }

        public virtual string ShowDetails()
        {
            return $"Room: {RoomNumber}\nPrice: {Price}";
        }
    }
}
