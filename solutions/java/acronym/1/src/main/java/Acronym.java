class Acronym {

    private String acronym;

    Acronym(String phrase) {
        StringBuilder builder = new StringBuilder();

        phrase = phrase.replace("-", " ");
        phrase = phrase.replace("_", "");

        String[] split = phrase.split(" ");

        for(String word : split){
            if(!word.isEmpty()) builder.append(word.trim().toUpperCase().charAt(0));
        }
        this.acronym = builder.toString();
    }

    String get() {
        return this.acronym;
    }

}
