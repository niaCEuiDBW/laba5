namespace laba5
{
    public partial class Form1 : Form
    {
        int[] M; 
        int N;   
        public Form1()
        {
            InitializeComponent();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                N = Convert.ToInt32(textBox1.Text); 
                M = new int[N];                    
                listBox1.Items.Clear();           
                Random r = new Random();       

                for (int i = 0; i < N; i++)
                {
                    M[i] = r.Next(-50, 50);      
                    listBox1.Items.Add($"[{i}]: {M[i]}"); 
                }
            }
            catch
            {
                MessageBox.Show("Введите корректный размер массива!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (M == null)
            {
                MessageBox.Show("Сначала заполните массив!");
                return;
            }

          
            if (radioButton1.Checked)
            {
                int sumNeg = 0;
                for (int i = 0; i < N; i++)
                {
                    if (M[i] < 0) sumNeg += M[i];
                }
              
                label1.Text = "Результат: " + sumNeg.ToString();
            }

          
            else if (radioButton2.Checked)
            {
                int min = M[0];
                int minIndex = 0;
                for (int i = 1; i < N; i++)
                {
                    if (M[i] < min) { min = M[i]; minIndex = i; }
                }
              
                label1.Text = $"Min: {min} (Индекс: {minIndex})";
            }

         
            else if (radioButton3.Checked)
            {
                double totalSum = 0;
                for (int i = 0; i < N; i++) totalSum += M[i];
                double average = totalSum / N;

                int count = 0;
                for (int i = 0; i < N; i++)
                {
                    if (M[i] < average) count++;
                }
             
                label1.Text = $"Среднее: {average:F2}, Кол-во меньше: {count}";
            }
        }


    }
}
