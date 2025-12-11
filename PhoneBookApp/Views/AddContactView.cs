using PhoneBookApp.Helpers;
using PhoneBookApp.Model;
using Spectre.Console;

namespace PhoneBookApp.Views;

public class AddContactView : IView {

    public string Name { get; } = "AddContact";
    public void Render(App app) {
        Contact newContact = new();
        newContact.Name = AnsiConsole.Prompt<string>(new TextPrompt<string>("Enter contact name"));
        newContact.Phone = AnsiConsole.Prompt<string>(new TextPrompt<string>("Enter contact phone")
            .Validate(Validation.IsValidPhone));
        newContact.Email = AnsiConsole.Prompt<string>(new TextPrompt<string>("Enter email")
            .Validate(Validation.IsValidEmail));
        app.PhoneBookService.AddContact(newContact);
        app.Navigate("MainMenu");
    }
}
