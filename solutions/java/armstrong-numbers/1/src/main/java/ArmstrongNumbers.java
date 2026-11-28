class ArmstrongNumbers {

    boolean isArmstrongNumber(int numberToCheck) {

        if (numberToCheck < 0) return false;

        char[] digits = Integer.toString(numberToCheck).toCharArray();

        int sum = 0;

        for(char c : digits){
            sum = (int) (sum + Math.pow(Character.getNumericValue(c), digits.length));
        }

        return numberToCheck == sum;
    }

}
