using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace NagyFakGUI
{
    public partial class Form1 : Form
    {
        static List<Fa> fak = new List<Fa>();
        
        public Form1()
        {
            InitializeComponent();
            BackgroundImage = Image.FromFile("farajz.jpg");
            BackgroundImageLayout = ImageLayout.Stretch;

            string connectionString = "Server=localhost;Database=fak_db;User=root;Password=;";

            MySql.Data.MySqlClient.MySqlConnection connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
            connection.Open();

            var cmd = new MySql.Data.MySqlClient.MySqlCommand("SELECT `azon`,`faj`,`kormeret`,`meres`,nev FROM `fa` JOIN telepules ON telepules.id = fa.telepules_id;", connection);

            var reader = cmd.ExecuteReader();
            dataGridView1.Columns.Add("azon", "azon");
            dataGridView1.Columns.Add("faj", "faj");
            dataGridView1.Columns.Add("kormeret", "kormeret");
            dataGridView1.Columns.Add("meres","meres");
            while (reader.Read())
            {
                dataGridView1.Rows.Add(reader["azon"], reader["faj"], reader["kormeret"], reader["meres"]);
                fak.Add(new Fa(Convert.ToInt32(reader["azon"]), reader["faj"].ToString(), Convert.ToInt32(reader["kormeret"]), Convert.ToInt32(reader["meres"]), Convert.ToInt32(reader["meres"]), reader["nev"].ToString()));
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            var id = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            int azon = Convert.ToInt32(id);
            for (int i = 0; i < fak.Count; i++)
            {
                if (fak[azon].Azon == fak[i].Azon)
                {
                    label1.Text = "Telepulesneve:" + fak[i].TelepulesNev;
                    pictureBox1.Image = Image.FromFile("img/" + fak[i].TelepulesNev + ".jpg");
                    break;
                }
                if (fak[azon].Azon == fak[i].Azon)
                {
                    label1.Text = "Telepulesneve:" + fak[i].TelepulesNev;
                    pictureBox1.Image = Image.FromFile("img/" + fak[i].TelepulesNev + ".jpg");
                    break;
                }
            }
            
        }
    }

    class Fa
    {
        public int Azon;
        public string Faj;
        public int Kormeret;
        public int TelepulesId;
        public int Mereseve;
        public string TelepulesNev;

        public Fa(int azon, string faj, int kormeret, int telepulesId, int mereseve, string telepulesNev)
        {
            Azon = azon;
            Faj = faj;
            Kormeret = kormeret;
            TelepulesId = telepulesId;
            Mereseve = mereseve;
            TelepulesNev = telepulesNev;
            
        }
        public override string ToString()
        {
            return Azon + ";" + Faj + ";" + Kormeret + ";" + TelepulesId + ";" + Mereseve + ";" + TelepulesNev + ";";
        }
    }

    
}
