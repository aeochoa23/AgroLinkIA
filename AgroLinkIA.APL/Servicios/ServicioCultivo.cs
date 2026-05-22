using System;
using System.Collections.Generic;
using System.Text;
using AgroLinkIA.APL.DTOs;
using AgroLinkIA.APL.Interfaces;
using AgroLinkIA.DOM.Entidades;
using AgroLinkIA.DOM.Interfaces;

namespace AgroLinkIA.APL.Servicios
{
    public class ServicioCultivo : IServicioCultivo
    {
        private readonly IRepositorioCultivo _repositorio;
        public ServicioCultivo(IRepositorioCultivo repositorio)
        {
            _repositorio = repositorio;
        }
        public async Task<IEnumerable<Cultivo>> ObtenerTodosAsync()
        {
            return await _repositorio.ObtenerTodosAsync();
        }

        public async Task<Cultivo?> ObtenerPorIdAsync(int id)
        {
            return await _repositorio.ObtenerPorIdAsync(id);
        }



        public async Task<ResultadoOperacion> RegistrarAsync(Cultivo cultivo)
        {
            if (string.IsNullOrWhiteSpace(cultivo.Nombre))
            {
                return ResultadoOperacion.Error("El nombre del cultivo es obligatorio");
            }

            if(cultivo.HectareasSembradas <= 0)
            {
                return ResultadoOperacion.Error("Las hectareas sembradas tienen que ser mayor a 0");
            }

            if (cultivo.FechaSiembra > DateTime.Now.AddDays(1))
            {
                return ResultadoOperacion.Error("La fecha de siembra no puede ser en el futuro");
            }
            bool yaExiste = await _repositorio.ExisteAsync(cultivo.Nombre);
            if (yaExiste)
            {
                return ResultadoOperacion.Error($"Ya exite un cultivo registrado con el nombre '{cultivo.Nombre}'.");
            }

            await _repositorio.AgregarAsync(cultivo);
            return ResultadoOperacion.Exito($"El cultivo '{cultivo.Nombre}' fue registrado exitosamente");
        }


        public async Task<ResultadoOperacion> ActualizarAsync(Cultivo cultivo)
        {
            var cultivoExistente = await _repositorio.ObtenerPorIdAsync(cultivo.Id);
            if (cultivoExistente == null)
            {
                return ResultadoOperacion.Error("No se encontro el cultivo que intenta actualizar");
            }
            if (string.IsNullOrWhiteSpace(cultivo.Nombre))
            {
                return ResultadoOperacion.Error("El nombre del cultivo es obligatorio");
            }
            if (cultivo.HectareasSembradas <= 0)
            {
                return ResultadoOperacion.Error("Las Hectareas Sembradas tienen que ser mayor a 0");
            }

            await _repositorio.ActualizarAsync(cultivo);
            return ResultadoOperacion.Exito($"El cultivo '{cultivo.Nombre}' fue actualizado exitosamente");
        }


        public async Task<ResultadoOperacion> EliminarAsync(int id)
        {
            var cultivo = await _repositorio.ObtenerPorIdAsync(id);
            if (cultivo == null)
            {
                return ResultadoOperacion.Error("No se encontro el cultivo que desea eliminar");
            }
            await _repositorio.EliminarAsync(id);
            return ResultadoOperacion.Exito($"El cultivo '{cultivo.Nombre}' fue borrado correctamente");
        }        
    }
}
