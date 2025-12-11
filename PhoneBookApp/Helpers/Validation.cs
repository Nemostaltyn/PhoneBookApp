using System.Text.RegularExpressions;

namespace PhoneBookApp.Helpers;

public static class Validation {
    public static bool IsValidEmail(string email) {
        return Regex.IsMatch(email,
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.IgnoreCase);
    }
    public static bool IsValidPhone(string phone) {
        return Regex.IsMatch(phone,
            @"^\+?[\d\s\-()]{7,20}$"); // Accepts +1-123-456-7890 or (123) 456-7890 etc.
    }
}
