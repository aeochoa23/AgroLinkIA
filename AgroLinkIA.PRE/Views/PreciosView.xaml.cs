using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using AgroLinkIA.PRE.ViewModels;

namespace AgroLinkIA.PRE.Views
{
    public partial class PreciosView : UserControl
    {
        private readonly PreciosViewModel _viewModel;

        public PreciosView(PreciosViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;

            Loaded += PreciosView_Loaded;
        }

        private async void PreciosView_Loaded(object sender, RoutedEventArgs e)
        {
            await _viewModel.CargarPreciosAsync();
        }
    }
}
