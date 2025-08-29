using System;
using System.Drawing;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace WinFormsApp_Paint
{
    public partial class Form1 : Form
    {
        Color color = Color.Black;  
        bool isPressed = false;   
        Point prevPoint, currentPoint; 
        Graphics g;                 
        ColorDialog colorDialog = new ColorDialog(); 

        public Form1()
        {
            InitializeComponent();
            g = panel1.CreateGraphics();
            label2.BackColor = Color.Black;
        }

        private void label2_Click(object sender, EventArgs e)
        {
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                color = colorDialog.Color;
                label2.BackColor = color;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            g.Clear(panel1.BackColor);
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            isPressed = true;
            currentPoint = e.Location;
            prevPoint = e.Location;
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isPressed)
            {
                prevPoint = currentPoint;
                currentPoint = e.Location;
                using (Pen pen = new Pen(color, (float)numericUpDown1.Value))
                {
                    g.DrawLine(pen, prevPoint, currentPoint);
                }
            }
        }

        private void panel1_MouseUp(object sender, MouseEventArgs e)
        {
            isPressed = false;
        }
    }
}
