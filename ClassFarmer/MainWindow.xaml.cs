using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;

public partial class MainWindow : Window
{
    List<Farmer> farmers = new List<Farmer>();

    public MainWindow()
    {
        InitializeComponent();
    }