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
    public partial class AuthorsWindow : Window
    {
        private AppDbContext _context = new AppDbContext();

        public AuthorsWindow()
        {
            InitializeComponent();
            LoadAuthors();
        }

        private void LoadAuthors() => AuthorsGrid.ItemsSource = _context.Authors.ToList();

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FirstNameBox.Text) || string.IsNullOrWhiteSpace(LastNameBox.Text))
            {
                MessageBox.Show("Введите имя и фамилию."); return;
            }
            _context.Authors.Add(new Author
            {
                FirstName = FirstNameBox.Text,
                LastName = LastNameBox.Text,
                Country = CountryBox.Text,
                BirthDate = BirthDatePicker.SelectedDate ?? DateTime.MinValue
            });
            _context.SaveChanges();
            LoadAuthors();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (AuthorsGrid.SelectedItem is Author selected)
            {
                selected.FirstName = FirstNameBox.Text;
                selected.LastName = LastNameBox.Text;
                selected.Country = CountryBox.Text;
                selected.BirthDate = BirthDatePicker.SelectedDate ?? selected.BirthDate;
                _context.SaveChanges();
                LoadAuthors();
            }
            else MessageBox.Show("Выберите автора.");
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (AuthorsGrid.SelectedItem is Author selected)
            {
                _context.Authors.Remove(selected);
                _context.SaveChanges();
                LoadAuthors();
            }
            else MessageBox.Show("Выберите автора.");
        }
    }
}
