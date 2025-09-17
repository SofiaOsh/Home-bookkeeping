using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

using System.Data;
using System.Data.Common;
using System.Data.SQLite;
using System.IO;
using System.Globalization;



namespace HomeBookkeeping
{
    public partial class form1 : Form
    {
        double Money, AllMoney;

        SQLiteFactory factory = (SQLiteFactory)DbProviderFactories.GetFactory("System.Data.SQLite");
        SQLiteConnection connection = new SQLiteConnection();
        SQLiteCommand command = new SQLiteCommand();

        string UserName;
        bool NewUser = false;

        public form1()
        {

            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            DateRash.Format = DateTimePickerFormat.Short;// .Custom;
            User_Combo();
        }

        private bool OpenConnection(string nameuser)
        {
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
            connection = (SQLiteConnection)factory.CreateConnection();
            connection.ConnectionString = "Data Source=" + nameuser + ".db";

            try
            {
                connection.Open();
            }
            catch (SystemException ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }

            command.Connection = connection;
            return true;
        }

        private void User_Combo()
        {
            comboBox1.Items.Clear();
            SQLiteFactory factoryop = (SQLiteFactory)DbProviderFactories.GetFactory("System.Data.SQLite");
            SQLiteConnection connectionop = new SQLiteConnection();
            SQLiteCommand commop = new SQLiteCommand();

            connectionop = (SQLiteConnection)factory.CreateConnection();
            connectionop.ConnectionString = "Data Source=Setting.db";
            connectionop.Open();

            commop.Connection = connectionop;
            commop.CommandText = String.Format("SELECT Name FROM NameUser");
            commop.ExecuteNonQuery();

            SQLiteDataReader reader = commop.ExecuteReader();

            int count = reader.FieldCount;

            while (reader.Read())
            {
                object getname = reader[0];
                comboBox1.Items.Add(getname);
            }

            reader.Close();
        }

        private void On_Open_File(object sender, EventArgs e)
        {
            {
                UserName = comboBox1.Text;
                OpenConnection(UserName);
                this.table1.Rows.Clear();
                ComboBoxAccount();
                AddRashodDohod();
                label7.Text = All_Money() + " ₽";
                Draw_Diagram();
                this.Text = "Домашняя бухгалтерия. Добро пожаловать, " + UserName;
            }
        }

        // Создание пользователя
        private void On_Create_File(object sender, EventArgs e)
        {
            NewUser formuser = new NewUser();
            formuser.StartPosition = FormStartPosition.CenterScreen;

            if (formuser.ShowDialog(this) == DialogResult.OK)
            {
                string name = formuser.GetUserName();
                NewUser = true;
                //Добавление нового пользователя в БД Setting
                SQLiteConnection con = new SQLiteConnection("data source = Setting.db");
                SQLiteCommand comd = new SQLiteCommand(con);
                con.Open();

                string Svyaz = "INSERT INTO NameUser (Name) VALUES ('" + name + "');";
                comd.CommandText = Svyaz;
                comd.ExecuteNonQuery();
                con.Close();

                //Создание новой БД
                //if (!File.Exists(name + ".db")) { MessageBox.Show("Введите другое имя пользователя. Данное имя уже занято."); return; };

                OpenConnection(name);

                string CreateDBAccounts = @"CREATE TABLE [Accounts]( [ID] INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, [Name] CHAR (100) NOT NULL)";
                string CreateDBOperations = @"CREATE TABLE [Operations]( [Date] DATE NOT NULL , [Type_Oper] INTEGER NOT NULL, [Category] CHAR (100), [ID_Account_Source] INTEGER NOT NULL, [Summa] DOUBLE NOT NULL, [Comment] CHAR (100))";
                string CreateDBTypeOper = @"CREATE TABLE [Types_Oper]( [ID] INTEGER  NOT NULL PRIMARY KEY AUTOINCREMENT, [Typs] INT NOT NULL, [Name] CHAR (100) NOT NULL)";

                command.CommandText = CreateDBAccounts;
                command.ExecuteNonQuery();
                command.CommandText = CreateDBOperations;
                command.ExecuteNonQuery();
                command.CommandText = CreateDBTypeOper;
                command.ExecuteNonQuery();

                NewUser = false;
                UserName = name;

                this.Text = "Домашняя бухгалтерия. Добро пожаловать, " + UserName;

                AddRashodDohod();
                ComboBoxAccount();
                Add_Defaul_Category();
                ComboBoxRashodDohod(null, null);
                User_Combo();
                Draw_Diagram();
            }

            formuser.Dispose();
        }

