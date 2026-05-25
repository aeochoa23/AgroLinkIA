using AgroLinkIA.PRE.ViewModels;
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

namespace AgroLinkIA.PRE.Views
{
    /// <summary>
    /// Lógica de interacción para DashboardView.xaml
    /// </summary>
    public partial class DashboardView : UserControl
    {
        private DashboardViewModel? _viewModel;

        public DashboardView(DashboardViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;

            Loaded += async (s, e) =>
            {
                await _viewModel.CargarDatosAsync();
                DibujarMapa();
            };
        }
        private void DibujarMapa()
        {
            if (_viewModel == null) return;

            MapaCanvas.Children.Clear();

            // Tomamos los 5 cultivos con más hectáreas para el mapa
            // Estos cambian según los datos reales de la BD
            var cultivosDestacados = _viewModel.Cultivos
                .GroupBy(c => c.Nombre)
                .Select(g => new
                {
                    Nombre = g.Key,
                    HectareasTotales = g.Sum(c => c.HectareasSembradas),
                    ColorHex = g.First().ColorHex,
                    ZonaGeografica = g.First().ZonaGeografica
                })
                .OrderByDescending(c => c.HectareasTotales)
                .Take(5)
                .ToList();

            // Posiciones fijas para los 5 slots del mapa
            var posiciones = new[]
            {
        (x: 40.0,  y: 25.0,  w: 150.0, h: 100.0),
        (x: 205.0, y: 25.0,  w: 130.0, h: 95.0),
        (x: 350.0, y: 25.0,  w: 140.0, h: 95.0),
        (x: 55.0,  y: 140.0, w: 170.0, h: 100.0),
        (x: 240.0, y: 140.0, w: 145.0, h: 100.0)
    };

            for (int i = 0; i < cultivosDestacados.Count; i++)
            {
                var cultivo = cultivosDestacados[i];
                var pos = posiciones[i];

                var color = (Color)ColorConverter.ConvertFromString(cultivo.ColorHex);

                // Zona principal
                var zona = new Rectangle
                {
                    Width = pos.w,
                    Height = pos.h,
                    Fill = new SolidColorBrush(
                                        Color.FromArgb(170, color.R, color.G, color.B)),
                    Stroke = new SolidColorBrush(color),
                    StrokeThickness = 1.5,
                    RadiusX = 10,
                    RadiusY = 10
                };
                Canvas.SetLeft(zona, pos.x);
                Canvas.SetTop(zona, pos.y);
                MapaCanvas.Children.Add(zona);

                // Nombre del cultivo
                var etiquetaNombre = new TextBlock
                {
                    Text = cultivo.Nombre,
                    Foreground = new SolidColorBrush(Colors.White),
                    FontSize = 12,
                    FontWeight = FontWeights.Medium,
                    Opacity = 0.95
                };
                Canvas.SetLeft(etiquetaNombre, pos.x + pos.w / 2 - 30);
                Canvas.SetTop(etiquetaNombre, pos.y + pos.h / 2 - 18);
                MapaCanvas.Children.Add(etiquetaNombre);

                // Hectáreas totales
                var etiquetaHa = new TextBlock
                {
                    Text = $"{cultivo.HectareasTotales:N0} ha",
                    Foreground = new SolidColorBrush(color),
                    FontSize = 10,
                    Opacity = 0.9
                };
                Canvas.SetLeft(etiquetaHa, pos.x + pos.w / 2 - 20);
                Canvas.SetTop(etiquetaHa, pos.y + pos.h / 2);
                MapaCanvas.Children.Add(etiquetaHa);

                // Zona geográfica
                var etiquetaZona = new TextBlock
                {
                    Text = cultivo.ZonaGeografica ?? "",
                    Foreground = new SolidColorBrush(Colors.White),
                    FontSize = 9,
                    Opacity = 0.6
                };
                Canvas.SetLeft(etiquetaZona, pos.x + pos.w / 2 - 25);
                Canvas.SetTop(etiquetaZona, pos.y + pos.h / 2 + 14);
                MapaCanvas.Children.Add(etiquetaZona);

                // Punto central
                var punto = new Ellipse
                {
                    Width = 8,
                    Height = 8,
                    Fill = new SolidColorBrush(Colors.White),
                    Opacity = 0.85
                };
                Canvas.SetLeft(punto, pos.x + pos.w / 2 - 4);
                Canvas.SetTop(punto, pos.y + pos.h / 2 - 22);
                MapaCanvas.Children.Add(punto);
            }
        }
    }
}
