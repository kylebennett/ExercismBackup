public class CarsAssemble {

    private final int PRODUCTION_RATE = 221;
    
    public double productionRatePerHour(int speed) {
        double baseRate =  PRODUCTION_RATE * speed;
        
        if(speed <= 4){
            return baseRate;
        } else if(speed <= 8){
            return baseRate * 0.9;
        } else if(speed == 9){
            return baseRate * 0.8;
        } else {
            return  baseRate * 0.77;
        }
    }

    public int workingItemsPerMinute(int speed) {
        double productionRate = this.productionRatePerHour(speed);
        return (int) (productionRate / 60);
    }
}
