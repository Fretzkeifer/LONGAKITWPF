using System;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace LongakitWPF
{
    public partial class MainWindow : Window
    {
        string[] names = new string[100];
        string[] addresses = new string[100];
        int[] contactNo = new int[100];
        string[] profit = new string[100];
        string[] yr_sales = new string[100];
        char status = 'A';

        int index = 0;
        int updatedIndex = -1;
        public MainWindow()
        {

            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string yrsales = "";
            string name = txtName.Text;
            string profit = txtProfit.Text;
            string address = txtAddress.Text;
            string program = comboBoxProgram.Text;


            int contact;
            if (!int.TryParse(txtContactNo.Text, out contact))
            {
                MessageBox.Show("Please enter a valid contact number.", "Student Data", MessageBoxButton.OK);
                return;

            }
            if (rbOne.IsChecked == true) yrsales = "1";
            else if (rbTwo.IsChecked == true) yrsales = "2";
            else if (rbThree.IsChecked == true) yrsales = "3";
            else if (rbFour.IsChecked == true) yrsales = "4";
            else if (rbFive.IsChecked == true) yrsales = "5";

            if (name == "" || address == "" || program == "" || yrsales == "")
            {
                MessageBox.Show("ADDED", "Business Data", MessageBoxButton.OK);
                return;
            }

            SaveData(name, address, contact, profit, yrsales);
            ClearData();



        }



        private void SaveData(string n, string a, int c, string p, string y)
        {
            if (status == 'A')
            {
                //save to array
                names[index] = n;
                addresses[index] = a;
                contactNo[index] = c;
                profit[index] = p;
                yr_sales[index] = y;

                dataGrid.Items.Add(new
                {
                    Name = n,
                    Address = a,
                    ContactNo = c,
                    Profit = p,
                    YearSale = y,

                });
                //
                index++;
                //
                MessageBox.Show("Data saved successfully!", "Business Data", MessageBoxButton.OK);
            }
            else if (status == 'E' && updatedIndex >= 0)
            {
                //update array
                names[updatedIndex] = n;
                addresses[updatedIndex] = a;
                contactNo[updatedIndex] = c;
                profit[updatedIndex] = p;
                yr_sales[updatedIndex] = y;
                //update datagrid
                dataGrid.Items[updatedIndex] = new
                {
                    Name = n,
                    Address = a,
                    ContactNo = c,
                    Profit = p,
                    YearSale = y
                };
                status = 'A';
                MessageBox.Show("Data updated successfully!", "Business Data", MessageBoxButton.OK);
            }
        }

        private void dataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int i = dataGrid.SelectedIndex;
            if (i >= 0)
            {
                txtName.Text = names[i];
                txtAddress.Text = addresses[i];
                txtProfit.Text = profit[i];
                txtContactNo.Text = contactNo[i].ToString();
                if (yr_sales[i] == "1") rbOne.IsChecked = true;
                else if (yr_sales[i] == "2") rbTwo.IsChecked = true;
                else if (yr_sales[i] == "3") rbThree.IsChecked = true;
                else if (yr_sales[i] == "4") rbFour.IsChecked = true;
                else if (yr_sales[i] == "5") rbFive.IsChecked = true;
                //make the delete data button enabled
                btnDeleteData.IsEnabled = true;
                //change the status to E or Update
                status = 'E';
                updatedIndex = i;
            }
        }

        private void btnDeleteData_Click(object sender, RoutedEventArgs e)
        {
            int deleteIndex = dataGrid.SelectedIndex;

            if (deleteIndex < 0)
            {
                MessageBox.Show("please select a row to delete.");
                return;
            }
            ShiftElement(deleteIndex);

            //
            index--;
            //
            RefreshDataGrid();
            ClearData();

            //
            btnDeleteData.IsEnabled = false;
            //
            MessageBox.Show("Data deleted successfully!", "Business Data", MessageBoxButton.OK);

        }

        private void ShiftElement(int deleteIndex)
        {
            for (int i = deleteIndex; i < index - 1; i++)
            {
                names[i] = names[i + 1];
                addresses[i] = addresses[i + 1];
                contactNo[i] = contactNo[i + 1];
                profit[i] = profit[i + 1];
                yr_sales[i] = yr_sales[i + 1];
            }
        }

        private void RefreshDataGrid()
        {
            dataGrid.Items.Clear();
            for (int i = 0; i < index; i++)
            {
                dataGrid.Items.Add(new
                {
                    Name = names[i],
                    Address = addresses[i],
                    ContactNo = contactNo[i],
                    Profit = profit[i],
                    YearSale = yr_sales[i]
                });
            }
        }

        private void ClearData()
        {
            txtName.Text = "";
            txtAddress.Text = "";
            txtContactNo.Text = "";
            txtProfit.Text = "";
            comboBoxProgram.SelectedIndex = -1;

            rbOne.IsChecked = false;
            rbTwo.IsChecked = false;
            rbThree.IsChecked = false;
            rbFour.IsChecked = false;
            rbFive.IsChecked = false;

        }


    }
}     
