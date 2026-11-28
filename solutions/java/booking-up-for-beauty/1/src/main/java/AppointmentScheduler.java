import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

class AppointmentScheduler {
    public LocalDateTime schedule(String appointmentDateDescription) {
        DateTimeFormatter parser = DateTimeFormatter.ofPattern("MM/dd/yyyy HH:mm:ss");
        return LocalDateTime.parse(appointmentDateDescription, parser);
    }

    public boolean hasPassed(LocalDateTime appointmentDate) {
        return appointmentDate.isBefore(LocalDateTime.now());
    }

    public boolean isAfternoonAppointment(LocalDateTime appointmentDate) {
        int hour = appointmentDate.getHour();
        return hour >= 12 && hour < 18;
    }

    public String getDescription(LocalDateTime appointmentDate) {

        DateTimeFormatter datePrinter = DateTimeFormatter.ofPattern("EEEE, MMMM d, YYYY,");
        DateTimeFormatter timePrinter = DateTimeFormatter.ofPattern("h:mm a.");
        
        return "You have an appointment on " + 
            datePrinter.format(appointmentDate) + 
            " at " + 
            timePrinter.format(appointmentDate);
    }

    public LocalDate getAnniversaryDate() {
        int currentYear = LocalDateTime.now().getYear();
        return LocalDate.of(currentYear, 9, 15);
    }
}
