namespace inf_04_kostki
{
    public partial class MainPage : ContentPage
    {
        int k1;
        int k2;
        int k3;
        int k4;
        int k5;
        int score;
        int total;
        Random r;
        public MainPage()
        {
            r = new Random();
            InitializeComponent();
        }
        private void throwDice(object sender, EventArgs e)
        {
            Random r = new Random();
            int randomNumber1 = r.Next(1, 7);
            int randomNumber2 = r.Next(1, 7);
            int randomNumber3 = r.Next(1, 7);
            int randomNumber4 = r.Next(1, 7);
            int randomNumber5 = r.Next(1, 7);
            Dice1.Source = "k" + randomNumber1 + ".jpg";
            Dice2.Source = "k" + randomNumber2 + ".jpg";
            Dice3.Source = "k" + randomNumber3 + ".jpg";
            Dice4.Source = "k" + randomNumber4 + ".jpg";
            Dice5.Source = "k" + randomNumber5 + ".jpg";
            if (randomNumber1 == randomNumber2 || randomNumber1 == randomNumber3 || randomNumber1 == randomNumber4 || randomNumber1 == randomNumber5)
                score += randomNumber1;
            if (randomNumber2 == randomNumber1 || randomNumber2 == randomNumber3 || randomNumber2 == randomNumber4 || randomNumber2 == randomNumber5)
                score += randomNumber2;
            if (randomNumber3 == randomNumber1 || randomNumber3 == randomNumber2 || randomNumber3 == randomNumber4 || randomNumber3 == randomNumber5)
                score += randomNumber3;
            if (randomNumber4 == randomNumber1 || randomNumber4 == randomNumber2 || randomNumber4 == randomNumber3 || randomNumber4 == randomNumber5)
                score += randomNumber4;
            if (randomNumber5 == randomNumber1 || randomNumber5 == randomNumber2 || randomNumber5 == randomNumber3 || randomNumber5 == randomNumber4)
                score += randomNumber5;
            scoreLabel.Text = "Wynik tego losowania: " + score;
            total += score;
            score = 0;
            totalLabel.Text = "Wynik gry: " + total;

        }
        private void resetScore(object sender, EventArgs e)
        {
            score = 0;
            total = 0;
            scoreLabel.Text = "Wynik tego losowania: " + score;
            totalLabel.Text = "Wynik gry: " + total;
            Dice1.Source = "question.jpg";
            Dice2.Source = "question.jpg";
            Dice3.Source = "question.jpg";
            Dice4.Source = "question.jpg";
            Dice5.Source = "question.jpg";
        }
    }
}
