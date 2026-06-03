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


namespace D_D_characters
{
    
    public partial class Main : Form
    {
        BindingSource bs = new BindingSource();

        List<Character> characters;
        FileStream stream = File.Open("Races.xlsx", FileMode.Open, FileAccess.Read);


        public Main()
        {
            InitializeComponent();
            
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            characters = Ser.Load("Characters.json");
            bs.DataSource = characters;
            CharBox.DataSource = bs;
            bs.ResetBindings(false);
        }

        private void NewChar_Click(object sender, EventArgs e)
        {
            CharCreation charCreation = new CharCreation(characters, bs, stream);
            charCreation.Visible = true;
        }

        private void DelChar_Click(object sender, EventArgs e)
        {
           
                characters.Remove(characters[CharBox.SelectedIndex]) ;
                bs.ResetBindings(false);
                Ser.Save(characters, "Characters.json");

        }

        private void SelChar_Click(object sender, EventArgs e)
        {
            SelectedCharacter selected = new SelectedCharacter((Character)CharBox.SelectedItem);
            selected.Visible = true;
        }
    }
}
