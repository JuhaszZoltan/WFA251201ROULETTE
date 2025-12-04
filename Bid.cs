namespace WFA251201ROULETTE;

internal class Bid
{
    public RouletteNumber? RouletteNumber { get; set; } = null;
    public string? BidLabel { get; set; }
    public float WinMultiplier { get; set; }
    public int BidCredit { get; set; }
}
