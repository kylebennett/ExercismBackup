class Lasagna
{
    int expectedMinutesInOven = 40;
    
    public int ExpectedMinutesInOven() => expectedMinutesInOven;
    
    public int RemainingMinutesInOven(int elapsedMinutesInOven) => expectedMinutesInOven - elapsedMinutesInOven;

    public int PreparationTimeInMinutes(int layers) => layers * 2;

    public int ElapsedTimeInMinutes(int layers, int elapsedMinutesInOven) => PreparationTimeInMinutes(layers) + elapsedMinutesInOven;
}
