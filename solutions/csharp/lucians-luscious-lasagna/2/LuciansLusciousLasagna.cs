class Lasagna
{
    int expectedMinutesInOven = 40;
    
    public int ExpectedMinutesInOven() => expectedMinutesInOven;
    
    public int RemainingMinutesInOven(int elapsedMinutesInOven)
    {
        return expectedMinutesInOven - elapsedMinutesInOven;
    }

    public int PreparationTimeInMinutes(int layers)
    {
        return layers * 2;
    }

    public int ElapsedTimeInMinutes(int layers, int elapsedMinutesInOven)
    {
        return PreparationTimeInMinutes(layers) + elapsedMinutesInOven;
    }
}
