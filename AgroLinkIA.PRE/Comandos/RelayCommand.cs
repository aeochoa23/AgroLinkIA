using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace AgroLinkIA.PRE.ViewModels
{
    /// <summary>
    /// Comando reutilizable que acepta una acción como parámetro.
    /// Es el puente entre los botones de la vista y los métodos del ViewModel.
    /// </summary>
    public class RelayCommand : ICommand
    {
        // La acción que se ejecutará cuando se active el comando.
        private readonly Action _accion;

        // Condición opcional que determina si el comando puede ejecutarse.
        private readonly Func<bool>? _puedeEjecutar;

        public RelayCommand(Action accion, Func<bool>? puedeEjecutar = null)
        {
            _accion = accion;
            _puedeEjecutar = puedeEjecutar;
        }

        // WPF llama esto para saber si el botón debe estar habilitado.
        public bool CanExecute(object? parameter)
        {
            return _puedeEjecutar == null || _puedeEjecutar();
        }

        // WPF llama esto cuando el usuario hace clic.
        public void Execute(object? parameter)
        {
            _accion();
        }

        // Evento que WPF usa para re-evaluar CanExecute.
        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}
