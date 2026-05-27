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
    public partial class EstadisticasView : UserControl
    {
        private readonly EstadisticasViewModel _viewModel;

        public EstadisticasView(EstadisticasViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;

            Loaded += EstadisticasView_Loaded;
        }

        private async void EstadisticasView_Loaded(object sender, RoutedEventArgs e)
        {
            await _viewModel.CargarEstadisticasAsync();
        }
    }
}
