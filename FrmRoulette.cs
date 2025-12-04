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
            if (ctrl is Button && int.TryParse((ctrl as Button).Text, out int _))
            {
                (ctrl as Button).Click += BidButtonClick;
            }
        }

        lblSelectedBid.TextChanged += LblSelectedBidTextChanged;

        btnSetBid.Click += BtnSetBidClick;
    }

    private void BtnSetBidClick(object? sender, EventArgs e)
    {
        if (int.TryParse(lblSelectedBid.Text, out int _))
        {
            currentBids.Add(new()
            {
                RouletteNumber = Wheel.SingleOrDefault(rn => rn.Number == int.Parse(lblSelectedBid.Text)),
                WinMultiplier = 36f,
                BidCredit = (int)nudCurrentBid.Value,
            });
        }

        Bid clb = currentBids.Last();
        rtbCurrentBids.Text += $"{clb.RouletteNumber.Color} {clb.RouletteNumber.Number} {clb.BidCredit} (x{clb.WinMultiplier:0})";

        lblSelectedBid.ForeColor = Color.DarkGray;
        lblSelectedBid.BackColor = Color.White;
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
