namespace Exam_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(maskedTextBox1, "0 və 10 arasında qiymət daxil edin.");
            toolTip1.SetToolTip(maskedTextBox2, "0 və 10 arasında qiymət daxil edin.");
            toolTip1.SetToolTip(maskedTextBox3, "0 və 10 arasında qiymət daxil edin.");
            toolTip1.SetToolTip(maskedTextBox4, "0 və 20 arasında qiymət daxil edin.");
            toolTip1.SetToolTip(maskedTextBox5, "0 və 50 arasında qiymət daxil edin.");
        }

        private void exit_Click(object sender, EventArgs e)
        {
            DialogResult d = MessageBox.Show("Çıxmaq istədiyinizdən əminsinizmi?", "Çıxış", MessageBoxButtons.YesNo);
            if (d == DialogResult.Yes)
            {
                Close();
            }
        }

        private void hesabla_Click(object sender, EventArgs e)
        {
            if (maskedTextBox1.Text == "" || maskedTextBox2.Text == "" || maskedTextBox3.Text == "" ||
                maskedTextBox4.Text == "" || maskedTextBox5.Text == "" || maskedTextBox6.Text == "" ||
                textBox1.Text == "")
            {
                if (maskedTextBox1.Text == "") errorProvider1.SetError(maskedTextBox1, "Qiymət daxil edin!");
                else errorProvider1.Clear();
                if (maskedTextBox2.Text == "") errorProvider2.SetError(maskedTextBox2, "Qiymət daxil edin!");
                else errorProvider2.Clear();
                if (maskedTextBox3.Text == "") errorProvider3.SetError(maskedTextBox3, "Qiymət daxil edin!");
                else errorProvider3.Clear();
                if (maskedTextBox4.Text == "") errorProvider4.SetError(maskedTextBox4, "Qiymət daxil edin!");
                else errorProvider4.Clear();
                if (maskedTextBox5.Text == "") errorProvider5.SetError(maskedTextBox5, "Qiymət daxil edin!");
                else errorProvider5.Clear();
                if (maskedTextBox6.Text == "") errorProvider6.SetError(maskedTextBox6, "Tələbə nömrəsini daxil edin!");
                else errorProvider6.Clear();
                if (textBox1.Text == "") errorProvider7.SetError(textBox1, "Ad və soyadı daxil edin!");
                else errorProvider7.Clear();
            }
            else
            {
                errorProvider1.Clear();
                errorProvider2.Clear();
                errorProvider3.Clear();
                errorProvider4.Clear();
                errorProvider5.Clear();
                errorProvider6.Clear();
                errorProvider7.Clear();
                int sdf1 = int.Parse(maskedTextBox1.Text);
                int sdf2 = int.Parse(maskedTextBox2.Text);
                int ff = int.Parse(maskedTextBox3.Text);
                int sem = int.Parse(maskedTextBox4.Text);
                int final = int.Parse(maskedTextBox5.Text);
                int result = sdf1 + sdf2 + ff + sem + final;
                if (final >= 17)
                {
                    if (result >= 91) dataGridView1.Rows.Add(maskedTextBox6.Text, textBox1.Text, $"{result} - A");
                    else if (result >= 81) dataGridView1.Rows.Add(maskedTextBox6.Text, textBox1.Text, $"{result} - B");
                    else if (result >= 71) dataGridView1.Rows.Add(maskedTextBox6.Text, textBox1.Text, $"{result} - C");
                    else if (result >= 61) dataGridView1.Rows.Add(maskedTextBox6.Text, textBox1.Text, $"{result} - D");
                    else if (result >= 51) dataGridView1.Rows.Add(maskedTextBox6.Text, textBox1.Text, $"{result} - E");
                    else dataGridView1.Rows.Add(maskedTextBox6.Text, textBox1.Text, $"{result} - F");
                }
                else
                {
                    dataGridView1.Rows.Add(maskedTextBox6.Text, textBox1.Text, $"{result} - F");
                }

            }
        }

        private void clear_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            errorProvider2.Clear();
            errorProvider3.Clear();
            errorProvider4.Clear();
            errorProvider5.Clear();
            errorProvider6.Clear();
            errorProvider7.Clear();
            maskedTextBox1.Clear();
            maskedTextBox2.Clear();
            maskedTextBox3.Clear();
            maskedTextBox4.Clear();
            maskedTextBox5.Clear();
            maskedTextBox6.Clear();
            textBox1.Clear();
        }
    }
}
