using Npgsql;
using NpgsqlTypes;
using System.Data;
using System.Globalization;

namespace Final_Project
{
    public partial class Form1 : Form
    {
        private readonly string _connectionString = "Host=localhost;Port=5432;Username=postgres;Password=Karan@26;Database=Login _dB";

        public Form1()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            conn.OpenAsync();

            const string Query = "DELETE FROM employee  WHERE id=@id";
            using var cmd = new NpgsqlCommand(Query, conn);

            if (!int.TryParse(txtid.Text, out var id))
            {
                MessageBox.Show("ID must be a valid integer.");
                return;
            }



            cmd.Parameters.Add("@id", NpgsqlDbType.Integer).Value = id;


            int rows = cmd.ExecuteNonQuery();
            MessageBox.Show(rows > 0 ? "Record Deleted Successfully" : "Failed");
            display();
            reset();
            conn.Close();
        }


        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private async void textBox4_TextChanged(object sender, EventArgs e)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            await conn.OpenAsync(); // await the open to complete

            string searchValue = txtsearch.Text ?? string.Empty;
            string query = "SELECT * FROM employee WHERE ename LIKE @ename";
            using var dataAdapter = new NpgsqlDataAdapter(query, conn);
            if (dataAdapter.SelectCommand == null)
            {
                MessageBox.Show("Failed to create select command.");
                return;
            }
            dataAdapter.SelectCommand.Parameters.AddWithValue("@ename", NpgsqlTypes.NpgsqlDbType.Text, searchValue + "%");
            var dataTable = new DataTable();
            dataAdapter.Fill(dataTable);
            if (dataTable.Rows.Count > 0)
                dataGridView1.DataSource = dataTable;
            else
                MessageBox.Show("No records found.");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            conn.OpenAsync();