        private void On_New_Count(object sender, EventArgs e)
        {
            if (UserName != null)
            {
                NewCountForm newcount = new NewCountForm();
                newcount.StartPosition = FormStartPosition.CenterScreen;

                if (newcount.ShowDialog(this) == DialogResult.OK)
                {

                    string Insertcount = "INSERT INTO Accounts (Name) VALUES ('" + newcount.NewTextCount() + "');";
                    command.CommandText = Insertcount;
                    command.ExecuteNonQuery();

                    string mon = newcount.MoneyCount();

                    double money = Convert.ToDouble(newcount.MoneyCount());

                    string IDAccount = "SELECT ID FROM Accounts Where Name='" + newcount.NewTextCount() + "';";
                    command.CommandText = IDAccount;

                    Int64 IDnumber = (Int64)command.ExecuteScalar();

                    string nowdate = Convert.ToString(DateTime.Now.ToString("yyyy-MM-dd"));
                    string nowdate2 = Convert.ToString(DateTime.Now.ToString("dd.MM.yyyy"));
                    string InsertOper = "INSERT INTO Operations (Date,Type_Oper,Category,ID_Account_Source,Summa,Comment) VALUES ('" + nowdate + "'," + 1 + ",'Создание счёта'," + IDnumber + "," + mon + ", 'Создание счёта');";
                    command.CommandText = InsertOper;
                    command.ExecuteNonQuery();

                    this.table1.Rows.Add(nowdate2, null, null, money, money, "Создание счёта");
                    Money = money;
                    ComboBoxAccount();
                    label7.Text = All_Money() + " ₽";
                }
            }
            Draw_Diagram();
        }

        private void ComboBoxAccount()
        {
            command.CommandText = String.Format("SELECT Name FROM Accounts");

            SQLiteDataReader reader = command.ExecuteReader();

            int count = reader.FieldCount;
            comboBoxAccount.Items.Clear();
            while (reader.Read())
            {
                object getname = reader[0];
                comboBoxAccount.Items.Add(getname);
            }

            reader.Close();

            if (comboBoxAccount.Items.Count >= 1) comboBoxAccount.SelectedIndex = 0;
        }

        private void AddRashodDohod()
        {
            RashDoh.Items.Clear();
            RashDoh.Items.Add("Расход");
            RashDoh.Items.Add("Доход");
            RashDoh.SelectedIndex = 0;
        }

        private void ComboBoxRashodDohod(object sender, EventArgs e)
        {
            int num = RashDoh.SelectedIndex;

            Kategoria.Items.Clear();


            command.CommandText = String.Format("SELECT Name FROM Types_Oper Where Typs = " + num);
            SQLiteDataReader reader = command.ExecuteReader();

            int count = reader.FieldCount;
            while (reader.Read())
            {
                object getname = reader[0];
                Kategoria.Items.Add(getname);
            }
            /*if (Kategoria.Items.Count >= 1)
            {
                Kategoria.SelectedIndex = 0;
            }*/
            reader.Close();

        }

        private void Add_Defaul_Category()
        {
            command.CommandText = String.Format("INSERT INTO Types_Oper (Typs, Name) VALUES (" + 0 + ", 'Продукты');");
            command.ExecuteNonQuery();
            command.CommandText = String.Format("INSERT INTO Types_Oper (Typs, Name) VALUES (" + 0 + ", 'Хоз.товары');");
            command.ExecuteNonQuery();
            command.CommandText = String.Format("INSERT INTO Types_Oper (Typs, Name) VALUES (" + 0 + ", 'Прочее');");
            command.ExecuteNonQuery();
        }

        private void Add_Category(object sender, EventArgs e)
        {
            if (UserName != null)
            {
                Add_Category_Form newcat = new Add_Category_Form();
                newcat.StartPosition = FormStartPosition.CenterScreen;

                if (newcat.ShowDialog(this) == DialogResult.OK)
                {
                    command.CommandText = String.Format("INSERT INTO Types_Oper (Typs,Name) VALUES (" + newcat.linenamberrasdoh() + ",'" + newcat.linecategoria() + "');");
                    command.ExecuteNonQuery();
                    ComboBoxRashodDohod(null, null);
                }
            }
            //Draw_Diagram();
        }

