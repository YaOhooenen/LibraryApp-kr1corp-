using System.Text;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace LibraryApp
{
    public partial class MainWindow : Window
    {
        private AppDbContext _context = new AppDbContext();

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            _context = new AppDbContext();

            var authors = _context.Authors.ToList();
            AuthorFilter.ItemsSource = new[] { new { Id = 0, FullName = "Все" } }
                .Concat(authors.Select(a => new { a.Id, FullName = a.LastName + " " + a.FirstName }))
                .ToList();
            AuthorFilter.DisplayMemberPath = "FullName";
            AuthorFilter.SelectedValuePath = "Id";
            AuthorFilter.SelectedIndex = 0;

            var genres = _context.Genres.ToList();
            GenreFilter.ItemsSource = new[] { new { Id = 0, Name = "Все" } }
                .Concat(genres.Select(g => new { g.Id, g.Name }))
                .ToList();
            GenreFilter.DisplayMemberPath = "Name";
            GenreFilter.SelectedValuePath = "Id";
            GenreFilter.SelectedIndex = 0;

            LoadBooks();
        }

        private void LoadBooks()
        {
            var query = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchBox.Text))
                query = query.Where(b => b.Title.Contains(SearchBox.Text));

            if (AuthorFilter.SelectedValue is int authorId && authorId != 0)
                query = query.Where(b => b.AuthorId == authorId);

            if (GenreFilter.SelectedValue is int genreId && genreId != 0)
                query = query.Where(b => b.GenreId == genreId);

            BooksGrid.ItemsSource = query.ToList();
        }

        private void SearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e) => LoadBooks();
        private void Filter_Changed(object sender, System.Windows.Controls.SelectionChangedEventArgs e) => LoadBooks();

        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            SearchBox.Text = "";
            AuthorFilter.SelectedIndex = 0;
            GenreFilter.SelectedIndex = 0;
        }

        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            var window = new BookEditWindow(null);
            window.ShowDialog();
            LoadData();
        }

        private void EditBook_Click(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem is Models.Book book)
            {
                var window = new BookEditWindow(book.Id);
                window.ShowDialog();
                LoadData();
            }
            else MessageBox.Show("Выберите книгу для редактирования.");
        }

        private void DeleteBook_Click(object sender, RoutedEventArgs e)
        {
            if (BooksGrid.SelectedItem is Models.Book book)
            {
                if (MessageBox.Show($"Удалить книгу '{book.Title}'?", "Подтверждение",
                    MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    _context.Books.Remove(book);
                    _context.SaveChanges();
                    LoadData();
                }
            }
            else MessageBox.Show("Выберите книгу для удаления.");
        }

        private void OpenAuthors_Click(object sender, RoutedEventArgs e)
        {
            new AuthorsWindow().ShowDialog();
            LoadData();
        }

        private void OpenGenres_Click(object sender, RoutedEventArgs e)
        {
            new GenresWindow().ShowDialog();
            LoadData();
        }
    }
}