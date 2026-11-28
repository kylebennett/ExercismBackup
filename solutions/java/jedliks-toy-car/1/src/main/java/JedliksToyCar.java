public class JedliksToyCar {

    private int distanceDriven = 0;
    private int battery = 100;
    
    public static JedliksToyCar buy() {
        return new JedliksToyCar();
    }

    public String distanceDisplay() {
        return String.format("Driven %d meters", distanceDriven);
    }

    public String batteryDisplay() {
        return battery > 0 ? String.format("Battery at %d%%", battery) : "Battery empty";
    }

    public void drive() {
        if(battery > 0){
            this.distanceDriven += 20;
            this.battery -= 1;
        }
    }
}
