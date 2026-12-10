using System.Drawing;

namespace WinFormsApp2
{
    class FlightInfo
    {
        public string No, From, To, Time;
        public int Price;
        public FlightInfo(string no, string from, string to, string time, int price)
        { No = no; From = from; To = to; Time = time; Price = price; }
    }

    // =====================================================
    //  One booking in progress (filled step by step:
    //  seat -> passenger page -> payment page -> summary)
    // =====================================================
    class BookingInfo
    {
        // Flight + seat (set when the user presses "Book Seat")
        public string FlightNo, From, To, Time, Date, Seat;
        public int Price;
        public Point SeatPos;

        // Passenger page
        public string FirstName, LastName, Passport, Phone, Email;

        // Payment page
        public string PayMethod, PayDetail;
        public bool Paid;

        // Final
        public string Reference;

        public string FullName { get { return FirstName + " " + LastName; } }
    }
}
