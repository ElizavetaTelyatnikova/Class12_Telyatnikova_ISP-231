using System;
using System.Drawing;
using System.Reflection;
using System.Security.Cryptography;
using System.Windows.Forms;
namespace traffic
{
    public partial class Form1: Form
    {
        //private int step = 0;
        private enum LightState { Red, Yellow, Green }
        private LightState currentState = LightState.Green;
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            timer1.Interval = 1000;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            SwitchToNextState();
            ShowLight();
            //step++;
            //if (step == 1)
            //{
            //    panelRed.BackColor=Color.Red;
            //    panelGreen.BackColor=Color.Gray;
            //    panelYellow.BackColor=Color.Gray;
            //}
            //else if (step == 2)
            //{
            //    panelRed.BackColor = Color.Gray;
            //    panelGreen.BackColor = Color.Gray;
            //    panelYellow.BackColor = Color.Yellow;
            //}
            //else if(step == 3) 
            //{
            //    panelRed.BackColor = Color.Gray;
            //    panelGreen.BackColor = Color.Green;
            //    panelYellow.BackColor = Color.Gray;
            //}
            //else
            //{
            //    step = 0;
            //}
        }

        private void SwitchToNextState()
        {
            switch(currentState)
            {
                case LightState.Red:
                    currentState = LightState.Yellow;
                    break;
                case LightState.Green:
                    currentState = LightState.Red;
                    break;
                case LightState.Yellow:
                    currentState = LightState.Green;
                    break;
            }
        }

        private void ShowLight()
        {
            panelRed.BackColor = Color.Gray;
            panelGreen.BackColor = Color.Gray;
            panelYellow.BackColor = Color.Gray;
            switch(currentState)
            {
                case LightState.Red:
                    panelRed.BackColor = Color.Red;
                    break;
                case LightState.Yellow:
                    panelYellow.BackColor = Color.Yellow;
                    break;
                case LightState.Green:
                    panelGreen.BackColor = Color.Green;
                    break;
            }
        }
    }
}
