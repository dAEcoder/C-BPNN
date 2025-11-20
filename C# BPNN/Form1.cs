using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Backprop;

namespace C__BPNN
{
    public partial class Form1 : Form
    {
        NeuralNet nn; 

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            nn = new NeuralNet(4, 1, 1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (nn == null)
            {
                MessageBox.Show("Please create the network first.");
                return;
            }

            int trainingEpochs = 2500;

            for (int i = 0; i < trainingEpochs; i++)
            {
                nn.setInputs(0, 0.0); nn.setInputs(1, 0.0); nn.setInputs(2, 0.0); nn.setInputs(3, 0.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                nn.setInputs(0, 0.0); nn.setInputs(1, 0.0); nn.setInputs(2, 0.0); nn.setInputs(3, 1.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                nn.setInputs(0, 0.0); nn.setInputs(1, 0.0); nn.setInputs(2, 1.0); nn.setInputs(3, 0.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                nn.setInputs(0, 0.0); nn.setInputs(1, 0.0); nn.setInputs(2, 1.0); nn.setInputs(3, 1.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                nn.setInputs(0, 0.0); nn.setInputs(1, 1.0); nn.setInputs(2, 0.0); nn.setInputs(3, 0.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                nn.setInputs(0, 0.0); nn.setInputs(1, 1.0); nn.setInputs(2, 0.0); nn.setInputs(3, 1.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                nn.setInputs(0, 0.0); nn.setInputs(1, 1.0); nn.setInputs(2, 1.0); nn.setInputs(3, 0.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                nn.setInputs(0, 0.0); nn.setInputs(1, 1.0); nn.setInputs(2, 1.0); nn.setInputs(3, 1.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                nn.setInputs(0, 1.0); nn.setInputs(1, 0.0); nn.setInputs(2, 0.0); nn.setInputs(3, 0.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                nn.setInputs(0, 1.0); nn.setInputs(1, 0.0); nn.setInputs(2, 0.0); nn.setInputs(3, 1.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                nn.setInputs(0, 1.0); nn.setInputs(1, 0.0); nn.setInputs(2, 1.0); nn.setInputs(3, 0.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                nn.setInputs(0, 1.0); nn.setInputs(1, 0.0); nn.setInputs(2, 1.0); nn.setInputs(3, 1.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                nn.setInputs(0, 1.0); nn.setInputs(1, 1.0); nn.setInputs(2, 0.0); nn.setInputs(3, 0.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                nn.setInputs(0, 1.0); nn.setInputs(1, 1.0); nn.setInputs(2, 0.0); nn.setInputs(3, 1.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                nn.setInputs(0, 1.0); nn.setInputs(1, 1.0); nn.setInputs(2, 1.0); nn.setInputs(3, 0.0);
                nn.setDesiredOutput(0, 0.0);
                nn.learn();

                // The single case where the output is 1.0
                nn.setInputs(0, 1.0); nn.setInputs(1, 1.0); nn.setInputs(2, 1.0); nn.setInputs(3, 1.0);
                nn.setDesiredOutput(0, 1.0);
                nn.learn();
            }
            MessageBox.Show("Training Complete!");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (nn == null)
            {
                MessageBox.Show("Please create and train the network first!");
                return;
            }

            nn.setInputs(0, Convert.ToDouble(textBox1.Text));
            nn.setInputs(1, Convert.ToDouble(textBox2.Text));
            nn.setInputs(2, Convert.ToDouble(textBox4.Text)); 
            nn.setInputs(3, Convert.ToDouble(textBox5.Text));

            nn.run();

            textBox3.Text = "" + nn.getOuputData(0);
        }
    }
}