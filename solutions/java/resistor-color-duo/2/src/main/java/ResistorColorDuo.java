import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

class ResistorColorDuo {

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

    int value(String[] colors) {
        return (resistorColors.indexOf(colors[0]) * 10) + resistorColors.indexOf(colors[1]);
    }
}