            string searchValue = txtsearch.Text ?? string.Empty;
            string Query = "SELECT * FROM employee WHERE ename LIKE @ename +'%'";
            NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(Query, conn);
            if (dataAdapter.SelectCommand == null)
    {
        MessageBox.Show("Failed to create select command.");
        return;
    }
    dataAdapter.SelectCommand.Parameters.AddWithValue("@ename", NpgsqlTypes.NpgsqlDbType.Text, searchValue + "%");
    DataTable dataTable = new DataTable();
    dataAdapter.Fill(dataTable);
    if (dataTable.Rows.Count > 0)
    {
        dataGridView1.DataSource = dataTable;
    }
    else
    {
        MessageBox.Show("No records found.");
    }
}

        private async void btninsert_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtid.Text) == true)
            {
                txtid.Focus();
                errorProvider1.SetError(txtid, "Please enter ID");
            }
            else if (string.IsNullOrEmpty(txtname.Text) == true)
            {
                txtname.Focus();
                errorProvider2.SetError(this.txtname, "Please enter Name");
            }
            else if (cmbdesig.SelectedItem == null)
            {
                cmbdesig.Focus();
                errorProvider3.SetError(this.cmbdesig, "Please select Designation");

            }
            else if (string.IsNullOrEmpty(txtsalary.Text) == true)
            {
                txtsalary.Focus();
                errorProvider4.SetError(this.txtsalary, "Please enter Salary");
            }
            else
            {
                errorProvider1.Clear();
                errorProvider2.Clear();
                errorProvider3.Clear();
                errorProvider4.Clear();
                using var conn = new NpgsqlConnection(_connectionString);
                await conn.OpenAsync();
                const string Query1 = "SELECT COUNT(*) FROM employee WHERE id = @id";
                using var cmd1 = new NpgsqlCommand(Query1, conn);
                int idValue = int.TryParse(txtid.Text, out var idParsed) ? idParsed : -1;
                cmd1.Parameters.Add("@id", NpgsqlDbType.Integer).Value = idValue;
                NpgsqlDataReader reader1 = await cmd1.ExecuteReaderAsync();
                if (await reader1.ReadAsync())
                {
                    int count = reader1.GetInt32(0);
                    if (count > 0)
                    {
                        MessageBox.Show(txtid.Text + "ID already exists. Please use a different ID.");
                        await reader1.CloseAsync();
                        return;
                    }
                    else
                    {
                        await reader1.CloseAsync(); // Close reader before executing new command
                        const string Query = "INSERT INTO employee (id, ename, age, designation, salary) VALUES (@id, @ename, @age, @designation, @salary)";
                        using var cmd = new NpgsqlCommand(Query, conn);

                        if (!int.TryParse(txtid.Text, out var idInsert))
                        {
                            MessageBox.Show("ID must be a valid integer.");
                            return;
                        }

                        var age = (int)agefield.Value; // NumericUpDown -> int

                        if (!decimal.TryParse(txtsalary.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var salary))
                        {
                            MessageBox.Show("Salary must be a valid number.");
                            return;
                        }

                        cmd.Parameters.Add("@id", NpgsqlDbType.Integer).Value = idInsert;
                        cmd.Parameters.Add("@ename", NpgsqlDbType.Text).Value = txtname.Text ?? string.Empty;
                        cmd.Parameters.Add("@age", NpgsqlDbType.Integer).Value = age;
                        cmd.Parameters.Add("@designation", NpgsqlDbType.Text).Value = cmbdesig.Text ?? string.Empty;
                        cmd.Parameters.Add("@salary", NpgsqlDbType.Numeric).Value = salary;

                        int rows = await cmd.ExecuteNonQueryAsync();
                        MessageBox.Show(rows > 0 ? "Record Saved Successfully" : "Failed");
                        display();
                        reset();
                    }
                    conn.Close();
                }

            }
        }
        void reset()
        {
            txtid.Clear();
            txtname.Clear();
            agefield.Value = agefield.Minimum;
            cmbdesig.SelectedIndex = -1;
            txtsalary.Clear();
            txtid.Focus();
        }

        void display()
        {
            using var conn = new NpgsqlConnection(_connectionString);
            conn.Open();
            const string Query = "SELECT * FROM employee";
            using var cmd = new NpgsqlCommand(Query, conn);
            using var reader = cmd.ExecuteReader();
            var dataTable = new DataTable();
            dataTable.Load(reader);
            dataGridView1.DataSource = dataTable;
        }
        private void btnreset_Click(object sender, EventArgs e)
        {
            reset();
        }

        private void btnview_Click(object sender, EventArgs e)
        {
            display();
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            txtid.Text = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
            txtname.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            agefield.Value = Convert.ToDecimal(dataGridView1.SelectedRows[0].Cells[2].Value);
            cmbdesig.Text = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
            txtsalary.Text = dataGridView1.SelectedRows[0].Cells[4].Value.ToString();

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            conn.OpenAsync();

            const string Query = "UPDATE employee  SET id=@id, ename=@ename, age=@age, designation=@designation, salary=@salary WHERE id=@id";
            using var cmd = new NpgsqlCommand(Query, conn);

            if (!int.TryParse(txtid.Text, out var id))
            {
                MessageBox.Show("ID must be a valid integer.");
                return;
            }

            var age = (int)agefield.Value; // NumericUpDown -> int

            if (!decimal.TryParse(txtsalary.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var salary))
            {
                MessageBox.Show("Salary must be a valid number.");
                return;
            }

            cmd.Parameters.Add("@id", NpgsqlDbType.Integer).Value = id;
            cmd.Parameters.Add("@ename", NpgsqlDbType.Text).Value = txtname.Text ?? string.Empty;
            cmd.Parameters.Add("@age", NpgsqlDbType.Integer).Value = age;
            cmd.Parameters.Add("@designation", NpgsqlDbType.Text).Value = cmbdesig.Text ?? string.Empty;
            cmd.Parameters.Add("@salary", NpgsqlDbType.Numeric).Value = salary;

            int rows = cmd.ExecuteNonQuery();
            MessageBox.Show(rows > 0 ? "Record Update Successfully" : "Failed");
            display();
            reset();
            conn.Close();
        }
    }
}
