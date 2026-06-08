using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using velosipediki.Context;
using velosipediki.Models;

namespace velosipediki;

public partial class Glavnoe : Window
{
    public Glavnoe()
    {
        InitializeComponent();


        if (SaveUser._user.RoleId == 3)
        {
            SearchBox.IsVisible = false;
            SortBox.IsVisible = false;
            AddNewProd.IsVisible = false;
            

        }

        GetInfo();
    }

    public void GetInfo()
    {
        VelosipedContext context = new VelosipedContext();

        var listProduct = context.Tovars.Include(x => x.Orders).ToList();

        if (SearchBox.Text != null)
        {
            listProduct = listProduct.Where(x => x.Name.ToLower().Contains(SearchBox.Text.ToLower())).ToList();
        }

        switch (SortBox.SelectedIndex)
        {
            case 0:
                listProduct = listProduct.OrderBy(x => x.Colvo).ToList();
                break;
            case 1:
                listProduct = listProduct.OrderByDescending(x => x.Colvo).ToList();
                break;
        }



        ListProduct.ItemsSource = listProduct;
    }

    private void SearchBox_KeyUp(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        GetInfo();
    }

    private void SortBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        GetInfo();
    }

    private void exit_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainWindow mainWindow = new MainWindow();
        mainWindow.Show();
        this.Close();
    }

    private void AddNewProd_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        AddTovar addTovar = new AddTovar();
        addTovar.Show();
        this.Close();
    }

    private void ListProduct_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        AddTovar addTovar = new AddTovar(ListProduct.SelectedItem as Tovar);
        addTovar.Show();
        this.Close();
    }

    private void Remove_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        VelosipedContext context = new VelosipedContext();

        int id = (int)(sender as Button)!.Tag!;

        var poduct = context.Tovars.Include(x =>x.Orders).FirstOrDefault(x => x.Id == id);
        if (poduct != null && poduct.Orders.Count == 0) 
        {
            try
            {

                context.Tovars.Remove(poduct);
                context.SaveChanges();
                GetInfo();
            }
            catch
            {

            }
        }



    }
}