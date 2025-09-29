namespace CoinFlip
{
    public partial class Form_coinFlip : Form
    {
        Coin[] coins = new Coin[5];
        public Form_coinFlip()
        {
            InitializeComponent();
        }

        private void btn_FlipCoins_Click(object sender, EventArgs e)
        {
            Random r = new Random();
            lbl_coinFace.Text = "";

            //lbl_coinFace.Text = coins[0].isHeads + "," + coins[1].isHeads + ", " + coins[2].isHeads + ", " + coins[3].isHeads + ", " + coins[4].isHeads;

            for ( int i = 0; i < coins.Length; i++)
            {
                lbl_coinFace.Text += coins[i].isHeads + ", ";
                coins[i].flipCoin(r);
            }


            //if(coins[0].isHeads == true)
            //{
            //    pictureBox1.Image = Properties.Resources.quarterhead;
            //}
            //else
            //{
            //    pictureBox1.Image = Properties.Resources.quartertail;
            //}

            pictureBox1.Image = coins[0].isHeads == true ? Properties.Resources.quarterhead : Properties.Resources.quartertail;
            pictureBox2.Image = coins[1].isHeads == true ? Properties.Resources.quarterhead : Properties.Resources.quartertail;
            pictureBox3.Image = coins[2].isHeads == true ? Properties.Resources.quarterhead : Properties.Resources.quartertail;
            pictureBox4.Image = coins[3].isHeads == true ? Properties.Resources.quarterhead : Properties.Resources.quartertail;
            pictureBox5.Image = coins[4].isHeads == true ? Properties.Resources.quarterhead : Properties.Resources.quartertail;



        }

        private void Form_coinFlip_Load(object sender, EventArgs e)
        {
            //coins[0] = new Coin(true);
            //coins[1] = new Coin(true);
            //coins[2] = new Coin(true);
            //coins[3] = new Coin(true);
            //coins[4] = new Coin(true);

            for (int i = 0; i < coins.Length; i++)
            {
                coins[i] = new Coin(true);
            }

        }

        private void lbl_coinFace_Click(object sender, EventArgs e)
        {

        }
    }
}
