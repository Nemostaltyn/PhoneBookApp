using PhoneBookApp.Model;

namespace PhoneBookApp.Services;

public class PhoneBookService {
    public List<Contact> GetAllContacts() {
        using var context = new PhoneBookContext();
        return context.Contacts.ToList();
    }
    public void AddContact(Contact contact) {
        using var context = new PhoneBookContext();
        context.Contacts.Add(contact);
        context.SaveChanges();
    }
    public void DeleteContact(Contact contact) {
        using var context = new PhoneBookContext();
        context.Contacts.Remove(contact);
        context.SaveChanges();
    }
    public void UpdateContact(Contact contact) {
        using var context = new PhoneBookContext();
        context.Contacts.Update(contact);
        context.SaveChanges();
    }
    
    
}
