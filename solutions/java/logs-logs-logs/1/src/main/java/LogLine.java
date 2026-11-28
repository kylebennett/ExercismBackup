public class LogLine {

    private String level;
    private String message;
    
    public LogLine(String logLine) {
        this.level = logLine.substring(1, logLine.indexOf(']'));
        this.message = logLine.substring(logLine.indexOf(" ")).trim();
    }

    public LogLevel getLogLevel() {
        switch(this.level){
            case "TRC":
                return LogLevel.TRACE;
            case "DBG":
                return LogLevel.DEBUG;
            case "INF":
                return LogLevel.INFO;
            case "WRN":
                return LogLevel.WARNING;
            case "ERR":
                return LogLevel.ERROR;
            case "FTL":
                return LogLevel.FATAL;
            default:
                return LogLevel.UNKNOWN;
        }
    }

    public String getOutputForShortLog() {
        return this.getLogLevel().getShortVal() + ":" + this.message;
    }
}
