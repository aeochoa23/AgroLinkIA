using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using AgroLinkIA.APL.Interfaces;
using AgroLinkIA.DOM.Entidades;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AgroLinkIA.PRE.ViewModels
{
    public class RelayCommand : ICommand
    {
        private readonly Action _accion;
        private readonly Func<bool>? _puedeEjecutar;

        public RelayCommand(Action accion, Func<bool>? puedeEjecutar = null)
        {
            _accion = accion;
            _puedeEjecutar = puedeEjecutar;
        }

        public bool CanExecute(object? parameter)
            => _puedeEjecutar == null || _puedeEjecutar();

        public void Execute(object? parameter)
            => _accion();

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        // Fuerza la re-evaluación de CanExecute
        public void RaiseCanExecuteChanged()
            => CommandManager.InvalidateRequerySuggested();
    }
}
