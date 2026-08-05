namespace Race;

public static class GameConstants
{
    public const int InitialCarSpeed = 2;
    public static readonly int[] TowardCarSpeeds =  { 4, 2, 3 };
    public const int RestartCost = 15;
    public static readonly int[] CoinGenerationBoundsX = { 120, 240, 300 };
    public const int MinSpeed = 0;
    public const int MaxSpeed = 21;
    public const int SideStep = 9;
}