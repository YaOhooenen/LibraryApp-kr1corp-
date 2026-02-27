using System;
using LibraryApp.Models;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace LibraryApp
{
    public partial class BookEditWindow : Window
    {
        private readonly int? _bookId;
        private AppDbContext _context = new AppDbContext();

        public BookEditWindow(int? bookId)
        {
            InitializeComponent();
            _bookId = bookId;

            AuthorBox.ItemsSource = _context.Authors
                .Select(a => new { a.Id, FullName = a.FirstName + " " + a.LastName })
                .ToList();

            GenreBox.ItemsSource = _context.Genres.ToList();

            if (bookId.HasValue)
            {
                var book = _context.Books.Find(bookId.Value);
                if (book != null)
                {
                    TitleBox.Text = book.Title;
                    ISBNBox.Text = book.ISBN;
                    YearBox.Text = book.PublishYear.ToString();
                    QuantityBox.Text = book.QuantityInStock.ToString();
                    AuthorBox.SelectedValue = book.AuthorId;
                    GenreBox.SelectedValue = book.GenreId;
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text) || AuthorBox.SelectedValue == null || GenreBox.SelectedValue == null)
            {
                MessageBox.Show("Заполните все обязательные поля.");
                return;
            }

            if (_bookId.HasValue)
            {
                var book = _context.Books.Find(_bookId.Value);
                if (book != null)
                {
                    book.Title = TitleBox.Text;
                    book.ISBN = ISBNBox.Text;
                    book.PublishYear = int.TryParse(YearBox.Text, out int y) ? y : 0;
                    book.QuantityInStock = int.TryParse(QuantityBox.Text, out int q) ? q : 0;
                    book.AuthorId = (int)AuthorBox.SelectedValue;
                    book.GenreId = (int)GenreBox.SelectedValue;
                }
            }
            else
            {
                _context.Books.Add(new Book
                {
                    Title = TitleBox.Text,
                    ISBN = ISBNBox.Text,
                    PublishYear = int.TryParse(YearBox.Text, out int y) ? y : 0,
                    QuantityInStock = int.TryParse(QuantityBox.Text, out int q) ? q : 0,
                    AuthorId = (int)AuthorBox.SelectedValue,
                    GenreId = (int)GenreBox.SelectedValue
                });
            }

            _context.SaveChanges();
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}
