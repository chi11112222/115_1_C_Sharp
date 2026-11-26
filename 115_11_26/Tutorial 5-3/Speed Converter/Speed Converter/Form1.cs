using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Speed_Converter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void displayButton_Click(object sender, EventArgs e)
        {
            // 設定速度範圍、增加值及英里轉換係數。
            const int START_SPEED = 60;
            const int END_SPEED = 130;
            const int INTERVAL = 10;
            const double CONVERSION_FACTOR = 0.6214;

            int kmh; // 以公里/小時表示的速度。
            double mph; // 以英里/小時表示的速度。
           
            outputListBox.Items.Clear(); // 清除 ListBox 中的任何現有項目。

            for (kmh = START_SPEED ; kmh <= END_SPEED ; kmh += INTERVAL)
            {
                mph = kmh * CONVERSION_FACTOR; // 將公里/小時轉換為英里/小時。
                outputListBox.Items.Add($"{kmh} 公里/小時 = {mph:F2} 英里/小時");
            }


        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單。
            this.Close();
        }
    }
}