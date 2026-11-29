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

        if (value > 1_000_000_000) {
            return String.format("%d %s", value / 1_000_000_000, "gigaohms");
        }
        if (value > 1_000_000) {
            return String.format("%d %s", value / 1_000_000, "megaohms");
        }
        if (value > 1_000) {
            return String.format("%d %s", value / 1_000, "kiloohms");
        }
        return String.format("%d %s", value, "ohms");
    }
}