        private void On_ButtonDobavit(object sender, EventArgs e)
        {
            if (RashDoh.Text != null && Kategoria.Text != null && SummaPok.Text != null && Kategoria.Text != null && comboBoxAccount.SelectedIndex > -1)
            {
                if (RashDoh.SelectedIndex == 0) this.table1.Rows.Add(DateRash.Text, Kategoria.Text, SummaPok.Text, null, null, Commentariy.Text);
                else this.table1.Rows.Add(DateRash.Text, Kategoria.Text, null, SummaPok.Text, null, Commentariy.Text);

                int count = this.table1.RowCount;
                if (count > 0) this.table1.Rows[count - 1].Visible = true;

                int numberaccount = comboBoxAccount.SelectedIndex + 1;
                DateTime date = DateRash.Value;

                command.CommandText = String.Format("INSERT INTO Operations (Date, Type_Oper, Category, ID_Account_Source, Summa, Comment) VALUES('{2:d4}-{1:d02}-{0:d02}',{3},'{4}',{5},{6},'{7}');", date.Day, date.Month, date.Year, RashDoh.SelectedIndex, Kategoria.Text, numberaccount, Convert.ToDouble(SummaPok.Text), Commentariy.Text);
                command.ExecuteNonQuery();
                SummaPok.Clear();
                Commentariy.Clear();
                Insert_DataGrid();
                label7.Text = All_Money() + " ₽";
                Draw_Diagram();
             }
        }

        private void Insert_DataGrid()
        {
            this.table1.Rows.Clear();

            command.CommandText = String.Format("SELECT Date, Type_Oper, Category, ID_Account_Source, Summa, Comment FROM Operations");
            SQLiteDataReader reader = command.ExecuteReader();

            bool isFirst = true;
            if (reader.HasRows) // если есть данные
            {
                while (reader.Read())   // построчно считываем данные
                {
                    DateTime date = DateTime.Parse(reader["Date"].ToString());

                    Int64 type = reader.GetInt64(1);//["Type_Oper"];
                    var cate = reader["Category"];
                    Int64 accountnum = reader.GetInt64(3);
                    double sum = reader.GetDouble(4);
                    var com = reader["Comment"];
                    string txdate = date.ToString("dd.MM.yyyy");

                    if (isFirst) Money = sum;

                    if (comboBoxAccount.SelectedIndex > -1)
                    {
                        int numberaccount = comboBoxAccount.SelectedIndex + 1;
                        if (accountnum == numberaccount)
                        {
                            if (isFirst) { isFirst = false; this.table1.Rows.Add(txdate, cate, null, sum, Money, com); }
                            else
                            {
                                if (type == 0)
                                { Money -= sum; this.table1.Rows.Add(txdate, cate, sum, null, Money, com); }
                                else { Money += sum; this.table1.Rows.Add(txdate, cate, null, sum, Money, com); }
                            }
                        }

                    }

                }
            }
            reader.Close();

            int count = this.table1.RowCount;
            if (count > 0)this.table1.Rows[count - 1].Visible = true;
        }

        private void On_Account_Changed(object sender, EventArgs e)
        {

            Insert_DataGrid();
        }

        private string All_Money()
        {
            command.CommandText = String.Format("SELECT Type_Oper, Summa FROM Operations");
            SQLiteDataReader reader = command.ExecuteReader();
            AllMoney = 0;
            if (reader.HasRows) // если есть данные
            {
                while (reader.Read())   // построчно считываем данные
                {
                    Int64 type = (Int64)reader["Type_Oper"];
                    double money = (double)reader["Summa"];

                    if (type == 0) AllMoney -= money;
                    else AllMoney += money;
                }
            }
            reader.Close();
            return Convert.ToString(AllMoney);
        }

        private void Glavnaya_Accounts_Money()
        {

        }

        private void Graphic_Glavnaya_Stolbchaty(double a, double b, double c)
        {
            chart1.Series[0].Points.AddXY(Convert.ToDouble(2), a);
            chart1.Series[1].Points.AddXY(Convert.ToDouble(4), b);
            chart1.Series[2].Points.AddXY(Convert.ToDouble(5), c);
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
           label8.Text = DateTime.Now.Hour.ToString("00") + ":" + DateTime.Now.Minute.ToString("00") + ":" + DateTime.Now.Second.ToString("00");
        }

