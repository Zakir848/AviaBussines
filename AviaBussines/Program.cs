using AviaBussines.Models;
using Microsoft.EntityFrameworkCore;
using AviaBussines.Models;

namespace AviaBussines
{
    internal class Program
    {
        static void Main(string[] args)
        {

            AviaBussinesContext context = new AviaBussinesContext();

            bool isWorking = true;

            while (isWorking)
            {
                Console.WriteLine("1.Show Cities for buy ticket");
                Console.WriteLine("2.My Tickets");
                Console.Write("Select:");
                if (!int.TryParse(Console.ReadLine(), out int ch))
                {
                    throw new ArgumentException("Yanlish girish");
                }

                if (ch == 1)
                {
                    var cities = context.Cities
                        .Include(s => s.ScheduleFromCities)
                        .Include(s => s.ScheduleToCities)
                        .ToList();

                    foreach (var s in cities)
                    {
                        Console.WriteLine($"{s.Id}. {s.Country} - {s.Name} ({s.AirportCode})");
                    }

                    Console.Write("\nSelect how from city ID (0 - Exit): ");
                    if (!int.TryParse(Console.ReadLine(), out int fromcityId) || fromcityId == 0)
                        return;

                    var selectedFromCity = cities.FirstOrDefault(s => s.Id == fromcityId);
                    if (selectedFromCity == null)
                    {
                        Console.WriteLine("No such flight exists");
                        return;
                    }

                    Console.Write("\nSelect how from city ID (0 - Exit): ");
                    if (!int.TryParse(Console.ReadLine(), out int tocityId) || tocityId == 0)
                        return;

                    var selectedToCity = cities.FirstOrDefault(s => s.Id == tocityId);
                    if (selectedToCity == null)
                    {
                        Console.WriteLine("No such flight exists");
                        return;
                    }

                    if (selectedFromCity.Id == selectedToCity.Id)
                    {
                        Console.WriteLine("From and To cities cannot be the same.");
                        return;
                    }

                    bool flightExitst = context.Schedules
                            .Any(a => a.FromCityId == a.FromCity.Id && a.ToCityId == a.ToCity.Id);

                    if (flightExitst)
                    {
                        var schedules = context.Schedules
                                .Include(s => s.FromCity)
                                .Include(s => s.ToCity)
                                .Include(s => s.Airplane)
                                .Include(s => s.CabinClass)
                                .Where(s => s.FromCityId == selectedFromCity.Id && s.ToCityId == selectedToCity.Id)
                                .ToList();

                        if (!schedules.Any())
                        {
                            Console.WriteLine("No flights found for the selected route.");
                            return;
                        }

                        foreach (var schedule in schedules)
                        {
                            Console.WriteLine($"{schedule.Id}. {schedule.FromCity.Name} ({schedule.FromCity.AirportCode}) -> {schedule.ToCity.Name} ({schedule.ToCity.AirportCode})\n" +
                                $"\tDepartureTime: {schedule.DepartureTime:hh\\:mm} \tArrivalTime: {schedule.ArrivalTime:hh\\:mm}\n" +
                                $"\tClass: {schedule.CabinClass.Name} \t {schedule.Airplane.Vendor} {schedule.Airplane.Model}\n" +
                                $"\tPrice: {schedule.BasePrice} AZN\n");
                        }

                        Console.Write("\nSelect schedule ID: ");
                        if (!int.TryParse(Console.ReadLine(), out int selectedScheduleId))
                        {
                            Console.WriteLine("Invalid input.");
                            return;
                        }


                        var selectedSchedule = schedules.FirstOrDefault(s => s.Id == selectedScheduleId);
                        if (selectedSchedule == null)
                        {
                            Console.WriteLine("Selected schedule not found.");
                            return;
                        }

                        Console.WriteLine("1. Buy");
                        Console.WriteLine("2. Back");
                        Console.WriteLine("0. Exit");
                        Console.Write("\nSelect: ");
                        if (!int.TryParse(Console.ReadLine(), out int forBuy) || forBuy == 0)
                            return;

                        if (forBuy == 1)
                        {
                            Console.Write("Passenger Fullname: ");
                            string fullname = Console.ReadLine()!;
                            if (string.IsNullOrWhiteSpace(fullname))
                            {
                                Console.WriteLine("Full name must not be empty.");
                                return;
                            }

                            Console.WriteLine("Select a seat (Format: Letter + Number, 1-44): \nA  B  C | D  E  F");
                            string seat = Console.ReadLine()!;
                            if (string.IsNullOrWhiteSpace(seat) || seat.Length < 2 || seat.Length > 3)
                            {
                                Console.WriteLine("The seat must be 1 letter followed by a number from 1 to 44.");
                                return;
                            }

                            char seatLetter = seat[0];
                            string seatNumberStr = seat.Substring(1);
                            if (!char.IsLetter(seatLetter) || !int.TryParse(seatNumberStr, out int seatNumber) || seatNumber < 1 || seatNumber > 44)
                            {
                                Console.WriteLine("The seat must be 1 letter followed by a number from 1 to 44.");
                                return;
                            }

                            bool seatTaken = context.Tickets.Any(t => t.ScheduleId == selectedSchedule.Id && t.SeatNumber == seat);
                            if (seatTaken)
                            {
                                Console.WriteLine("This seat is already taken. Please select another seat.");
                                return;
                            }

                            Ticket ticket = new Ticket
                            {
                                ScheduleId = selectedSchedule.Id,
                                PassengerName = fullname,
                                SeatNumber = seat,
                                Price = selectedSchedule.BasePrice
                            };

                            context.Tickets.Add(ticket);
                            context.SaveChanges();

                            Console.WriteLine("Ticket successfully created!");
                        }
                        else if (forBuy == 2)
                        {
                            continue;
                        }

                    }
                    else
                    {
                        Console.WriteLine("error");
                    }
                }
                else if (ch == 2)
                {
                    var tic = context.Tickets
                        .Include(s => s.Schedule)
                        .Include(s => s.Schedule.FromCity)
                        .Include(s => s.Schedule.ToCity)
                        .ToList();
                    foreach (var ticket in tic)
                    {
                        Console.WriteLine($"\nPassanger FullName: {ticket.PassengerName}\n" +
                            $"\t {ticket.Schedule.FromCity.Name} ({ticket.Schedule.FromCity.AirportCode}) -> {ticket.Schedule.ToCity.Name} ({ticket.Schedule.ToCity.AirportCode})\n" +
                            $"\t DepartureDate :  {ticket.Schedule.DepartureTime:dd\\.MM\\.yy}  Time {ticket.Schedule.DepartureTime:HH\\:mm}\n" +
                            $"\t ArrivalDate :  {ticket.Schedule.ArrivalTime:dd\\.MM\\.yy} Time {ticket.Schedule.ArrivalTime:HH\\:mm}\n" +
                            $"\t Seat: {ticket.SeatNumber}\n" +
                            $"\t Price:  {ticket.Price} AZN");
                    }
                }
                else if (ch == 0)
                {
                    isWorking = false;
                    break;
                }
            }

        }
    }
}

