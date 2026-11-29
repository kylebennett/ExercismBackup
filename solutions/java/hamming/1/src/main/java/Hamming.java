public class Hamming {

    private final String leftStrand;
    private final String rightStrand;

    public Hamming(String leftStrand, String rightStrand) {
        if(leftStrand.length() != rightStrand.length()){
            throw new IllegalArgumentException("strands must be of equal length");
        }else{
            this.leftStrand = leftStrand;
            this.rightStrand = rightStrand;
        }
    }

    public int getHammingDistance() {
        int hamming = 0;

        for(int i = 0; i < leftStrand.length(); i++){
            if(leftStrand.charAt(i) != rightStrand.charAt(i)) hamming += 1;
        }

        return hamming;
    }
}
