class Darts {
    int score(double xOfDart, double yOfDart) {

        double radius = Math.sqrt(Math.pow(xOfDart, 2) + Math.pow(yOfDart, 2));

        if (radius <= 1) return 10; // Inner Circle
        if (radius <= 5) return 5;  // Middle Circle
        if (radius <= 10) return 1; // Outer Circle

        return 0;  // Missed
    }
}
