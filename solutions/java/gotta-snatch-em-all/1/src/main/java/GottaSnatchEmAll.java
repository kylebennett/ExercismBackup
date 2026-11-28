import java.util.List;
import java.util.Set;
import java.util.HashSet;

class GottaSnatchEmAll {

    static Set<String> newCollection(List<String> cards) {
        return new HashSet<String>(cards);
    }

    static boolean addCard(String card, Set<String> collection) {
        return collection.add(card);
    }

    static boolean canTrade(Set<String> myCollection, Set<String> theirCollection) {
        if(myCollection.isEmpty() || theirCollection.isEmpty()) return false;

        Set<String> mineOnly = new HashSet<>(myCollection);
        Set<String> theirsOnly = new HashSet<>(theirCollection);
        mineOnly.removeAll(theirCollection);
        theirsOnly.removeAll(myCollection);

        return !mineOnly.isEmpty() && !theirsOnly.isEmpty();
    }

    static Set<String> commonCards(List<Set<String>> collections) {
        Set<String> commonCards = new HashSet<>(collections.get(0));

        for(Set<String> set : collections){
            commonCards.retainAll(set);
        }
        return commonCards;
    }

    static Set<String> allCards(List<Set<String>> collections) {
        Set<String> allCards = new HashSet<>(collections.get(0));

        for(Set<String> set : collections){
            allCards.addAll(set);
        }
        return allCards;
    }
}
