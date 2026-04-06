namespace lab4
{
    public partial class Form1 : Form
    {
        List<Drinks> drinksList = new List<Drinks>();
        public Form1()
        {
            InitializeComponent();
            ShowInfo();
            ShowQueue();
        }

        private void btnRefill_Click(object sender, EventArgs e)
        {
            this.drinksList.Clear();
            var rnd = new Random();
            for (var i = 0; i < 10; i++)
            {
                switch (rnd.Next() % 3)
                {
                    case 0:
                        this.drinksList.Add(Juice.Generate());
                        break;
                    case 1:
                        this.drinksList.Add(Soda.Generate());
                        break;
                    case 2:
                        this.drinksList.Add(Alcohol.Generate());
                        break;
                }
            }
            ShowInfo();
            ShowQueue();

        }

        private void ShowInfo()
        {
            int juiceCount = 0;
            int sodaCount = 0;
            int alcoholCount = 0;

            foreach (var drink in this.drinksList)
            {
                if (drink is Juice)
                {
                    juiceCount += 1;
                }
                else if (drink is Soda)
                {
                    sodaCount += 1;
                }
                else if (drink is Alcohol)
                {
                    alcoholCount += 1;
                }
            }
            txtInfo.Text = "Сок\tГаз\tАлко";
            txtInfo.Text += "\n";
            txtInfo.Text += String.Format("{0}\t{1}\t{2}", juiceCount, sodaCount, alcoholCount);
        }

        private void btnGet_Click(object sender, EventArgs e)
        {
            if (this.drinksList.Count == 0)
            {
                txtOut.Text = "Пусто Q_Q";
                return;
            }

            var drink = this.drinksList[0];

            this.drinksList.RemoveAt(0);
            txtOut.Text = drink.GetInfo();

            ShowInfo();
            ShowQueue();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void ShowQueue()
        {
            txtQueue.Text = "";
            if (this.drinksList.Count == 0)
            {
                txtQueue.Text = "Очередь пустая";
                return;
            }

            for (int i = 0; i < this.drinksList.Count; i++)
            {
                txtQueue.Text += (i + 1) + ". " +this.drinksList[i].GetInfo()+ "\n";
            }

            
        }
    }

}