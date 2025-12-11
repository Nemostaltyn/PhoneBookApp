using System.Security.Cryptography;
using PhoneBookApp;
using PhoneBookApp.Views;

App app = new App();

app.RegisterViews(new MainView(), 
    new AddContactView(),
    new DeleteContactView(),
    new UpdateContactView());

app.Run("MainMenu");



