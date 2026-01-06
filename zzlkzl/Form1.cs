using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace zzlkzl
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string str = "ASDFGHJKLQWERTYUIOPZXCVBNM";
        string str1 = "qwertyuiopasdfghjklzxcvbnm";
        string str2 = "!@#$%^&*()-_+=/|'?";
        public Random rnd = new Random();
        
       
        private void button1_Click(object sender, EventArgs e)
        {
            string word = textBox3.Text;
            string password = "";
            char[] chars = str.ToCharArray();
            char[] chars1 = str1.ToCharArray();
            char[] chars2 = str2.ToCharArray();
            int n = int.Parse(textBox1.Text);
            char[] chars4 = word.ToCharArray();
            int count = chars4.Length;
            int chance = rnd.Next(1, 3);
            for (int i = 0; i < n-count; i++)
            {   
               
                int a = rnd.Next(1, 5);
                if (a == 1)
                {
                    password += chars[rnd.Next(0,24)];
                   
                }
                if(a == 2) 
                {
                    int r = rnd.Next(0, 9);
                    password += r.ToString();
                   
                }
                if (a == 3)
                {
                    password += chars1[rnd.Next(0, 24)];
                   
                }
                if (a == 4)
                {
                    password += chars2[rnd.Next(0, 18)];
                }
                if (chance == 1)
                {
                    if (word != "")
                    {
                        password += word;
                        chance = 0;
                    }
                }
            }
            textBox2.Text = password;
        }
    }
}
