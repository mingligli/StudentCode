namespace 窗体传值
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //form2命名空间中已定义一个相应的委托，实例化时将委托作为参数传递过去，在form2中调用该委托即可实现传值
            Form2 form2 = new(Setlabletext);
            form2.ShowDialog();
        }

        private void Setlabletext(string s)
        {
            label1.Text = s;
        }

        
    }
}
