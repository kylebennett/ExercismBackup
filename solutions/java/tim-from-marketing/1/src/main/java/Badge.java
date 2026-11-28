class Badge {
    public String print(Integer id, String name, String department) {

        String badgeId = id != null ? "[" + id + "] - " : "";
        String badgeDepartment = department != null ? department.toUpperCase() : "OWNER";
        
        return badgeId + name + " - " + badgeDepartment;
    }
}
