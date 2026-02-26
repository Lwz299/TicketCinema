using System.Data;
using System.Linq;
using System.Windows;

namespace TicketCinema
{
    public partial class MoviesBookingPage : Window
    {
        public MoviesBookingPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            cmbMovies.ItemsSource =
                DataService.AppDataSet.Tables["Movies"].DefaultView;
            cmbMovies.DisplayMemberPath = "Name";
            cmbMovies.SelectedValuePath = "Id";

            cmbGroups.ItemsSource =
                DataService.AppDataSet.Tables["Groups"].DefaultView;
            cmbGroups.DisplayMemberPath = "GroupName";
            cmbGroups.SelectedValuePath = "Id";

            dgBookings.ItemsSource =
                DataService.AppDataSet.Tables["Bookings"].DefaultView;
        }

        private void BookTicket_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPerson.Text) ||
                cmbMovies.SelectedValue == null ||
                cmbGroups.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtSeat.Text))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            int movieId = (int)cmbMovies.SelectedValue;
            int groupId = (int)cmbGroups.SelectedValue;
            string seat = txtSeat.Text;

            DataTable bookings =
                DataService.AppDataSet.Tables["Bookings"];

            DataTable groups =
                DataService.AppDataSet.Tables["Groups"];

            // تحقق من تكرار المقعد
            foreach (DataRow row in bookings.Rows)
            {
                if ((int)row["MovieId"] == movieId &&
                    row["Seat"].ToString() == seat)
                {
                    MessageBox.Show("Seat already booked!");
                    return;
                }
            }

            // تحقق من عدد المقاعد للمجموعة
            int maxSeats = (int)groups.Rows.Find(groupId)["MaxSeats"];

            int currentSeats = bookings.AsEnumerable()
                .Count(r => (int)r["GroupId"] == groupId);

            if (currentSeats >= maxSeats)
            {
                MessageBox.Show("Group reached maximum seats!");
                return;
            }

            bookings.Rows.Add(null,
                              txtPerson.Text,
                              movieId,
                              groupId,
                              seat);

            MessageBox.Show("Booking Successful!");

            txtPerson.Clear();
            txtSeat.Clear();
        }
    }
}