using PhoneBookApp.Services;
using PhoneBookApp.Views;

namespace PhoneBookApp;

public class App {
    private readonly Dictionary<string, IView> _views = new();
    private IView _currentView;
    
    public PhoneBookService PhoneBookService { get; } = new();

    public void RegisterView(IView view) {
        _views[view.Name] = view;
    }
    public void RegisterViews(params IView[] views) {
        foreach (var view in views) {
            _views[view.Name] = view;
        }
    }
    
    public void Navigate(string viewName) {
        if (_views.TryGetValue(viewName, out var view))
            _currentView = view;
        else 
            Console.WriteLine($"View {viewName} not found");
    }

    public void Run(string startView) {
        _currentView = _views[startView];
        while (_currentView is not null) {
            Console.Clear();
            _currentView.Render(this);
        }
    }

    public void Exit() {
        _currentView = null;
    }
}
