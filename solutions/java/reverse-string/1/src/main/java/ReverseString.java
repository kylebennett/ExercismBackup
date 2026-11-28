class ReverseString {

    String reverse(String inputString) {
        char[] charArr = inputString.toCharArray();

        int left = 0;
        int right = charArr.length - 1;

        while(left < right){

            char tmp = charArr[left];
            charArr[left] = charArr[right];
            charArr[right] = tmp;

            left++;
            right--;
        }

        return String.copyValueOf(charArr);
    }
  
}
