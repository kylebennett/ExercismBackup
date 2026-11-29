public class PangramChecker {

    public boolean isPangram(String input) {
        String str = input.toLowerCase();

        for(char ch = 'a'; ch <= 'z'; ch++){
            if(!str.contains(String.valueOf(ch))) return false;
        }

        return true;
    }
}
