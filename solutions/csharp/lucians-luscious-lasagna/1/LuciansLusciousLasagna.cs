class Lasagna
{
    int expectedMinutesInOven = 40;
    
    public int ExpectedMinutesInOven()
    {
        return expectedMinutesInOven;
    }
    // TODO: define the 'RemainingMinutesInOven()' method
    public int RemainingMinutesInOven(int elapsedMinutesInOven)
    {
        return expectedMinutesInOven - elapsedMinutesInOven;
    }

    // TODO: define the 'PreparationTimeInMinutes()' method
    public int PreparationTimeInMinutes(int layers)
    {
        return layers * 2;
    }

    // TODO: define the 'ElapsedTimeInMinutes()' method
    public int ElapsedTimeInMinutes(int layers, int elapsedMinutesInOven)
    {
        return PreparationTimeInMinutes(layers) + elapsedMinutesInOven;
    }
}
