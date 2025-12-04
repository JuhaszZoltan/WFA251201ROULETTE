namespace WFA251201ROULETTE;

public partial class FrmRoulette : Form
{
    #region Roulette Wheel
    private static List<RouletteNumber> Wheel = [
        new() { Number = 0, Color = "Green"},
        new() { Number = 1, Color = "Red"},
        new() { Number = 2, Color = "Black"},
        new() { Number = 3, Color = "Red"},
        new() { Number = 4, Color = "Black"},
        new() { Number = 5, Color = "Red"},
        new() { Number = 6, Color = "Black"},
        new() { Number = 7, Color = "Red"},
        new() { Number = 8, Color = "Black"},
        new() { Number = 9, Color = "Red"},
        new() { Number = 10, Color = "Black"},
        new() { Number = 11, Color = "Black"},
        new() { Number = 12, Color = "Red"},
        new() { Number = 13, Color = "Black"},
        new() { Number = 14, Color = "Red"},
        new() { Number = 15, Color = "Black"},
        new() { Number = 16, Color = "Red"},
        new() { Number = 17, Color = "Black"},
        new() { Number = 18, Color = "Red"},
        new() { Number = 19, Color = "Red"},
        new() { Number = 20, Color = "Black"},
        new() { Number = 21, Color = "Red"},
        new() { Number = 22, Color = "Black"},
        new() { Number = 23, Color = "Red"},
        new() { Number = 24, Color = "Black"},
        new() { Number = 25, Color = "Red"},
        new() { Number = 26, Color = "Black"},
        new() { Number = 27, Color = "Red"},
        new() { Number = 28, Color = "Black"},
        new() { Number = 29, Color = "Black"},
        new() { Number = 30, Color = "Red"},
        new() { Number = 31, Color = "Black"},
        new() { Number = 32, Color = "Red"},
        new() { Number = 33, Color = "Black"},
        new() { Number = 34, Color = "Red"},
        new() { Number = 35, Color = "Black"},
        new() { Number = 36, Color = "Red"}];
    #endregion

    List<Bid> currentBids = [];

    public FrmRoulette()
    {
        InitializeComponent();

        foreach (var ctrl in tlpBidGrid.Controls)
        {
            if (ctrl is Button) (ctrl as Button).Click += BidButtonClick;
        }

        lblSelectedBid.TextChanged += LblSelectedBidTextChanged;

        btnSetBid.Click += BtnSetBidClick;
    }

    private void BtnSetBidClick(object? sender, EventArgs e)
    {
        string labelColor = "GREEN";
        if (lblSelectedBid.BackColor == Color.Black) labelColor = "BLACK";
        if (lblSelectedBid.BackColor == Color.Red) labelColor = "RED";

        if (int.TryParse(lblSelectedBid.Text, out int _))
        {



            currentBids.Add(new()
            {
                RouletteNumber = Wheel.SingleOrDefault(rn => rn.Number == int.Parse(lblSelectedBid.Text)),
                BidLabel = $"{labelColor} {lblSelectedBid.Text} ->>> [{(int)nudCurrentBid.Value} HUF] (x36)",
                WinMultiplier = 36f,
                BidCredit = (int)nudCurrentBid.Value,
            });

        }
        else if (int.TryParse($"{lblSelectedBid.Text[0]}", out int _))
        {
            currentBids.Add(new()
            {
                RouletteNumber = null,
                BidLabel = $"{lblSelectedBid.Text} ->>> [{(int)nudCurrentBid.Value} HUF] (x3)",
                WinMultiplier = 3,
                BidCredit = (int)nudCurrentBid.Value,
            });
        }
        else
        {
            currentBids.Add(new()
            {
                RouletteNumber = null,
                BidLabel = $"{lblSelectedBid.Text} ->>> [{(int)nudCurrentBid.Value} HUF] (x2)",
                WinMultiplier = 2,
                BidCredit = (int)nudCurrentBid.Value,
            });
        }

        rtbCurrentBids.Text += $"{currentBids[^1].BidLabel}\n";

        lblSelectedBid.ForeColor = Color.DarkGray;
        lblSelectedBid.BackColor = Color.White;
        nudCurrentBid.Value = 150;
        lblSelectedBid.Text = "no selection";
    }

    private void LblSelectedBidTextChanged(object? sender, EventArgs e)
    {
        btnSetBid.Enabled = lblSelectedBid.Text != "no selection";
        nudCurrentBid.Enabled = lblSelectedBid.Text != "no selection";
    }

    private void BidButtonClick(object? sender, EventArgs e)
    {
        Button selectedBidButton = sender as Button;

        lblSelectedBid.BackColor = selectedBidButton.BackColor;
        lblSelectedBid.ForeColor = selectedBidButton.ForeColor;
        lblSelectedBid.Text = selectedBidButton.Text;
    }
}
