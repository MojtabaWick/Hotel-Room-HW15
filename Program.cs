using HW_w15.DTOs;
using HW_w15.Enums;
using HW_w15.Services;
using HW_w15.Tools;

IUserService _userService = new UserService();
IRoomService _roomService = new RoomService();
IReservationService _reservationService = new ReservationService();

Main();
 void Main()
{
    try
    {
        Console.Clear();
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Hotel Reservation System ===");
            Console.WriteLine("1. Register");
            Console.WriteLine("2. Login");
            Console.WriteLine("0. Exit");
            Console.Write("Select: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Register();
                    break;
                case "2":
                    Login();
                    break;
                case "0":
                    return;
            }
        }
    }
    catch (Exception e)
    {

        Console.WriteLine(e.Message);
        Console.ReadKey();
        Main();
    }
}

 void Register()
{
    Console.Write("Username: ");
    var username = Console.ReadLine();
    Console.Write("Password: ");
    var password = Console.ReadLine();

    _userService.Register(username!, password!);
    Console.WriteLine("Registered successfully!");
    Console.ReadKey();
}

 void Login()
{
    Console.Write("Username: ");
    var username = Console.ReadLine();
    Console.Write("Password: ");
    var password = Console.ReadLine();

    var user = _userService.Login(username!, password!);
    if (user == null)
    {
        Console.WriteLine("Invalid credentials");
        Console.ReadKey();
        return;
    }

    Console.WriteLine($"Welcome {user.Username}! Role: {user.Role}");
    Console.ReadKey();

    switch (user.Role)
    {
        case Role.Admin:
            AdminMenu(user);
            break;
        case Role.Receptionist:
            ReceptionistMenu(user);
            break;
        case Role.NormalUser:
            UserMenu(user);
            break;
    }
}
 void AdminMenu(UserDto user)
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine($"=== Admin Panel ({user.Username}) ===");
        Console.WriteLine("1. Add new room");
        Console.WriteLine("2. View all rooms");
        Console.WriteLine("0. Logout");
        Console.Write("Select: ");
        var choice = Console.ReadLine();

        if (choice == "0") break;

        switch (choice)
        {
            case "1":
                Console.Write("Room Number: ");
                var roomNum = Console.ReadLine();
                Console.Write("Capacity: ");
                var capacity = int.Parse(Console.ReadLine()!);
                Console.Write("Price per night: ");
                var price = int.Parse(Console.ReadLine()!);
                Console.Write("Description: ");
                var desc = Console.ReadLine();
                Console.Write("Has Wifi (y/n): ");
                var wifi = Console.ReadLine()?.ToLower() == "y";
                Console.Write("Has AC (y/n): ");
                var ac = Console.ReadLine()?.ToLower() == "y";

                _roomService.AddRoom(new RoomDto
                {
                    RoomNumber = roomNum!,
                    Capacity = capacity,
                    PricePerNight = price,
                    Description = desc!,
                    HasWifi = wifi,
                    HasAirConditioner = ac
                });

                Console.WriteLine("Room added!");
                Console.ReadKey();
                break;

            case "2":
                var rooms = _roomService.GetAll();
                ConsolePainter.WriteTable(rooms);
                Console.ReadKey();
                break;
        }
    }
}
 void ReceptionistMenu(UserDto user)
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine($"=== Receptionist Panel ({user.Username}) ===");
        Console.WriteLine("1. Create reservation");
        Console.WriteLine("2. Change reservation status");
        Console.WriteLine("0. Logout");
        Console.Write("Select: ");
        var choice = Console.ReadLine();

        if (choice == "0") break;

        switch (choice)
        {
            case "1":

                    var rooms = _roomService.GetAll();
                    Console.WriteLine("Available Rooms:");
                    ConsolePainter.WriteTable(rooms);

                    Console.Write("Room Id: ");
                    var roomId = int.Parse(Console.ReadLine()!);
                    Console.Write("User Id: ");
                    var userId = int.Parse(Console.ReadLine()!);
                    Console.Write("Check-In (yyyy-MM-dd): ");
                    var checkIn = DateTime.Parse(Console.ReadLine()!);
                    Console.Write("Check-Out (yyyy-MM-dd): ");
                    var checkOut = DateTime.Parse(Console.ReadLine()!);

                    try
                    {
                        _reservationService.CreateReservation(userId, roomId, checkIn, checkOut);
                        Console.WriteLine("Reservation created successfully!");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    Console.ReadKey();
                
                break;

            case "2":
                try
                {
                    var allResevations = _reservationService.GetAll();
                    ConsolePainter.WriteTable(allResevations);
                    Console.Write("Enter reservation Id:");
                    var resId = int.Parse(Console.ReadLine()!);
                    Console.Write("Enter status:(1.Pending , 2.confirm , 3.Cancel )");
                    int changeRStatus = int.Parse(Console.ReadLine()!);
                    if (changeRStatus < 1 || changeRStatus > 3)
                    {
                        throw new Exception("invalid status.");
                    }
                    ReservationStatus newStatus = (ReservationStatus)changeRStatus;
                    _reservationService.ChangeStatus(resId, newStatus);
                    Console.WriteLine("status changed successfully.");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }

                Console.ReadKey();
                break;
        }
    }
}
 void UserMenu(UserDto user)
{
    while (true)
    {
        Console.Clear();
        Console.WriteLine($"=== User Panel ({user.Username}) ===");
        Console.WriteLine("1. View my reservations");
        Console.WriteLine("0. Logout");
        Console.Write("Select: ");
        var choice = Console.ReadLine();

        if (choice == "0") break;

        if (choice == "1")
        {
            var list = _reservationService.GetUserReservations(user.Id);
            ConsolePainter.WriteTable(list);
            Console.ReadKey();
        }
    }
}

