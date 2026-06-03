using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ExcelDataReader;

namespace D_D_characters
{
    internal partial class CharCreation : Form
    {
        List<Character> characters;
        FileStream stream;
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            label10.ForeColor = Color.Black;
            try
            {
                character.Name = textBox1.Text;
            }
            catch (ArgumentOutOfRangeException)
            {
                label10.ForeColor = Color.Red;
            }

        }
        private void CharCreation_Load(object sender, EventArgs e)
        {

            classBox.Items.Add("Бард");
            classBox.Items.Add("Варвар");
            classBox.Items.Add("Воин");
            classBox.Items.Add("Волшебник");
            classBox.Items.Add("Друид");
            classBox.Items.Add("Жрец");
            classBox.Items.Add("Изобретатель");
            classBox.Items.Add("Колдун");
            classBox.Items.Add("Монах");
            classBox.Items.Add("Паладин");
            classBox.Items.Add("Плут");
            classBox.Items.Add("Следопыт");
            classBox.Items.Add("Чародей");

            
            IExcelDataReader reader = ExcelReaderFactory.CreateReader(stream);
            // raceBox.DataSource = reader;
            DataSet db = reader.AsDataSet(new ExcelDataSetConfiguration()
            {
                ConfigureDataTable = (x) => new ExcelDataTableConfiguration()
                {
                    UseHeaderRow = true
                }
            });
            tableCollection = db.Tables;
            for (int i = 0; i < tableCollection.Count; i++) { raceBox.Items.Add(tableCollection[i].ToString()); }
            //raceBox.DataSource = tableCollection.ToString();

            StrAUD.Enabled = false;
            DexAUD.Enabled = false;
            ConAUD.Enabled = false;
            WisAUD.Enabled = false;
            IqAUD.Enabled = false;
            ChaAUD.Enabled = false;

            character = new Character("None");
            //label10.Text = tableCollection["Драконорождённый"].Rows[0][1].BackColor();
        }
       // private string fileName = ;
        private DataTableCollection tableCollection = null;
        private int strvalue = 8, dexvalue = 8, convalue = 8, iqvalue = 8, wisvalue = 8, chavalue = 8;
        private int stradvalue = 0, dexadvalue = 0, conadvalue = 0, iqadvalue = 0, wisadvalue = 0, chaadvalue = 0;
        private bool raceflag = false, raceadflag = false;
        public Character character;
        BindingSource bs;
      //  private float pab;
        int time = 0;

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

