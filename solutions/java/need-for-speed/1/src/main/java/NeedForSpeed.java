class NeedForSpeed {

    public int speed;
    public int batteryDrain;
    private int batteryLevel = 100;
    private int distanceDriven = 0;
    
    NeedForSpeed(int speed, int batteryDrain) {
        this.speed = speed;
        this.batteryDrain = batteryDrain;
    }

    public boolean batteryDrained() {
        return this.batteryLevel < this.batteryDrain;
    }

    public int distanceDriven() {
        return this.distanceDriven;
    }

    public void drive() {
        if(!this.batteryDrained()){
            this.distanceDriven += this.speed;
            this.batteryLevel -= this.batteryDrain;
        }
    }

    public static NeedForSpeed nitro() {
        return new NeedForSpeed(50, 4);
    }
}

class RaceTrack {
    private int distance;
    
    RaceTrack(int distance) {
        this.distance = distance;
    }

    public boolean canFinishRace(NeedForSpeed car) {

        int fullBatteryDrain = (100 / car.batteryDrain);
        int totalDistance = fullBatteryDrain * car.speed;
        
        return totalDistance >= this.distance;
    }
}
