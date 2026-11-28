class CalculatorConundrum {
    public String calculate(int operand1, int operand2, String operation) {

        if(operation == null) throw new IllegalArgumentException("Operation cannot be null");
        if(operation.equals("")) throw new IllegalArgumentException("Operation cannot be empty");

        String result = "";

        try{
        switch(operation) {
            case "+": 
                result = String.format("%d + %d = %d", operand1, operand2, operand1 + operand2);
                break;
            case "*":
                result = String.format("%d * %d = %d", operand1, operand2, operand1 * operand2);
                break;
            case "/":
                result = String.format("%d / %d = %d", operand1, operand2, operand1 / operand2);
                break;
            default: 
                throw new IllegalOperationException("Operation '" + operation + "' does not exist");
        }
        } catch(ArithmeticException ae){
            throw new IllegalOperationException("Division by zero is not allowed", ae);
        }

        return result;
    }
}
