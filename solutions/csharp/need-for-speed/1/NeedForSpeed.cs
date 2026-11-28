using System;

class RemoteControlCar(int speed, int batteryDrain)
{
    private int _battery = 100;
    private int _distanceDriven;

    public bool BatteryDrained() => _battery < batteryDrain;

    public int DistanceDriven() => _distanceDriven;
    public void Drive()
    {
        if (BatteryDrained()) return;
        _distanceDriven += speed;
        _battery -= batteryDrain;
    }

    public static RemoteControlCar Nitro() => new(50, 4);
}

class RaceTrack(int distance)
{
    public bool TryFinishTrack(RemoteControlCar car)
    {
        while (!car.BatteryDrained())
        {
            car.Drive();
        }
        return car.DistanceDriven() >= distance;
    }
}
