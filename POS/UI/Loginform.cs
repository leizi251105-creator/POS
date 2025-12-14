using POS.BLL;
using POS.MODEL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POS.UI
{
    public partial class Loginform : Form
    {
        UserService _userService;

        public Loginform()
        {
            InitializeComponent();
            _userService = new UserService();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cmdCan_Click(object sender, EventArgs e)
        {
           this.Close();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtPassword.Text.Trim();
            string password = txtPassword.Text.Trim();
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Tên không được để trống");
                txtUsername.Focus();
                return;
                {
                    if (string.IsNullOrEmpty(password))
                    {
                        MessageBox.Show("Mật khẩu khôgn được để trống");
                        txtPassword.Focus();
                        return;
                    } 
                        
                }
            }    
            NewMethod(username, password);
        }
        
        private void NewMethod(string username, string password)
        {
            try
            {
                User authenticatedUser = _userService.AuthenticatedUser(username, password);
                if (authenticatedUser != null)
                {
                    MessageBox.Show("Chào mừng" + authenticatedUser.Fullname + " Đăng nhập thành công");
                    new Form1().Show();
                    this.Hide();

                }
                else
                {
                    MessageBox.Show("Đăng nhập thất bại");
                    this.txtUsername.Focus();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Tên đăng nhập hoặc mật khẩu không đúng");

            }
        }
    }
}
