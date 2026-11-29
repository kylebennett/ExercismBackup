import java.util.Arrays;

class ResistorColorDuo {

    String[] resistorColors = {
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
    };

    int colorCode(String color) {
        return Arrays.stream(resistorColors).toList().indexOf(color);
    }

    int value(String[] colors) {
        return (colorCode(colors[0]) * 10) + colorCode(colors[1]);
    }
}
