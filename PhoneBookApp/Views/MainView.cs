using System.Runtime.Serialization;
using PhoneBookApp.Model;
using Spectre.Console;
using Spectre.Console.Rendering;
using Contact = PhoneBookApp.Model.Contact;

namespace PhoneBookApp.Views;

public class MainView : IView {

    public string Name { get; } = "MainMenu";
    public void Render(App app) {
        Table table = new();
        List<Contact> contacts = app.PhoneBookService.GetAllContacts();
        table.AddColumns("Id","Name", "Phone", "Email");

        
        bool validated = true;
        for (int i = 0; i < contacts.Count; i++) {
            table.AddRow((i + 1).ToString(), contacts[i].Name, contacts[i].Phone, contacts[i].Email);
        }
        AnsiConsole.Write(table);
        while (validated) {
            char choice = Console.ReadKey().KeyChar;
            if (choice < contacts.Count - 1) app.Navigate("UpdateContact");
            switch (choice) {
                case 'a': app.Navigate("AddContact");
                    break;
                case 'd': app.Navigate("DeleteContact");
                    break;
                default: validated = false; 
                    break;
            }
        }
    }
}