        private void On_Change_Date(object sender, EventArgs e)
        {
            Draw_Diagram();
        }

        private void Draw_Diagram()
        {
            if (connection.State == ConnectionState.Open)
            {
                command.CommandText = String.Format("SELECT COUNT(*) FROM Types_Oper WHERE Typs = 0");
                Int64 IDnumber = (Int64)command.ExecuteScalar();
                string[] namemass = new string[IDnumber];

                command.CommandText = String.Format("SELECT Name FROM Types_Oper WHERE Typs = 0");
                SQLiteDataReader readername = command.ExecuteReader();
                int j = 0;
                while (readername.Read())
                {
                    if (readername.HasRows)
                    {
                        namemass[j++] = readername.GetString(0);
                    }
                }
                readername.Close();


                DateTime FirstDay, LastDay;
                if (radioButton2.Checked)
                {
                    int month = DateTime.Today.Month - 1; if (month == 0) month = 12;
                    FirstDay = new DateTime(DateTime.Today.Year, month, 1);
                    LastDay = new DateTime(DateTime.Today.Year, month, DateTime.DaysInMonth(DateTime.Today.Year, month));
                }

                else if (radioButton3.Checked) //Year
                {
                    FirstDay = new DateTime(DateTime.Today.Year, 1, 1);

                    LastDay = new DateTime(DateTime.Today.Year, 12, 31);
                }
                else
                {
                    FirstDay = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

                    LastDay = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.DaysInMonth(DateTime.Today.Year, DateTime.Today.Month));
                }

                double TotalDohod = 0, TotalRashod = 0;
                double[] summa = new double[IDnumber]; for (int i = 0; i < IDnumber; i++) summa[i] = 0;

                command.CommandText = String.Format("SELECT Date, Type_Oper, Category, Summa  FROM Operations");
                SQLiteDataReader reader = command.ExecuteReader();

                if (reader.HasRows) // если есть данные
                {
                    while (reader.Read())   // построчно считываем данные
                    {
                        DateTime date = reader.GetDateTime(0);
                        Int64 type = reader.GetInt64(1);
                        string cate = reader.GetString(2);
                        double sum = reader.GetDouble(3);

                        if (date >= FirstDay && date <= LastDay)
                        {
                            if (type == 0) for (int i = 0; i < IDnumber; i++) if (namemass[i] == cate) summa[i] += sum;

                            if (type == 0) TotalRashod += sum; else TotalDohod += sum;
                        }
                    }
                }
                reader.Close();

                // Расходы по категориям
                chart1.Series.Clear();

                for (int i = 0; i < IDnumber; i++)
                {
                    chart1.Series.Add(namemass[i]);
                    chart1.Series[i].Points.AddXY(i + 1, summa[i]);
                }
                chart1.ChartAreas[0].RecalculateAxesScale();


                //Круговая диаграмма 3 расходов
                double max1 = -1, max2 = -1, max3 = -1;
                int in1 = -1, in2 = -1, in3 = -1;

                for (j = 0; j < IDnumber; j++)
                {
                    if (max1 < summa[j]) { max1 = summa[j]; in1 = j; }
                }
                for (j = 0; j < IDnumber; j++)
                {
                    if (max2 < summa[j] && j != in1) { max2 = summa[j]; in2 = j; }
                }
                for (j = 0; j < IDnumber; j++)
                {
                    if (max3 < summa[j] && j != in1 && j != in2) { max3 = summa[j]; in3 = j; }
                }

                chart2.Series["s1"].Points.Clear();

                DataPoint item = new DataPoint(1, max1);
                item.LegendText = namemass[in1];
                chart2.Series["s1"].Points.Add(item);

                item = new DataPoint(2, max2);
                item.LegendText = namemass[in2];
                chart2.Series["s1"].Points.Add(item);

                item = new DataPoint(3, max3);
                item.LegendText = namemass[in3];
                chart2.Series["s1"].Points.Add(item);

                //Доход-расход
                chart3.Series.Clear();

                chart3.Series.Add("Доход");
                chart3.Series.Add("Расход");

                item = new DataPoint(1, TotalDohod);
                item.LegendText = "Доход";
                chart3.Series[0].Points.Add(item);

                item = new DataPoint(1, TotalRashod);
                item.LegendText = "Расход";
                chart3.Series[1].Points.Add(item);

                chart3.ChartAreas[0].RecalculateAxesScale();
            }
        }
    }
}



