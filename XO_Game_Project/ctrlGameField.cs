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
    public partial class ctrlGameField : UserControl
    {
        public ctrlGameField()
        {
            InitializeComponent();
        }
   
        bool X_Turn = true;

        class clsField
        {
            public Button FieldButton;
            public int FieldNumber;

        }

        clsField CurrentField = new clsField();
        clsField LastField = new clsField();

        public int _TotalRounds { get; set; } = 5;
        public int _RoundsPlayed = 0;
        
        int _PlayedTimes = 0;

        int[] Fields = new int[10];

        public event Action onGameFinshed;

        public event Action<char> onRoundFinshed;// X, O, N (No one).
        public event Action onGameReset;

        private void Field_Click(object sender, EventArgs e)
        {
            
            Button btn = (Button)sender;

            if (int.TryParse(btn.Tag.ToString(), out int FieldNumber))
            {
                Fields[FieldNumber] = X_Turn ? 1 : 0;
            }
            

            if (btn.Image != null)
            {
                btn.Image = null;
            }

            else
            {
                if (X_Turn)
                {
                    btn.Image = Resources.X;
                }
                else
                {
                    btn.Image = Resources.o;
                }
            }


            if (CurrentField.FieldButton != null)
            {
                LastField.FieldButton = CurrentField.FieldButton;
                LastField.FieldNumber = CurrentField.FieldNumber;
            }

            CurrentField.FieldButton = btn;
            CurrentField.FieldNumber = FieldNumber;

            if (LastField.FieldButton != null)
            {
                Fields[LastField.FieldNumber] = -1;
                LastField.FieldButton.Image = null;
                LastField.FieldNumber = -1;
            }

        }


        private bool _CheckWinner()
        {
            // الصفوف (1-2-3 ، 4-5-6 ، 7-8-9)
            if (Fields[1] != -1 && Fields[1] == Fields[2] && Fields[2] == Fields[3])
            {
                HighlightWin(Field1, Field2, Field3);
                return true;
            }
            if (Fields[4] != -1 && Fields[4] == Fields[5] && Fields[5] == Fields[6])
            {
                HighlightWin(Field4, Field5, Field6);
                return true;
            }
            if (Fields[7] != -1 && Fields[7] == Fields[8] && Fields[8] == Fields[9])
            {
                HighlightWin(Field7, Field8, Field9);
                return true;
            }

            // الأعمدة (1-4-7 ، 2-5-8 ، 3-6-9)
            if (Fields[1] != -1 && Fields[1] == Fields[4] && Fields[4] == Fields[7])
            {
                HighlightWin(Field1, Field4, Field7);
                return true;
            }
            if (Fields[2] != -1 && Fields[2] == Fields[5] && Fields[5] == Fields[8])
            {
                HighlightWin(Field2, Field5, Field8);
                return true;
            }
            if (Fields[3] != -1 && Fields[3] == Fields[6] && Fields[6] == Fields[9])
            {
                HighlightWin(Field3, Field6, Field9);
                return true;
            }

            // الأقطار (1-5-9 ، 3-5-7)
            if (Fields[1] != -1 && Fields[1] == Fields[5] && Fields[5] == Fields[9])
            {
                HighlightWin(Field1, Field5, Field9);
                return true;
            }
            if (Fields[3] != -1 && Fields[3] == Fields[5] && Fields[5] == Fields[7])
            {
                HighlightWin(Field3, Field5, Field7);
                return true;
            }

            return false;
        }
        private void HighlightWin(Button b1, Button b2, Button b3)
        {
            b1.Enabled = true;
            b2.Enabled = true;
            b3.Enabled = true;
            if (X_Turn)
            {
                b1.Image = Resources.X_512_Pink;
                b2.Image = Resources.X_512_Pink;
                b3.Image = Resources.X_512_Pink;
            }
            else
            {
                b1.Image = Resources.O_256_Pink;
                b2.Image = Resources.O_256_Pink;
                b3.Image = Resources.O_256_Pink;
            }
            
        }

        private void btnPlay_Click(object sender, EventArgs e) //Play the Round
        {
            CurrentField.FieldButton.Enabled = false;
            LastField.FieldButton = null;
            CurrentField.FieldButton = null;
            
            _PlayedTimes++;

            if (_PlayedTimes == 9 )
            {
                onRoundFinshed?.Invoke('N');
                btnReset.Visible = true;
            }
            else if (_CheckWinner())
            {
                onRoundFinshed?.Invoke(X_Turn ? 'X' : 'O');
                btnReset.Visible = true;
            }
            else
            {
                boxX_Turn.Visible = X_Turn;
                boxO_Turn.Visible = !X_Turn;
            }

            X_Turn = !X_Turn;
            _RoundsPlayed++;

            if (_RoundsPlayed == _TotalRounds)
            {
                onGameFinshed?.Invoke();
            }




        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            
            Button[] buttons = { Field1, Field2, Field3, Field4, Field5, Field6, Field7, Field8, Field9 };
            _PlayedTimes = 0;

            foreach (Button button in buttons)
            {
                button.Enabled = true;
                button.Image = null;

            }
            btnReset.Visible = false;
            ctrlGameField_Load(null, null);
            onGameReset?.Invoke();
        }

        private void Field_KeyDown(object sender, KeyEventArgs e)
        {
            btnPlay_Click(null, null);
        }

        private void ctrlGameField_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < Fields.Length; i++)
            {
                Fields[i] = -1;
            }



        }








    }//Class End 
}
