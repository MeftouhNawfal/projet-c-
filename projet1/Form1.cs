using System;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace projet1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection cnx = new SqlConnection();
            cnx.ConnectionString = "Data Source=DESKTOP-CFN95FE\\SQLEXPRESS;Initial Catalog=TEST;Integrated Security=True";

            string query = "SELECT * FROM Personnes";
            SqlCommand cmd = new SqlCommand(query, cnx);

            cnx.Open();
            SqlDataReader rd = cmd.ExecuteReader();
            if (rd.HasRows == true)
            {
                this.dgv.Rows.Clear();
                while (rd.Read())
                {
                    this.dgv.Rows.Add(rd[0], rd[1], rd[2], rd[3]);
                }

            }
            else
            {
                MessageBox.Show("La base de donnee est vide");
            }
            cnx.Close();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            SqlConnection cnx = new SqlConnection();
            cnx.ConnectionString = "Data Source=DESKTOP-CFN95FE\\SQLEXPRESS;Initial Catalog=TEST;Integrated Security=True";
            string query = "INSERT INTO Personnes (Nom, Prenom, Telephone) VALUES (@Nom, @Prenom, @Telephone)";
            SqlCommand cmd = new SqlCommand(query, cnx);
            cmd.Parameters.AddWithValue("@Nom", inputNom.Text);
            cmd.Parameters.AddWithValue("@Prenom", inputPrenom.Text);
            cmd.Parameters.AddWithValue("@Telephone", inputTelephone.Text);
            cnx.Open();
            int rowsAffected = cmd.ExecuteNonQuery();
            button2_Click(sender, e);
            if (rowsAffected > 0)
            {
                MessageBox.Show("Enregistrement ajoute avec succes");
            }
            else
            {
                MessageBox.Show("Echec de l'ajout de l'enregistrement");
            }
        }
    }
}
