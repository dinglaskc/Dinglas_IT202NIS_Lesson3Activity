namespace L3_Act
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //2. a.
            comboBox1.Items.Add("BS Information Technology");
            comboBox1.Items.Add("BS Computer Engineering");
            comboBox1.Items.Add("BS Electrical Engineering");
            comboBox1.Items.Add("BS Computer Science");
            comboBox1.Items.Add("BS Mechanical Engineering");
            comboBox1.Items.Add("BS Industrial Engineering");
            //

            comboBox2.Items.Add("1st Year");
            comboBox2.Items.Add("2nd Year");
            comboBox2.Items.Add("3rd Year");
            comboBox2.Items.Add("4th Year");

            comboBox3.Items.Add("No");
            comboBox3.Items.Add("Yes");

            comboBox4.Items.Add("Installment");
            comboBox4.Items.Add("Full Payment");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //b. and c.
            int lec1 = 0, lec2 = 0, lec3 = 0, lec4 = 0, lec5 = 0, lec6 = 0, lec7 = 0;
            int lab1 = 0, lab2 = 0, lab3 = 0, lab4 = 0, lab5 = 0, lab6 = 0, lab7 = 0;

            int.TryParse(txtLec1.Text, out lec1);
            int.TryParse(txtLec2.Text, out lec2);
            int.TryParse(txtLec3.Text, out lec3);
            int.TryParse(txtLec4.Text, out lec4);
            int.TryParse(txtLec5.Text, out lec5);
            int.TryParse(txtLec6.Text, out lec6);
            int.TryParse(txtLec7.Text, out lec7);

            int.TryParse(txtLab1.Text, out lab1);
            int.TryParse(txtLab2.Text, out lab2);
            int.TryParse(txtLab3.Text, out lab3);
            int.TryParse(txtLab4.Text, out lab4);
            int.TryParse(txtLab5.Text, out lab5);
            int.TryParse(txtLab6.Text, out lab6);
            int.TryParse(txtLab7.Text, out lab7);

            int cred1 = lec1 + lab1;
            int cred2 = lec2 + lab2;
            int cred3 = lec3 + lab3;
            int cred4 = lec4 + lab4;
            int cred5 = lec5 + lab5;
            int cred6 = lec6 + lab6;
            int cred7 = lec7 + lab7;

            txtCred1.Text = cred1.ToString();
            txtCred2.Text = cred2.ToString();
            txtCred3.Text = cred3.ToString();
            txtCred4.Text = cred4.ToString();
            txtCred5.Text = cred5.ToString();
            txtCred6.Text = cred6.ToString();
            txtCred7.Text = cred7.ToString();

            int totalLecUnits = lec1 + lec2 + lec3 + lec4 + lec5 + lec6 + lec7;
            int totalLabUnits = lab1 + lab2 + lab3 + lab4 + lab5 + lab6 + lab7;
            int totalCredUnits = cred1 + cred2 + cred3 + cred4 + cred5 + cred6 + cred7;

            //2. b.
            txtTotalCred.Text = totalLecUnits.ToString();
            //

            //d. - h.
            int LECTURE_FEE = 1500;
            int LABORATORY_FEE = 2500;
            int CISCO_LAB_FEE = 4500;
            int EXAM_BOOKLET_FEE = 450;
            int SAP_FEE = 2000;
            int DOWNPAYMENT = 8000;

            //i.
            int totalTuitionFee = totalLecUnits * LECTURE_FEE;
            //k.
            int comLabFee = totalLabUnits * LABORATORY_FEE;

            txtTTF.Text = totalTuitionFee.ToString();
            textBox1.Text = comLabFee.ToString();
            txtSapFee.Text = SAP_FEE.ToString();
            txtCLF.Text = CISCO_LAB_FEE.ToString();
            txtEBF.Text = EXAM_BOOKLET_FEE.ToString();

            //j
            int totalOtherFees = comLabFee + CISCO_LAB_FEE + SAP_FEE + EXAM_BOOKLET_FEE;

            txtTOF.Text = totalOtherFees.ToString();
            txtMF.Text = totalOtherFees.ToString();

            //l.
            int totalTuitionAndFees = totalTuitionFee + totalOtherFees;
            txtTTF.Text = totalTuitionAndFees.ToString();

            //m.
            int balance = totalTuitionAndFees - DOWNPAYMENT;
            int installment = balance / 3;

            textBox3.Text = "Installment";
            textBox5.Text = DOWNPAYMENT.ToString();
            textBox6.Text = installment.ToString();
            textBox7.Text = installment.ToString();
            textBox8.Text = installment.ToString();

            textBox9.Text = DOWNPAYMENT.ToString();
            textBox10.Text = totalTuitionAndFees.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //2. c.
            txtCourseCode1.Text = ""; txtSection1.Text = ""; txtDesc1.Text = "";
            txtLec1.Text = ""; txtLab1.Text = ""; txtCred1.Text = "";
            txtTime1.Text = ""; txtDay1.Text = ""; txtRoom1.Text = "";

            txtCourseCode2.Text = ""; txtSection2.Text = ""; txtDesc2.Text = "";
            txtLec2.Text = ""; txtLab2.Text = ""; txtCred2.Text = "";
            txtTime2.Text = ""; txtDay2.Text = ""; txtRoom2.Text = "";

            txtCourseCode3.Text = ""; txtSection3.Text = ""; txtDesc3.Text = "";
            txtLec3.Text = ""; txtLab3.Text = ""; txtCred3.Text = "";
            txtTime3.Text = ""; txtDay3.Text = ""; txtRoom3.Text = "";

            txtCourseCode4.Text = ""; txtSection4.Text = ""; txtDesc4.Text = "";
            txtLec4.Text = ""; txtLab4.Text = ""; txtCred4.Text = "";
            txtTime4.Text = ""; txtDay4.Text = ""; txtRoom4.Text = "";

            txtCourseCode5.Text = ""; txtSection5.Text = ""; txtDesc5.Text = "";
            txtLec5.Text = ""; txtLab5.Text = ""; txtCred5.Text = "";
            txtTime5.Text = ""; txtDay5.Text = ""; txtRoom5.Text = "";

            txtCourseCode6.Text = ""; txtSection6.Text = ""; txtDesc6.Text = "";
            txtLec6.Text = ""; txtLab6.Text = ""; txtCred6.Text = "";
            txtTime6.Text = ""; txtDay6.Text = ""; txtRoom6.Text = "";

            txtCourseCode7.Text = ""; txtSection7.Text = ""; txtDesc7.Text = "";
            txtLec7.Text = ""; txtLab7.Text = ""; txtCred7.Text = "";
            txtTime7.Text = ""; txtDay7.Text = ""; txtRoom7.Text = "";

            txtTotalCred.Text = "";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //2. d. 
            txtStudentName.Text = "";
            txtStudentNo.Text = "";
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
            comboBox4.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Today;
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
          
        }
    }
}
