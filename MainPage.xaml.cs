namespace MauiApp2;

public partial class MainPage : ContentPage
{
    private readonly Database _db;

    public MainPage()
    {
        InitializeComponent();
        _db = new Database();
        LoadParts(_db.GetParts());
    }

    private void LoadParts(List<Part> parts)
    {
        PartsList.ItemsSource = parts;
    }

    private void OnSearch(object? sender, EventArgs e)
    {
        LoadParts(_db.SearchParts(SearchBox.Text));
    }

    private void OnSearchLive(object? sender, EventArgs e)
    {
        LoadParts(_db.SearchParts(SearchBox.Text));
    }

    private void OnReset(object? sender, EventArgs e)
    {
        SearchBox.Text = "";
        LoadParts(_db.GetParts());
    }
}
