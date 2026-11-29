class RnaTranscription {

    String transcribe(String dnaStrand) {
        StringBuilder rna = new StringBuilder();

        for(char c : dnaStrand.toCharArray()){
            switch(c){
                case 'G' -> rna.append('C');
                case 'C' -> rna.append('G');
                case 'T' -> rna.append('A');
                case 'A' -> rna.append('U');
            }
        }

        return rna.toString();
    }

}
