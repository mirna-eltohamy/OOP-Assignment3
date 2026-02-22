#region p1
//Q1
//a)Composition
//b)Association
//c)Inheritence
//d)Aggregation
//e)Dependency

//Q2
//a)Yes - No
//b)protected internal-> everywhere in assembley or derived classes inside/outside assembly
//  private protected-> in same class or children in same assembly
//c)Class cannot be inherited - Method cannot be overridden
//d)Yes - because sealed breaks inheritence but still can instantiate class
#endregion

#region p2
//Movie Ticket Booking System
namespace MovieTicketBookingSystem
{
    public enum TicketType
    {
        Standard,
        VIP,
        IMAX
    }


    public struct SeatLocation
    {
        public char Row { get; set; }
        public int Number { get; set; }

        public SeatLocation(char row, int number)
        {
            Row = row;
            Number = number;
        }

        public override string ToString()
        {
            return $"{Row}-{Number}";
        }
    }

    ///////////////////////////////////////

    //1
    public class Ticket
    {
        private string _movieName;
        private double _price;

        public double Price
        {
            get { return _price; }
            set
            {
                if (value < 0)
                    _price = 0;
                else
                    _price = value;
            }
        }
        private static int ticketCounter = 0;

        public int TicketId { get; }

        public TicketType Type { get; set; }
        public SeatLocation Seat { get; set; }

        public Ticket(string movieName, double price) {
            ticketCounter++;
            TicketId = ticketCounter;
            _movieName = movieName;
            Price = price;
        }
        public string MovieName
        {
            get { return _movieName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _movieName = value;
            }
        }

        public double PriceAfterTax
        {
            get { return Price * 1.14; }
        }

        
        public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
        {
            ticketCounter++;
            TicketId = ticketCounter;

            Type = type;
            Seat = seat;

            MovieName = movieName;
            Price = price;
        }

        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }

        public override string ToString()
        {
            return $"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP";
        }

    }

    ///////////////////////////////////////
    //2
    public class  StandardTicket: Ticket
    {
        public string SeatNumber { get; set; }
        public StandardTicket(string movieName, double price, TicketType type, string seatNumber) : base(movieName, price)
        {
            SeatNumber= seatNumber;
            base.Type  = type;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Seat: {SeatNumber} | Ticket Type: {Type}";
        }

    }

    public class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public const decimal ServiceFee = 50;
        public VIPTicket(string movieName, double price, TicketType type, bool loungeAccess) : base(movieName, price)
        {
            base.Type = type;
            LoungeAccess = loungeAccess;
        }
        public override string ToString()
        {
            return base.ToString() + $" | Ticket Type: {Type} | Lounge Acess: {LoungeAccess} | Service Fee: {ServiceFee}";
        }
    }

    public class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movieName, double price, TicketType type, bool is3D) : base(movieName, price)
        {
            base.Type= type;
            Is3D = is3D;
            if (is3D)
            {
                Price += 30;
            }
        }

        public string ToString()
        {

            return base.ToString() + $" | 3D: {Is3D}";
        }

    }


    ///////////////////////////////////////
    //3

    public class Cinema
    {
        public string CinemaName { get; set; }

        private Ticket[] tickets = new Ticket[20];

        public Ticket this[int index]
        {
            get
            {
                if (index < 0 || index >= tickets.Length)
                    return null;

                return tickets[index];
            }
            set
            {
                if (index < 0 || index >= tickets.Length)
                    return;

                tickets[index] = value;
            }
        }

        public Ticket GetMovie(string movieName)
        {
            foreach (var ticket in tickets)
            {
                if (ticket != null && ticket.MovieName.Equals(movieName, StringComparison.OrdinalIgnoreCase))
                    return ticket;
            }
            return null;
        }

        public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    return true;
                }
            }
            return false;
        }

        public string PrintAllTickets()
        {
            string result = "";
            foreach (var ticket in tickets)
            {
                if (ticket != null)
                    result += ticket.ToString() + "\n";
            }
            return result;
        }

        public void OpenCinema()
        {
            Console.WriteLine($"Projector Started");
        }
        public void CloseCinema()
        {
            Console.WriteLine($"Projector Stopped");
        }
    }

    ///////////////////////////////////////
    public static class BookingHelper
    {
        private static int bookingCounter = 0;

        public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        {
            double total = numberOfTickets * pricePerTicket;

            if (numberOfTickets >= 5)
                return total * 0.9; // 10% discount

            return total;
        }

        public static string GenerateBookingReference()
        {
            bookingCounter++;
            return $"BK-{bookingCounter}";
        }
    }

    /////////////////////////////////////////
    class Program
    {
        static void Main()
        {
            Console.WriteLine("========== Cinema Opened ==========");

            Cinema cinema = new Cinema();
            cinema.OpenCinema();

            StandardTicket st=new StandardTicket("Inception", 100, TicketType.Standard, "A10");
            VIPTicket vt = new VIPTicket("Avengers", 200, TicketType.VIP, true);
            IMAXTicket it = new IMAXTicket("dune", 150, TicketType.IMAX, true);

            cinema.AddTicket(st);
            cinema.AddTicket(vt);
            cinema.AddTicket(it);

            Console.WriteLine("\n========== All Tickets ==========");
            Console.WriteLine(cinema.PrintAllTickets());

            Console.WriteLine("========== Cinema Closed ==========");

            cinema.CloseCinema();

        }    
    }
}

#endregion