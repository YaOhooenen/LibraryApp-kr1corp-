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

using System.Windows;

namespace LibraryApp
{
    public partial class GenresWindow : Window
    {
        private AppDbContext _context = new AppDbContext();

        public GenresWindow()
        {
            InitializeComponent();
            LoadGenres();
        }

        private void LoadGenres() => GenresGrid.ItemsSource = _context.Genres.ToList();

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите название жанра."); return;
            }
            _context.Genres.Add(new Genre { Name = NameBox.Text, Description = DescriptionBox.Text });
            _context.SaveChanges();
            LoadGenres();
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (GenresGrid.SelectedItem is Genre selected)
            {
                selected.Name = NameBox.Text;
                selected.Description = DescriptionBox.Text;
                _context.SaveChanges();
                LoadGenres();
            }
            else MessageBox.Show("Выберите жанр.");
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (GenresGrid.SelectedItem is Genre selected)
            {
                _context.Genres.Remove(selected);
                _context.SaveChanges();
                LoadGenres();
            }
            else MessageBox.Show("Выберите жанр.");
        }
    }
}
