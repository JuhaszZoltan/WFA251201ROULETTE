using System.Globalization;

namespace WFA251201ROULETTE;

public class RouletteNumber
{
    public int Number { get; set; }
    public string Color { get; set; }
    public bool IsEven => Number % 2 == 0 && Number != 0;
    public bool IsOdd => Number % 2 == 1 && Number != 0;
    public bool IsLow => Number <= 18 && Number != 0;
    public bool IsHigh => Number >= 19 && Number != 0;
    public bool IsBlack => Color == "Black";
    public bool IsRed => Color == "Red";
    public bool InFirst12 => Number > 0 && Number <= 12;
    public bool InSecond12 => Number != 0 && Number <= 24 && Number >= 13;
    public bool InThird12 => Number != 0 && Number <= 36 && Number >= 25;
    public bool InFirst2To1 => Number % 3 == 1;
    public bool InSecond2To1 => Number % 3 == 2;
    public bool InThird2To1 => Number % 3 == 0 && Number != 0;
    public bool IsZero => Number == 0;
}