        private void createBut_Click(object sender, EventArgs e)
        {
            if (raceadflag && raceflag && PointsUD.Value == 0 && pointsAUD.Value == 0 && classBox.Text!="")
            {
                switch (classBox.Text)
                {
                    case "Бард":
                        try
                        {
                            Bard bard = new Bard(textBox1.Text);
                            bard.Create(textBox1.Text, raceBox.Text+' ' + raceABox.Text, raceDesc.Text, Convert.ToInt32(StrUD.Value + StrAUD.Value), Convert.ToInt32(DexUD.Value + DexAUD.Value), Convert.ToInt32(ConUD.Value + ConAUD.Value),Convert.ToInt32(WisUD.Value + WisAUD.Value),Convert.ToInt32(IqUD.Value + IqAUD.Value),Convert.ToInt32(ChaUD.Value + ChaAUD.Value));
                            characters.Add(bard);
                            bs.ResetBindings(false);
                            Ser.Save(characters,"Characters.json");
                            Close();
                        }
                        catch
                        {
                            timer1.Start();
                            createBut.ForeColor = Color.Red;
                        }
                        break;
                    case "Варвар":
                        try
                        {
                            Barbarian barb = new Barbarian(textBox1.Text);
                            barb.Create(textBox1.Text, raceBox.Text + ' ' + raceABox.Text, raceDesc.Text, Convert.ToInt32(StrUD.Value + StrAUD.Value), Convert.ToInt32(DexUD.Value + DexAUD.Value), Convert.ToInt32(ConUD.Value + ConAUD.Value), Convert.ToInt32(WisUD.Value + WisAUD.Value), Convert.ToInt32(IqUD.Value + IqAUD.Value), Convert.ToInt32(ChaUD.Value + ChaAUD.Value));
                            characters.Add(barb);
                            bs.ResetBindings(false);
                            Ser.Save(characters, "Characters.json");
                            Close();
                        }
                        catch
                        {
                            timer1.Start();
                            createBut.ForeColor = Color.Red;
                        }
                        break;
                    case "Воин":
                        try
                        {
                            Fighter fighter = new Fighter(textBox1.Text);
                            fighter.Create(textBox1.Text, raceBox.Text + ' ' + raceABox.Text, raceDesc.Text, Convert.ToInt32(StrUD.Value + StrAUD.Value), Convert.ToInt32(DexUD.Value + DexAUD.Value), Convert.ToInt32(ConUD.Value + ConAUD.Value), Convert.ToInt32(WisUD.Value + WisAUD.Value), Convert.ToInt32(IqUD.Value + IqAUD.Value), Convert.ToInt32(ChaUD.Value + ChaAUD.Value));
                            characters.Add(fighter);
                            bs.ResetBindings(false);
                            Ser.Save(characters, "Characters.json");
                            Close();
                        }
                        catch
                        {
                            timer1.Start();
                            createBut.ForeColor = Color.Red;
                        }
                        break;
                    case "Волшебник":
                        try
                        {
                            Wizard wizard = new Wizard(textBox1.Text);
                            wizard.Create(textBox1.Text, raceBox.Text + ' ' + raceABox.Text, raceDesc.Text, Convert.ToInt32(StrUD.Value + StrAUD.Value), Convert.ToInt32(DexUD.Value + DexAUD.Value), Convert.ToInt32(ConUD.Value + ConAUD.Value), Convert.ToInt32(WisUD.Value + WisAUD.Value), Convert.ToInt32(IqUD.Value + IqAUD.Value), Convert.ToInt32(ChaUD.Value + ChaAUD.Value));
                            characters.Add(wizard);
                            bs.ResetBindings(false);
                            Ser.Save(characters, "Characters.json");
                            Close();
                        }
                        catch
                        {
                            timer1.Start();
                            createBut.ForeColor = Color.Red;
                        }
                        break;
                    case "Друид":
                        try
                        {
                            Druid druid = new Druid(textBox1.Text);
                            druid.Create(textBox1.Text, raceBox.Text + ' ' + raceABox.Text, raceDesc.Text, Convert.ToInt32(StrUD.Value + StrAUD.Value), Convert.ToInt32(DexUD.Value + DexAUD.Value), Convert.ToInt32(ConUD.Value + ConAUD.Value), Convert.ToInt32(WisUD.Value + WisAUD.Value), Convert.ToInt32(IqUD.Value + IqAUD.Value), Convert.ToInt32(ChaUD.Value + ChaAUD.Value));
                            characters.Add(druid);
                            bs.ResetBindings(false);
                            Ser.Save(characters, "Characters.json");
                            Close();
                        }
                        catch
                        {
                            timer1.Start();
                            createBut.ForeColor = Color.Red;
                        }
                        break;
                    case "Жрец":
                        try
                        {
                            Cleric cleric = new Cleric(textBox1.Text);
                            cleric.Create(textBox1.Text, raceBox.Text + ' ' + raceABox.Text, raceDesc.Text, Convert.ToInt32(StrUD.Value + StrAUD.Value), Convert.ToInt32(DexUD.Value + DexAUD.Value), Convert.ToInt32(ConUD.Value + ConAUD.Value), Convert.ToInt32(WisUD.Value + WisAUD.Value), Convert.ToInt32(IqUD.Value + IqAUD.Value), Convert.ToInt32(ChaUD.Value + ChaAUD.Value));
                            characters.Add(cleric);
                            bs.ResetBindings(false);
                            Ser.Save(characters, "Characters.json");
                            Close();
                        }
                        catch
                        {
                            timer1.Start();
                            createBut.ForeColor = Color.Red;
                        }
                        break;
                    case "Изобретатель":
                        try
                        {
                            Artificer artificer = new Artificer(textBox1.Text);
                            artificer.Create(textBox1.Text, raceBox.Text + ' ' + raceABox.Text, raceDesc.Text, Convert.ToInt32(StrUD.Value + StrAUD.Value), Convert.ToInt32(DexUD.Value + DexAUD.Value), Convert.ToInt32(ConUD.Value + ConAUD.Value), Convert.ToInt32(WisUD.Value + WisAUD.Value), Convert.ToInt32(IqUD.Value + IqAUD.Value), Convert.ToInt32(ChaUD.Value + ChaAUD.Value));
                            characters.Add(artificer);
                            bs.ResetBindings(false);
                            Ser.Save(characters, "Characters.json");
                            Close();
                        }
                        catch
                        {
                            timer1.Start();
                            createBut.ForeColor = Color.Red;
                        }
                        break;
                    case "Колдун":
                        try
                        {
                            Warlock warlock = new Warlock(textBox1.Text);
                            warlock.Create(textBox1.Text, raceBox.Text + ' ' + raceABox.Text, raceDesc.Text, Convert.ToInt32(StrUD.Value + StrAUD.Value), Convert.ToInt32(DexUD.Value + DexAUD.Value), Convert.ToInt32(ConUD.Value + ConAUD.Value), Convert.ToInt32(WisUD.Value + WisAUD.Value), Convert.ToInt32(IqUD.Value + IqAUD.Value), Convert.ToInt32(ChaUD.Value + ChaAUD.Value));
                            characters.Add(warlock);
                            bs.ResetBindings(false);
                            Ser.Save(characters, "Characters.json");
                            Close();
                        }
                        catch
                        {
                            timer1.Start();
                            createBut.ForeColor = Color.Red;
                        }
                        break;
                    case "Монах":
                        try
                        {
                            Monk monk = new Monk(textBox1.Text);
                            monk.Create(textBox1.Text, raceBox.Text + ' ' + raceABox.Text, raceDesc.Text, Convert.ToInt32(StrUD.Value + StrAUD.Value), Convert.ToInt32(DexUD.Value + DexAUD.Value), Convert.ToInt32(ConUD.Value + ConAUD.Value), Convert.ToInt32(WisUD.Value + WisAUD.Value), Convert.ToInt32(IqUD.Value + IqAUD.Value), Convert.ToInt32(ChaUD.Value + ChaAUD.Value));
                            characters.Add(monk);
                            bs.ResetBindings(false);
                            Ser.Save(characters, "Characters.json");
                            Close();
                        }
                        catch
                        {
                            timer1.Start();
                            createBut.ForeColor = Color.Red;
                        }
                        break;
                    case "Паладин":
                        try
                        {
                            Paladin paladin = new Paladin(textBox1.Text);
                            paladin.Create(textBox1.Text, raceBox.Text + ' ' + raceABox.Text, raceDesc.Text, Convert.ToInt32(StrUD.Value + StrAUD.Value), Convert.ToInt32(DexUD.Value + DexAUD.Value), Convert.ToInt32(ConUD.Value + ConAUD.Value), Convert.ToInt32(WisUD.Value + WisAUD.Value), Convert.ToInt32(IqUD.Value + IqAUD.Value), Convert.ToInt32(ChaUD.Value + ChaAUD.Value));
                            characters.Add(paladin);
                            bs.ResetBindings(false);
                            Ser.Save(characters, "Characters.json");
                            Close();
                        }
                        catch
                        {
                            timer1.Start();
                            createBut.ForeColor = Color.Red;
                        }
                        break;
                    case "Плут":
                        try
                        {
                            Rogue rogue = new Rogue(textBox1.Text);
                            rogue.Create(textBox1.Text, raceBox.Text + ' ' + raceABox.Text, raceDesc.Text, Convert.ToInt32(StrUD.Value + StrAUD.Value), Convert.ToInt32(DexUD.Value + DexAUD.Value), Convert.ToInt32(ConUD.Value + ConAUD.Value), Convert.ToInt32(WisUD.Value + WisAUD.Value), Convert.ToInt32(IqUD.Value + IqAUD.Value), Convert.ToInt32(ChaUD.Value + ChaAUD.Value));
                            characters.Add(rogue);
                            bs.ResetBindings(false);
                            Ser.Save(characters, "Characters.json");
                            Close();
                        }
                        catch
                        {
                            timer1.Start();
                            createBut.ForeColor = Color.Red;
                        }
                        break;
                    case "Следопыт":
                        try
                        {
                            Ranger ranger = new Ranger(textBox1.Text);
                            ranger.Create(textBox1.Text, raceBox.Text + ' ' + raceABox.Text, raceDesc.Text, Convert.ToInt32(StrUD.Value + StrAUD.Value), Convert.ToInt32(DexUD.Value + DexAUD.Value), Convert.ToInt32(ConUD.Value + ConAUD.Value), Convert.ToInt32(WisUD.Value + WisAUD.Value), Convert.ToInt32(IqUD.Value + IqAUD.Value), Convert.ToInt32(ChaUD.Value + ChaAUD.Value));
                            characters.Add(ranger);
                            bs.ResetBindings(false);
                            Ser.Save(characters, "Characters.json");
                            Close();
                        }
                        catch
                        {
                            timer1.Start();
                            createBut.ForeColor = Color.Red;
                        }
                        break;
                    case "Чародей":
                        try
                        {
                            Sorcerer sorcerer = new Sorcerer(textBox1.Text);
                            sorcerer.Create(textBox1.Text, raceBox.Text + ' ' + raceABox.Text, raceDesc.Text, Convert.ToInt32(StrUD.Value + StrAUD.Value), Convert.ToInt32(DexUD.Value + DexAUD.Value), Convert.ToInt32(ConUD.Value + ConAUD.Value), Convert.ToInt32(WisUD.Value + WisAUD.Value), Convert.ToInt32(IqUD.Value + IqAUD.Value), Convert.ToInt32(ChaUD.Value + ChaAUD.Value));
                            characters.Add(sorcerer);
                            bs.ResetBindings(false);
                            Ser.Save(characters, "Characters.json");
                            Close();
                        }
                        catch
                        {
                            timer1.Start();
                            createBut.ForeColor = Color.Red;
                        }
                        break;
                }
            }
            else { timer1.Start(); createBut.ForeColor = Color.Red; }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            time++;
            if (time == 4) { timer1.Stop();time = 0;createBut.ForeColor = Color.Black; }
        }

