using ByteWatch.App.ViewModels;

namespace ByteWatch.App.Views.Movies;

public partial class MoviesPage : ContentPage
{
    public MoviesPage()
    {
        InitializeComponent();
        BindingContext = new MovieViewModel();
    }
}