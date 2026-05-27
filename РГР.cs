
using System.Diagnostics;

namespace meopw
{
    internal class program
    {

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            switch (LoginScreen())
            {
                case true:
                    while (true)
                    {
                        Console.Clear();
                        Console.WriteLine("you have admin rights");
                        Console.WriteLine($"\n 1. Display all cars \n 2. Add new car \n 3. Remove car");

                        Console.WriteLine("Pick your Option");
                        
                        bool noOption = false;
                        while (!noOption)
                        {
                            ConsoleKeyInfo cki = Console.ReadKey(true);
                            switch (cki.Key)
                            {

                               
                                   
                                case ConsoleKey.D1:
                                    CarManagment.DisplayCars();
                                    noOption = true;
                                    break;
                                case ConsoleKey.D2:
                                    CarManagment.AddCar();
                                    noOption = true;
                                    continue;
                                    break;
                                case ConsoleKey.D3:
                                    CarManagment.DeleteCar();
                                    Console.Clear();
                                    noOption = true;
                                    continue;
                                    break;
                            default:
                                    Console.WriteLine("Invalid option");
                                    break;
                            }
                        }
                        Console.WriteLine($"It will cost you {CarManagment.Cost(CarManagment.BookCar())}₴");
                        Console.ReadLine();
                        Console.Clear();
                    }
                    break;
                case false:
                    Console.Clear();
                    while (true)
                    {
                        Console.WriteLine("you have no admin rights");
                        Console.WriteLine($"\n 1. Display all cars");
                        Console.WriteLine("Pick your Option");
                        bool noOption = false;
                       
                        while (!noOption)
                        {
                            ConsoleKeyInfo cki = Console.ReadKey(true);
                            switch (cki.Key)
                            {
                                case ConsoleKey.D1:
                                    CarManagment.DisplayCars();
                                    noOption = true;
                                    break;
                                default:
                                    Console.WriteLine("Not a valid optioen");
                                    break;
                            }
                        }

                        Console.WriteLine($"It will cost you {CarManagment.Cost(CarManagment.BookCar())}₴");
                        Console.ReadLine();
                        Console.Clear();
                    }
                    break;
            }






        }
        static public bool LoginScreen()
        {
            Console.WriteLine("Press enter if you are user \n Press 'A' if you are administrator");
            ConsoleKeyInfo cki = Console.ReadKey(true);
            int truePassword = 1111;
            truePassword.GetHashCode();
            int password = 0;
            bool adminStatus = false;
            switch (cki.Key)
            {
                case ConsoleKey.A:
                    Console.WriteLine("Enter Password:");
                    while (true)
                    {
                        if (int.TryParse(Console.ReadLine(), out password))
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid");
                        }
                    }
                    if (truePassword.GetHashCode() != password.GetHashCode())
                    {
                        Console.WriteLine("Incorrect password");
                        adminStatus = false;
                    }
                    else
                    {
                        Console.WriteLine("Welcome!");
                        adminStatus = true;
                    }


                    break;
                case ConsoleKey.Enter:
                    adminStatus = false;
                    break;


            }
            return adminStatus;
        }
        public class Cars
        {

            public static List<Cars> carList = new List<Cars>(CarManagment.CarsInitialization());
            private string _mark;
            public string Mark
            {
                get
                {
                    return _mark;
                }
                set
                {
                    if(value == "" || value == null)
                    {
                        throw new Exception("Input value");
                    }
                    else
                    {
                       _mark = value;
                    }
                }
            }
            private string _model;
            public string Model
            {
                get
                {
                    return _model;
                }
                set
                {
                    if (value == "" || value == null)
                    {
                        throw new Exception("Input value");
                    }
                    else
                    {
                        _model = value;
                    }
                }
            }
            private int _year;
            private int drivingCostPerHour;
            private bool _isAvaible;
            public bool IsAvaible
            {
                get
                {
                    return _isAvaible;
                }
                set
                {
                     _isAvaible = value;
                }
            }

            public int Year
            {
                get { return _year; }
                set
                {
                    if (value < 1885)
                    {
                        Console.WriteLine("Impossible");
                    }
                    else
                    {
                        _year = value;
                    }
                }
            }
            public int DrivingCostPerHour
            {
                get
                {
                    return drivingCostPerHour;
                }
                set
                {
                    if (drivingCostPerHour < 0)
                    {
                        Console.WriteLine("We want to make profit");

                    }
                    else
                    {
                        drivingCostPerHour = value;
                    }
                }
            }

            public Cars(string mark, string model, int year, int drivingCostPerHour, bool isAvaible)
            {
                this.Mark = mark;
                this.Model = model;
                this.Year = year;
                this.DrivingCostPerHour = drivingCostPerHour;
                this.IsAvaible = isAvaible;
            }

       
        }
        public class CarManagment : Cars
        {
            public CarManagment(string mark, string model, int year, int drivingCostPerHour, bool isAvaible) : base(mark, model, year, drivingCostPerHour, isAvaible)
            {
                this.Mark = mark;
                this.Model = model;
                this.Year = year;
                this.DrivingCostPerHour = drivingCostPerHour;
                this.IsAvaible = isAvaible;
            }

            static public List<Cars> CarsInitialization()
            {
                Cars DaewooLanos = new Cars("Daewoo", "Lanos", 2008, 200, true);
                Cars Honda = new Cars("Honda", "Civic", 2024, 1000, true);
                Cars Mazda = new Cars("Mazda", "Miata", 2002, 500, true);
                Cars Nissan = new Cars("Nissan", "Skyline R34", 2000, 5000, true);
                Cars Volvo = new Cars("Volvo", "S60", 2010, 2000, true);

                List<Cars> cars = new List<Cars> { Volvo, Mazda, Nissan, Honda, DaewooLanos };
                return cars;
            }

            static public void DisplayCars()
            {

                int index = 0;
                Console.WriteLine("----------------------------------");
                string avability = "";
                foreach (var c in carList)
                {
                    index++;

                    if (c.IsAvaible == true)
                    {
                        avability = "Yes";
                    }
                    else if (c.IsAvaible == false)
                    {
                        avability = "No";
                    }
                    Console.WriteLine($"[{index}]");
                    Console.WriteLine($"Model: {c.Mark} {c.Model} \n Year: {c.Year} \n Price per hour: {c.DrivingCostPerHour} \n Avaible: {avability}");
                    Console.WriteLine("------------------------------");

                }

            }
            static public int BookCar()
            {
                Console.WriteLine("Pick a car");
                int pick = 0;
                while (true)
                {
                    while (true)
                    {
                        if (int.TryParse(Console.ReadLine(), out pick))
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("We dont have this car");
                        }

                    }
                    try
                    {
                        carList[pick - 1].IsAvaible = false;
                        Console.WriteLine($"You picked {carList[pick - 1].Mark} {carList[pick - 1].Model} ");
                        return carList[pick - 1].DrivingCostPerHour;
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                        Console.WriteLine("No such car");

                    }
                }

            }
            static public int Cost(int cost)
            {
                Console.WriteLine("For how many hours do you want to book a car?");
                int hours = 0;

                while (hours <= 0)
                {
                    while (true)
                    {
                        if (int.TryParse(Console.ReadLine(), out hours))
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid value");
                        }

                    }
                    if (hours <= 0)
                    {
                        Console.WriteLine("Invalid value");
                    }
                }


                int finalCost = cost * hours;
                return finalCost;
            }
            static public void AddCar()
            {
                Console.WriteLine("Press A to add new Car");


                string mark;
                string model;
                int year;
                int cost;
                bool avaible = true;
                Console.WriteLine("Input Car Mark");
                mark = Console.ReadLine();
                Console.WriteLine("Input Car Model");
                model = Console.ReadLine();
                Console.WriteLine("Input release year");

                while (true)
                {
                    if (int.TryParse(Console.ReadLine(), out year))
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid value");

                    }

                }
                Console.WriteLine("Input cost per hour");

                while (true)
                {
                    if (int.TryParse(Console.ReadLine(), out cost))
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid value");

                    }

                }

                Cars car = new Cars(mark, model, year, cost, avaible);
                Cars.carList.Add(car);
                
            }
            static public void DeleteCar()
            {

                int indexs;

                Console.WriteLine("Choose car you want to delete");
                CarManagment.DisplayCars();
                Console.WriteLine("Input car index you want to remove");


                while (true)
                {
                    if (int.TryParse(Console.ReadLine(), out indexs))
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid value");

                    }

                }
                indexs = indexs - 1;
                Console.WriteLine($"{carList[indexs].Mark} {carList[indexs].Model} is removed!");
                carList.Remove(carList[indexs]);

            }
        }
    }
}