        public CharCreation(List<Character> lis, BindingSource bindingsource, FileStream streaaaam)
        {
            characters = lis;
            bs = bindingsource;
            InitializeComponent();
            stream = streaaaam;
        }

        private void StrUD_ValueChanged_1(object sender, EventArgs e)
        {
            try
            {
                if (StrUD.Value > strvalue) { strvalue = character.increasestat(strvalue, Convert.ToInt32(PointsUD.Value), PointsUD); }
                if (StrUD.Value < strvalue) { strvalue = character.decresestat(strvalue, Convert.ToInt32(PointsUD.Value), PointsUD); }
                StrUD.Value = strvalue;
            }
            catch (ArgumentOutOfRangeException) { }
        }

        private void ConUD_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (ConUD.Value > convalue) { convalue = character.increasestat(convalue, Convert.ToInt32(PointsUD.Value), PointsUD); }
                if (ConUD.Value < convalue) { convalue = character.decresestat(convalue, Convert.ToInt32(PointsUD.Value), PointsUD); }
                ConUD.Value = convalue;
            }
            catch (ArgumentOutOfRangeException) { }
        }

        private void WisUD_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (WisUD.Value > wisvalue) { wisvalue = character.increasestat(wisvalue, Convert.ToInt32(PointsUD.Value), PointsUD); }
                if (WisUD.Value < wisvalue) { wisvalue = character.decresestat(wisvalue, Convert.ToInt32(PointsUD.Value), PointsUD); }
                WisUD.Value = wisvalue;
            }
            catch (ArgumentOutOfRangeException) { }
        }

        private void IqUD_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (IqUD.Value > iqvalue) { iqvalue = character.increasestat(iqvalue, Convert.ToInt32(PointsUD.Value), PointsUD); }
                if (IqUD.Value < iqvalue) { iqvalue = character.decresestat(iqvalue, Convert.ToInt32(PointsUD.Value), PointsUD); }
                IqUD.Value = iqvalue;
            }
            catch (ArgumentOutOfRangeException) { }
        }



        private void ChaUD_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (ChaUD.Value > chavalue) { chavalue = character.increasestat(chavalue, Convert.ToInt32(PointsUD.Value), PointsUD); }
                if (ChaUD.Value < chavalue) { chavalue = character.decresestat(chavalue, Convert.ToInt32(PointsUD.Value), PointsUD); }
                ChaUD.Value = chavalue;
            }
            catch (ArgumentOutOfRangeException) { }
        }

        private void DexUD_ValueChanged_1(object sender, EventArgs e)
        {
            try
            {
                if (DexUD.Value > dexvalue) { dexvalue = character.increasestat(dexvalue, Convert.ToInt32(PointsUD.Value), PointsUD); }
                if (DexUD.Value < dexvalue) { dexvalue = character.decresestat(dexvalue, Convert.ToInt32(PointsUD.Value), PointsUD); }
                DexUD.Value = dexvalue;
            }
            catch (ArgumentOutOfRangeException) { }
        }
        private void raceABox_SelectedIndexChanged(object sender, EventArgs e)
        {
            raceadflag = true;
            stradvalue = 0;
            StrAUD.Value = stradvalue;
            dexadvalue = 0;
            DexAUD.Value = dexadvalue;
            conadvalue = 0;
            ConAUD.Value = conadvalue;
            wisadvalue = 0;
            WisAUD.Value = wisadvalue;
            iqadvalue = 0;
            IqAUD.Value = iqadvalue;
            chaadvalue = 0;
            ChaAUD.Value = chaadvalue;
            if (raceBox.Text == "Драконорождённый")
            {
                StrAUD.Enabled = true;
                DexAUD.Enabled = true;
                ConAUD.Enabled = true;
                WisAUD.Enabled = true;
                IqAUD.Enabled = true;
                ChaAUD.Enabled = true;
                StrAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[1][1]);
                DexAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[1][2]);
                ConAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[1][3]);
                WisAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[1][4]);
                IqAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[1][5]);
                ChaAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[1][6]);
                stradvalue = 0;
                StrAUD.Value = stradvalue;
                dexadvalue = 0;
                DexAUD.Value = dexadvalue;
                conadvalue = 0;
                ConAUD.Value = conadvalue;
                wisadvalue = 0;
                WisAUD.Value = wisadvalue;
                iqadvalue = 0;
                IqAUD.Value = iqadvalue;
                chaadvalue = 0;
                ChaAUD.Value = chaadvalue;
                pointsAUD.Value = 3 - (StrAUD.Value + DexAUD.Value + ConAUD.Value + WisAUD.Value + IqAUD.Value + ChaAUD.Value);
            }
            else
            {
                if (raceABox.Text == "Полуэльф Фаэруна")
                {
                    StrAUD.Enabled = true;
                    DexAUD.Enabled = true;
                    ConAUD.Enabled = true;
                    WisAUD.Enabled = true;
                    IqAUD.Enabled = true;
                    StrAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex+1][1]);
                    DexAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex+1][2]);
                    ConAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][3]);
                    WisAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][4]);
                    IqAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][5]);
                    ChaAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][6]);
                    stradvalue = 0;
                    StrAUD.Value = stradvalue;
                    dexadvalue = 0;
                    DexAUD.Value = dexadvalue;
                    conadvalue = 0;
                    ConAUD.Value = conadvalue;
                    wisadvalue = 0;
                    WisAUD.Value = wisadvalue;
                    iqadvalue = 0;
                    IqAUD.Value = iqadvalue;
                    chaadvalue = 2;
                    ChaAUD.Value = chaadvalue;
                    pointsAUD.Value = 4 - (StrAUD.Value + DexAUD.Value + ConAUD.Value + WisAUD.Value + IqAUD.Value + ChaAUD.Value);
                }
                else
                {
                    if (raceABox.Text == "Метка Обнаружения" || raceABox.Text == "Метка ухода")
                    {
                        StrAUD.Enabled = true;
                        DexAUD.Enabled = true;
                        ConAUD.Enabled = true;
                        IqAUD.Enabled = true;
                        ChaAUD.Enabled = true;
                        StrAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][1]);
                        DexAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][2]);
                        ConAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][3]);
                        WisAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][4]);
                        IqAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][5]);
                        ChaAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][6]);
                        stradvalue = 0;
                        StrAUD.Value = stradvalue;
                        dexadvalue = 0;
                        DexAUD.Value = dexadvalue;
                        conadvalue = 0;
                        ConAUD.Value = conadvalue;
                        wisadvalue = 2;
                        WisAUD.Value = wisadvalue;
                        iqadvalue = 0;
                        IqAUD.Value = iqadvalue;
                        chaadvalue = 0;
                        ChaAUD.Value = chaadvalue;
                        pointsAUD.Value = 3 - (StrAUD.Value + DexAUD.Value + ConAUD.Value + WisAUD.Value + IqAUD.Value + ChaAUD.Value);
                    }
                    else
                    {
                        if (raceABox.Text == "Метка создания")
                        {
                            StrAUD.Enabled = true;
                            DexAUD.Enabled = true;
                            ConAUD.Enabled = true;
                            WisAUD.Enabled = true;
                            ChaAUD.Enabled = true;
                            StrAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][1]);
                            DexAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][2]);
                            ConAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][3]);
                            WisAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][4]);
                            IqAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][5]);
                            ChaAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][6]);
                            stradvalue = 0;
                            StrAUD.Value = stradvalue;
                            dexadvalue = 0;
                            DexAUD.Value = dexadvalue;
                            conadvalue = 0;
                            ConAUD.Value = conadvalue;
                            wisadvalue = 0;
                            WisAUD.Value = wisadvalue;
                            iqadvalue = 2;
                            IqAUD.Value = iqadvalue;
                            chaadvalue = 0;
                            ChaAUD.Value = chaadvalue;
                            pointsAUD.Value = 3 - (StrAUD.Value + DexAUD.Value + ConAUD.Value + WisAUD.Value + IqAUD.Value + ChaAUD.Value);
                        }
                        else {
                            if (raceABox.Text == "Метка прохода")
                            {
                                StrAUD.Enabled = true;
                                ConAUD.Enabled = true;
                                WisAUD.Enabled = true;
                                IqAUD.Enabled = true;
                                ChaAUD.Enabled = true;
                                StrAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][1]);
                                DexAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][2]);
                                ConAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][3]);
                                WisAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][4]);
                                IqAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][5]);
                                ChaAUD.Maximum = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][6]);
                                stradvalue = 0;
                                StrAUD.Value = stradvalue;
                                dexadvalue = 2;
                                DexAUD.Value = dexadvalue;
                                conadvalue = 0;
                                ConAUD.Value = conadvalue;
                                wisadvalue = 0;
                                WisAUD.Value = wisadvalue;
                                iqadvalue = 0;
                                IqAUD.Value = iqadvalue;
                                chaadvalue = 0;
                                ChaAUD.Value = chaadvalue;
                                pointsAUD.Value = 3 - (StrAUD.Value + DexAUD.Value + ConAUD.Value + WisAUD.Value + IqAUD.Value + ChaAUD.Value);
                            }
                            else {
                                StrAUD.Enabled = false;
                                DexAUD.Enabled = false;
                                ConAUD.Enabled = false;
                                WisAUD.Enabled = false;
                                IqAUD.Enabled = false;
                                ChaAUD.Enabled = false;
                                StrAUD.Maximum = 2;
                                DexAUD.Maximum = 2;
                                ConAUD.Maximum = 2;
                                WisAUD.Maximum = 2;
                                IqAUD.Maximum = 2;
                                ChaAUD.Maximum = 2;
                                stradvalue = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][1]);
                                StrAUD.Value = stradvalue;
                                dexadvalue = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][2]);
                                DexAUD.Value = dexadvalue;
                                conadvalue = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][3]);
                                ConAUD.Value = conadvalue;
                                wisadvalue = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][4]);
                                WisAUD.Value = wisadvalue;
                                iqadvalue = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][5]);
                                IqAUD.Value = iqadvalue;
                                chaadvalue = Convert.ToInt32(tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex + 1][6]);
                                ChaAUD.Value = chaadvalue;
                                pointsAUD.Value =  0;
                            } 
                        }
                    }
                }
            }
            raceDesc.Text = "";
            raceDesc.Text += tableCollection[raceBox.Text].Rows[0][7] + "\n";
            raceDesc.Text += tableCollection[raceBox.Text].Rows[raceABox.SelectedIndex+1][7];
          //  foreach (DataColumn column in tableCollection[raceBox.Text].Columns) { }
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void raceBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            raceflag = true;
            raceABox.Text = "";
            raceABox.Items.Clear();
            stradvalue = 0;
            StrAUD.Value = stradvalue;
            dexadvalue = 0;
            DexAUD.Value = dexadvalue;
            conadvalue = 0;
            ConAUD.Value = conadvalue;
            wisadvalue = 0;
            WisAUD.Value = wisadvalue;
            iqadvalue = 0;
            IqAUD.Value = iqadvalue;
            chaadvalue = 0;
            ChaAUD.Value = chaadvalue;
            raceDesc.Text = "";
            raceDesc.Text+= tableCollection[raceBox.Text].Rows[0][7] + "\n";
            for(int i = 1;i< tableCollection[raceBox.Text].Rows.Count; i++) { raceABox.Items.Add(tableCollection[raceBox.Text].Rows[i][0]); }
            if (raceBox.Text == "Полуорк")
            {
                raceadflag = true;
                StrAUD.Enabled = false;
                DexAUD.Enabled = false;
                ConAUD.Enabled = false;
                WisAUD.Enabled = false;
                IqAUD.Enabled = false;
                ChaAUD.Enabled = false;
                StrAUD.Maximum = 2;
                DexAUD.Maximum = 2;
                ConAUD.Maximum = 2;
                WisAUD.Maximum = 2;
                IqAUD.Maximum = 2;
                ChaAUD.Maximum = 2;
                stradvalue = Convert.ToInt32(tableCollection[raceBox.Text].Rows[0][1]);
                StrAUD.Value = stradvalue;
                dexadvalue = Convert.ToInt32(tableCollection[raceBox.Text].Rows[0][2]);
                DexAUD.Value = dexadvalue;
                conadvalue = Convert.ToInt32(tableCollection[raceBox.Text].Rows[0][3]);
                ConAUD.Value = conadvalue;
                wisadvalue = Convert.ToInt32(tableCollection[raceBox.Text].Rows[0][4]);
                WisAUD.Value = wisadvalue;
                iqadvalue = Convert.ToInt32(tableCollection[raceBox.Text].Rows[0][5]);
                IqAUD.Value = iqadvalue;
                chaadvalue = Convert.ToInt32(tableCollection[raceBox.Text].Rows[0][6]);
                ChaAUD.Value = chaadvalue;
                pointsAUD.Value = 0;
            }
            else { raceadflag = false; }
            //foreach (DataRow row in tableCollection[raceBox.Text].Rows) { raceABox.Items.Add(row[0]); }
        }

    }
}
