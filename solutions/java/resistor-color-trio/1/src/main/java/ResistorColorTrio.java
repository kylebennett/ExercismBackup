import java.util.List;

class ResistorColorTrio {

    List<String> resistorColors = List.of(
            "black",
            "brown",
            "red",
            "orange",
            "yellow",
            "green",
            "blue",
            "violet",
            "grey",
            "white"
    );


    String label(String[] colors) {
        long value = (long) (((resistorColors.indexOf(colors[0]) * 10L) + resistorColors.indexOf(colors[1])) * Math.pow(10, resistorColors.indexOf(colors[2])));

        String prefix = "";

        if(value / 1000 > 0){
            value /= 1000;
            prefix = "kilo";
        }

        if(value / 1000 > 0){
            value /= 1000;
            prefix = "mega";
        }

        if(value / 1000 > 0){
            value /= 1000;
            prefix = "giga";
        }

        return value + " " + prefix + "ohms";
    }
}
