using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 窗体传值
{
   public delegate void Setlabledelegate(string s);
    public partial class Form2 : Form
    {
        public  Setlabledelegate setlable;
        public Form2(Setlabledelegate _del)
        {
            //将委托（方法名）作为参数传递过来，并绑定给本类的委托变量
            this.setlable = _del;

            InitializeComponent();           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //调用委托方法，将textBox1的值传递过去（相当于执行了form1.Setlabletext()）
            setlable(textBox1.Text);
            //也可以写成下面这样
            //this.setlable.Invoke(textBox1.Text);
        }
    }
}
