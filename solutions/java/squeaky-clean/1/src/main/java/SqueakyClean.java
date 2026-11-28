class SqueakyClean {
    static String clean(String identifier) {
        
        char[] asArray = identifier.toCharArray();
        StringBuilder cleaned = new StringBuilder();
        
        for(int i = 0; i < asArray.length; i++){
            char ch = asArray[i];
            
            if(Character.isWhitespace(ch)){
                cleaned.append('_');
            }else if(ch == '-'){
                char nextChar = asArray[i +1];
                cleaned.append(Character.toUpperCase(nextChar));
                i++;
            }else if(Character.isDigit(ch)){
                switch(ch){
                    case('0'):
                            cleaned.append('o');
                            break;
                    case('1'):
                            cleaned.append('l');
                            break;
                    case('3'):
                            cleaned.append('e');
                            break;
                    case('4'):
                            cleaned.append('a');
                            break;
                    case('7'):
                            cleaned.append('t');
                            break;
                }
            }else if(Character.isLetter(ch)){
                cleaned.append(ch);
            }
        }

        return cleaned.toString();
    }
}
