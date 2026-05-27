using System;
using System.Collections.Generic;
using System.Collections.Specialized;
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
    public partial class ChatbotView : UserControl
    {
        private readonly ChatbotViewModel _viewModel;

        public ChatbotView(ChatbotViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;

            _viewModel.Mensajes.CollectionChanged += Mensajes_CollectionChanged;
        }

        private void Mensajes_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            // Despachar el auto-scroll al final del ciclo de renderizado para exactitud
            Dispatcher.BeginInvoke(new Action(() => ChatScrollViewer.ScrollToBottom()));
        }
    }
}
