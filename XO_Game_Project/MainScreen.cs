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
        byte _X_Points = 0;
        byte _O_Points = 0;
        byte TotalRounds = 5;
        byte NumberOfPlayedRounds = 0;

        public MainScreen()
        {
            InitializeComponent();
        }

        private void MainScreen_Load(object sender, EventArgs e)
        {
            _UpdateResult();
        }

        private void _UpdateResult()
        {
            lblNumberOfRounds.Text = $"Round {NumberOfPlayedRounds} / {TotalRounds}";
            lblResult.Text = $"{_X_Points} / {_O_Points}";
        }

        private void ctrlGameField1_onRoundFinshed(char obj)
        {
            NumberOfPlayedRounds++;

            if (obj == 'X')
            {
                _X_Points++;
            }
            else if (obj == 'O')
            {
                _O_Points++;
            }

            if (NumberOfPlayedRounds == TotalRounds)
            {
                if (obj == 'X')
                {
                    boxX_RoundWinner.Visible = true;

                }
                else if (obj == 'O')
                {
                    boxO_RoundWinner.Visible = true;
                }
            }

            
        }

        private void ctrlGameField1_onGameFinshed()
        {
            if (_X_Points > _O_Points)
            {
                boxX_Winner.Visible = true;
            }
            else if (_O_Points > _X_Points)
            {
                boxO_Winner.Visible = true;
            }
            
        }

        private void ctrlGameField1_onGameReset()
        {
            boxO_RoundWinner.Visible = false;
            boxX_RoundWinner.Visible = false;
            boxO_Winner.Visible = false;
            boxX_Winner.Visible = false;

            _UpdateResult();
        }
    }//Class End
}
