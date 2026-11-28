using System;

static class Badge
{
    public static string Print(int? id, string name, string? department)
    {
        var isNewEmployee = id == null;
        var isOwner = department == null;
        
        var badge = "";

        if (!isNewEmployee) badge += $"[{id}] - ";
        badge += name;
        badge += isOwner ? " - OWNER" : $" - {department.ToUpper()}";
        
        return badge;
    }
}
