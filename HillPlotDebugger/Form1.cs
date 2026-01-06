using System.IO.Ports;

namespace HillPlotDebugger
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        #region 变量定义
        bool PlotOpened = false; //绘图窗口是否打开
        SerialPort serialPort1 = new SerialPort(); //串口对象
        #endregion
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
        /// <summary>
        /// 初始化窗体
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_Load(object sender, EventArgs e)
        {
            //更新串口号
            this.comboBox1.Items.Clear();
            this.comboBox1.Items.AddRange(SerialPort.GetPortNames());
            //设置波特率
            this.comboBox2.SelectedIndex = 2;
            //设置数据位
            this.comboBox3.SelectedIndex = 1;
            //设置校验位
            this.comboBox4.SelectedIndex = 0;
            //设置停止位
            this.comboBox5.SelectedIndex = 0;
        }
        /// <summary>
        /// 打开串口
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click(object sender, EventArgs e)
        {
            if (PlotOpened == false){//打开串口
                this.button1.Text = "关闭串口";
                PlotOpened = true;
                try
                {
                    serialPort1.PortName = this.comboBox1.Text;
                    serialPort1.BaudRate = int.Parse(this.comboBox2.Text);
                    serialPort1.DataBits = int.Parse(this.comboBox3.Text);
                    serialPort1.Parity = (Parity)Enum.Parse(typeof(Parity), this.comboBox4.Text);
                    serialPort1.StopBits = (StopBits)Enum.Parse(typeof(StopBits), this.comboBox5.Text);
                    serialPort1.Open();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("无法打开串口：" + ex.Message);
                    this.button1.Text = "打开串口";
                    PlotOpened = false;
                }
            }
            else{//关闭串口
                this.button1.Text = "打开串口";
                PlotOpened = false;

            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        protected override void WndProc(ref Message m)
        {
            const int WM_DEVICECHANGE = 0x0219; // Windows定义的设备变更消息代码

            // 如果收到了设备变更的消息
            if (m.Msg == WM_DEVICECHANGE){
                string oldComName = comboBox1.Text;
                this.comboBox1.Items.Clear();
                this.comboBox1.Items.AddRange(SerialPort.GetPortNames());
                // 检查当前选择的串口是否仍然存在
                if (this.comboBox1.Items.Contains(oldComName)){
                    // 如果还在，就把它选上（恢复状态）
                    this.comboBox1.Text = oldComName;
                }
            }
            // 继续执行原本的消息处理（必须保留这一行，否则窗口会卡死）
            base.WndProc(ref m);
        }
    }
}
