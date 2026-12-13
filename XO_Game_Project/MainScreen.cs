using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using XO_Game_Project.Properties;

namespace XO_Game_Project
{
    public partial class MainScreen : Form
    {

        public event EventHandler evFieldChanged;

        public MainScreen()
        {
            InitializeComponent();
        }

        enum enTurn { X = 1 , O  = 2 }

        enTurn Turn = enTurn.X;

        bool ChoosingMode = true;

        private void InvokeAllEventOfField(EventHandler Event)
        {
            Button[] buttons = { Field1, Field2, Field3, Field4, Field5, Field6, Field7, Field8, Field9 };
            foreach (Button button in buttons)
            {
                if (button.Enabled)
                {
                    button.Click += Field_Click;
                }
            }
        }

        private void Field_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (Turn == enTurn.X)
            {
                btn.Image = Resources.X;
            }
            //btn.Click += 

        }

        
    }
}
