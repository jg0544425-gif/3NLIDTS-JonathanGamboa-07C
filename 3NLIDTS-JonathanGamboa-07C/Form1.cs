using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports;

namespace _3NLIDTS_JonathanGamboa_07C
{
    public partial class Form1 : Form
    {
        public SerialPort ArduinoPort { get; } 
        public Form1()
        {
            InitializeComponent();
            //configuracion inicial serialPort

            ArduinoPort = new System.IO.Ports.SerialPort();
            ArduinoPort.PortName = "COM8"; //checar el puerto configurado del arduino
            ArduinoPort.BaudRate = 9600;
            ArduinoPort.Open();
            //manejadores de eventos
            this.FormClosing += CerrandoForm1;
            this.btnApagar.Click += btnApagar_Click;
            this.btnPrender.Click += btnPrender_Click;


        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnPrender_Click(object sender, EventArgs e)
        {
            ArduinoPort.Write("b");
        }

        private void btnApagar_Click(object sender, EventArgs e)
        {
            ArduinoPort.Write("a");
        }
        private void CerrandoForm1(object sender, EventArgs e)
        {
            if (ArduinoPort.IsOpen)
                ArduinoPort.Close();
        }
    }
}