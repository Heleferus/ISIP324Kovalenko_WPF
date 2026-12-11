using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ISIP324Kovalenko_WPF.Pagess
{
    /// <summary>
    /// Логика взаимодействия для SelectedReservationPage.xaml
    /// </summary>
    public partial class SelectedReservationPage : Page
    {
        private readonly Appointment selectedAppointment;

        public SelectedReservationPage()
        {
            InitializeComponent();
        }

        public SelectedReservationPage(Appointment appointment) : this()
        {
            selectedAppointment = appointment;
            DataContext = appointment;
        }

        public Appointment SelectedAppointment
        {
            get { return selectedAppointment; }
        }
    }
}
