using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using System.Linq;
using velosipediki.Context;
using velosipediki.Models;

namespace velosipediki;

public partial class AddTovar : Window
{
    public AddTovar()
    {
        InitializeComponent();
        DataContext = new Tovar();
    }

    public AddTovar(Tovar tovar)
    {
        InitializeComponent();
        DataContext = tovar;
    }

    private void Add_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        VelosipedContext context = new VelosipedContext();

        var prod = DataContext as Tovar;

        context.Tovars.Add(prod);
        context.SaveChanges();

        Glavnoe glavnoe = new Glavnoe();
        glavnoe.Show();
        this.Close();
    }

    private void Save_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        VelosipedContext context = new VelosipedContext();

        var prod = DataContext as Tovar;

        var edit_prod = context.Tovars.FirstOrDefault(x => x.Id == prod.Id);

        edit_prod.Article = Article.Text;
        edit_prod.Name = Name.Text;
        edit_prod.EdIzmer = EdIzmer.Text;
        edit_prod.Cost = int.Parse(Cost.Text);
        edit_prod.Seller = Seller.Text;
        edit_prod.Creator = Creator.Text;
        edit_prod.Category = Category.Text;
        edit_prod.Discount = int.Parse(Discount.Text);
        edit_prod.Colvo = int.Parse(Colvo.Text);
        edit_prod.Category = Category.Text;

        context.Tovars.Update(edit_prod);

        context.SaveChanges();

        Glavnoe glavnoe = new Glavnoe();
        glavnoe.Show();
        this.Close();




    }

    private void Exit_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Glavnoe glavnoe = new Glavnoe();
        glavnoe.Show();
        this.Close();
    }
}