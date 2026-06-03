using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace D_D_characters
{
    internal partial class SelectedCharacter : Form
    {
        private int stradvalue = 0, dexadvalue = 0, conadvalue = 0, iqadvalue = 0, wisadvalue = 0, chaadvalue = 0;
        Character character;
        public SelectedCharacter(Character charac)
        {
            InitializeComponent();
            character = charac;
        }

        private void SelectedCharacter_Load(object sender, EventArgs e)
        {
            StrUD.Value = character.Str;
            DexUD.Value = character.Dex;
            ConUD.Value = character.Con;
            WisUD.Value = character.Wis;
            IqUD.Value = character.Iq;
            ChaUD.Value = character.Cha;
            textBox1.Text = character.Name;
            raceTB.Text = character.Race;
            raceDesc.Text = character.Racedesc;
            hpBox.Text = Convert.ToString(character.Hp);
            lvlBox.Text = Convert.ToString(character.Lvl);
            classTB.Text = character.Cl;
        }

        private void backBut_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void lvlBut_Click(object sender, EventArgs e)
        {
            
            if ((character.Lvl+1) % 4 == 0)
            {
                StrAUD.Visible = true;
                StrAUD.Maximum = 20 - character.Str;
                DexAUD.Visible = true;
                DexAUD.Maximum = 20 - character.Dex;
                ConAUD.Visible = true;
                ConAUD.Maximum = 20 - character.Con;
                WisAUD.Visible = true;
                WisAUD.Maximum = 20 - character.Wis;
                IqAUD.Visible = true;
                IqAUD.Maximum = 20 - character.Iq;
                ChaAUD.Visible = true;
                ChaAUD.Maximum = 20 - character.Cha;
                pointsAUD.Visible = true;
                pointsAUD.Value = 2;
                lvlBut.Text = "Принять";
            }
            if (lvlBut.Text == "Принять") { if (pointsAUD.Value == 0) 
                {
                    StrAUD.Visible = false;
                    DexAUD.Visible = false;
                    ConAUD.Visible = false;
                    WisAUD.Visible = false;
                    IqAUD.Visible = false;
                    ChaAUD.Visible = false;
                    pointsAUD.Visible = false;
                    character.SetStats(Convert.ToInt32(StrUD.Value + StrAUD.Value), Convert.ToInt32(DexUD.Value + DexAUD.Value), Convert.ToInt32(ConUD.Value + ConAUD.Value), Convert.ToInt32(WisUD.Value + WisAUD.Value), Convert.ToInt32(IqUD.Value + IqAUD.Value), Convert.ToInt32(ChaUD.Value + ChaAUD.Value));
                    stradvalue = 0; dexadvalue = 0; conadvalue = 0; iqadvalue = 0; wisadvalue = 0; chaadvalue = 0;
                    StrAUD.Value = 0;DexAUD.Value = 0;ConAUD.Value=0;WisAUD.Value=0;IqAUD.Value=0;ChaUD.Value=0;
                    lvlBut.Text = "Новый уровень";
                } }
            else { character.lvlup(hpBox,lvlBox); }
        }
        private void StrAUD_ValueChanged(object sender, EventArgs e)
        {
            if (StrAUD.Value > stradvalue) { stradvalue = character.increaseadstat(stradvalue, Convert.ToInt32(pointsAUD.Value), pointsAUD); }
            if (StrAUD.Value < stradvalue) { stradvalue = character.decreseadstat(stradvalue, Convert.ToInt32(pointsAUD.Value), pointsAUD); }
            StrAUD.Value = stradvalue;
        }

        private void DexAUD_ValueChanged(object sender, EventArgs e)
        {
            if (DexAUD.Value > dexadvalue) { dexadvalue = character.increaseadstat(dexadvalue, Convert.ToInt32(pointsAUD.Value), pointsAUD); }
            if (DexAUD.Value < dexadvalue) { dexadvalue = character.decreseadstat(dexadvalue, Convert.ToInt32(pointsAUD.Value), pointsAUD); }
            DexAUD.Value = dexadvalue;
        }

        private void ConAUD_ValueChanged(object sender, EventArgs e)
        {
            if (ConAUD.Value > conadvalue) { conadvalue = character.increaseadstat(conadvalue, Convert.ToInt32(pointsAUD.Value), pointsAUD); }
            if (ConAUD.Value < conadvalue) { conadvalue = character.decreseadstat(conadvalue, Convert.ToInt32(pointsAUD.Value), pointsAUD); }
            ConAUD.Value = conadvalue;
        }

        private void WisAUD_ValueChanged(object sender, EventArgs e)
        {
            if (WisAUD.Value > wisadvalue) { wisadvalue = character.increaseadstat(wisadvalue, Convert.ToInt32(pointsAUD.Value), pointsAUD); }
            if (WisAUD.Value < wisadvalue) { wisadvalue = character.decreseadstat(wisadvalue, Convert.ToInt32(pointsAUD.Value), pointsAUD); }
            WisAUD.Value = wisadvalue;
        }

        private void IqAUD_ValueChanged(object sender, EventArgs e)
        {
            if (IqAUD.Value > iqadvalue) { iqadvalue = character.increaseadstat(iqadvalue, Convert.ToInt32(pointsAUD.Value), pointsAUD); }
            if (IqAUD.Value < iqadvalue) { iqadvalue = character.decreseadstat(iqadvalue, Convert.ToInt32(pointsAUD.Value), pointsAUD); }
            IqAUD.Value = iqadvalue;
        }

        private void ChaAUD_ValueChanged(object sender, EventArgs e)
        {
            if (ChaAUD.Value > chaadvalue) { chaadvalue = character.increaseadstat(chaadvalue, Convert.ToInt32(pointsAUD.Value), pointsAUD); }
            if (ChaAUD.Value < chaadvalue) { chaadvalue = character.decreseadstat(chaadvalue, Convert.ToInt32(pointsAUD.Value), pointsAUD); }
            ChaAUD.Value = chaadvalue;
        }
    }
}
