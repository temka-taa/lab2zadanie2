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

namespace WpfApp4
{
    
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            
            if(combb.SelectedItem is  ComboBoxItem box)
            {
                var brush = box.Background as SolidColorBrush;
                if (brush != null)
                {
                    draw.Color = brush.Color;
                }
            }

        }

        private void slide_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if(sender is Slider slider) { 
                draw.Height = slider.Value; 
                draw.Width = slider.Value;
            }
        }

        private void RadioButton_Boot1_Checked(object sender, RoutedEventArgs e)
        {
            if(IsActive) { ik.EditingMode = InkCanvasEditingMode.Ink; }
        }

        private void RadioButton_Boot3_Checked(object sender, RoutedEventArgs e)
        {
            if (IsActive) { ik.EditingMode = InkCanvasEditingMode.EraseByPoint; }
        }
        private void RadioButton_Boot2_Checked(object sender, RoutedEventArgs e)
        {
            if (IsActive) { ik.EditingMode = InkCanvasEditingMode.Select; }
        }
    }
}

