namespace PhoneBookApp.Views;

public interface IView {
    string Name { get; }
    void Render(App app);
}
