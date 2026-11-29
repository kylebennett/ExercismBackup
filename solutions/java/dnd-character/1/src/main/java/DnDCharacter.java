import java.util.Comparator;
import java.util.List;
import java.util.Random;

class DnDCharacter {

    private final Random random = new Random();

    private final int strength = ability(rollDice());
    private final int dexterity = ability(rollDice());
    private final int constitution = ability(rollDice());
    private final int intelligence = ability(rollDice());
    private final int wisdom = ability(rollDice());
    private final int charisma = ability(rollDice());

    int ability(List<Integer> scores) {
        return scores.stream().sorted(Comparator.reverseOrder()).limit(3).reduce(0, Integer::sum);
    }

    List<Integer> rollDice() {
        return random.ints(1,7).limit(4).boxed().toList();
    }

    int modifier(int input) {
        return (int) Math.floor((double) (input - 10) /2);
    }

    int getStrength() {
        return this.strength;
    }

    int getDexterity() {
        return this.dexterity;
    }

    int getConstitution() {
        return this.constitution;
    }

    int getIntelligence() {
        return this.intelligence;
    }

    int getWisdom() {
        return this.wisdom;
    }

    int getCharisma() {
        return this.charisma;
    }

    int getHitpoints() {
        return 10 + modifier(constitution);
    }
}
