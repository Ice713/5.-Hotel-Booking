using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _5.Hotel_Booking
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonShowDetails_Click(object sender, EventArgs e)
        {
            try
            {
                Room room;
                if (checkBoxDeluxe.Checked)
                {
                    room = new DeluxeRoom(textBoxRoom.Text, Convert.ToDecimal(numericUpDownPrice.Text), "Free breakfast");
                }
                else
                {
                    room = new Room(textBoxRoom.Text, Convert.ToDecimal(numericUpDownPrice.Text));
                }

                    MessageBox.Show(room.ShowDetails(), "Booking Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) 
            {
                    MessageBox.Show(ex.Message);
            }
        }
    }
}
