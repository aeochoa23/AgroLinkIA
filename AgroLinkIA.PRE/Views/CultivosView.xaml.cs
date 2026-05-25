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
using AgroLinkIA.APL.Interfaces;
using Microsoft.Extensions.DependencyInjection;


namespace AgroLinkIA.PRE.Views
{
    public partial class CultivosView : UserControl
    {
        private readonly CultivosViewModel _viewModel;
        private readonly IServicioCultivo _servicioCultivo;

        public CultivosView(
            CultivosViewModel viewModel,
            IServicioCultivo servicioCultivo)
        {
            InitializeComponent();

            _viewModel = viewModel;
            _servicioCultivo = servicioCultivo;
            DataContext = _viewModel;

            // Suscribirse al evento de abrir formulario
            _viewModel.SolicitarFormulario += AbrirFormulario;
        }

        private void AbrirFormulario(AgroLinkIA.DOM.Entidades.Cultivo? cultivo)
        {
            // Creamos el ViewModel del formulario directamente
            var formViewModel = new CultivoFormViewModel(_servicioCultivo);

            if (cultivo != null)
                formViewModel.CargarCultivo(cultivo);

            var ventanaForm = new CultivoFormView(formViewModel);

            formViewModel.GuardadoExitoso += async () =>
            {
                ventanaForm.Close();
                await _viewModel.RefrescarDespuesDeGuardarAsync();
            };

            formViewModel.Cancelado += () => ventanaForm.Close();

            ventanaForm.ShowDialog();
        }
    }
}