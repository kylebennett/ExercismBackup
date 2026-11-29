public class Hamming {

    private final int hamming;

    public Hamming(String leftStrand, String rightStrand) {
        if(leftStrand.length() != rightStrand.length()){
            throw new IllegalArgumentException("strands must be of equal length");
        }else{
            int hamming = 0;

            for(int i = 0; i < leftStrand.length(); i++){
                if(leftStrand.charAt(i) != rightStrand.charAt(i)) hamming += 1;
            }

            this.hamming = hamming;
        }
    }

    public int getHammingDistance() {
        return hamming;
    }
}
