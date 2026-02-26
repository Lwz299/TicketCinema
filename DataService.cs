using System.Data;

namespace TicketCinema
{
    public static class DataService
    {
        public static DataSet AppDataSet = new DataSet();

        static DataService()
        {
            InitializeTables();
        }

        private static void InitializeTables()
        {
            // ========================
            // جدول الأفلام
            // ========================
            DataTable movies = new DataTable("Movies");

            DataColumn movieId = new DataColumn("Id", typeof(int));
            movieId.AutoIncrement = true;
            movieId.AutoIncrementSeed = 1;

            movies.Columns.Add(movieId);
            movies.Columns.Add("Name", typeof(string));
            movies.Columns.Add("Price", typeof(decimal));

            movies.PrimaryKey = new DataColumn[] { movieId };

            movies.Rows.Add(null, "Avengers", 10);
            movies.Rows.Add(null, "Batman", 8);
            movies.Rows.Add(null, "Titanic", 7);

            // ========================
            // جدول المجموعات
            // ========================
            DataTable groups = new DataTable("Groups");

            DataColumn groupId = new DataColumn("Id", typeof(int));
            groupId.AutoIncrement = true;
            groupId.AutoIncrementSeed = 1;

            groups.Columns.Add(groupId);
            groups.Columns.Add("GroupName", typeof(string));
            groups.Columns.Add("MaxSeats", typeof(int));

            groups.PrimaryKey = new DataColumn[] { groupId };

            groups.Rows.Add(null, "VIP", 2);
            groups.Rows.Add(null, "Family", 4);
            groups.Rows.Add(null, "Students", 3);

            // ========================
            // جدول الحجوزات
            // ========================
            DataTable bookings = new DataTable("Bookings");

            DataColumn bookingId = new DataColumn("Id", typeof(int));
            bookingId.AutoIncrement = true;
            bookingId.AutoIncrementSeed = 1;

            bookings.Columns.Add(bookingId);
            bookings.Columns.Add("PersonName", typeof(string));
            bookings.Columns.Add("MovieId", typeof(int));
            bookings.Columns.Add("GroupId", typeof(int));
            bookings.Columns.Add("Seat", typeof(string));

            bookings.PrimaryKey = new DataColumn[] { bookingId };

            AppDataSet.Tables.Add(movies);
            AppDataSet.Tables.Add(groups);
            AppDataSet.Tables.Add(bookings);
        }
    }
}