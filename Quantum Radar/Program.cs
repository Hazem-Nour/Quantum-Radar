using System;
using System.Collections.Generic;
using System.Linq;

namespace QuantumRadar
{
    // Models 

    public class CarObservation
    {
        public string PlateNumber { get; set; }
        public DateTime Date { get; set; }
        public string CarType { get; set; } 
        public int Speed { get; set; }
        public bool SeatbeltFastened { get; set; }
    }

    public class Violation
    {
        public string Description { get; set; }
        public decimal Fee { get; set; }
    }

    public class TrafficFine
    {
        public string PlateNumber { get; set; }

        public List<Violation> Violations { get; set; } = new();

        public decimal TotalAmount => Violations.Sum(v => v.Fee);
    }

     //  Rules

    public interface IRule
    {
        Violation Check(CarObservation observation);
    }

    public class TruckSpeedRule : IRule
    {
        public Violation Check(CarObservation observation)
        {
            if (observation.CarType == "Truck" && observation.Speed > 60)
            {
                return new Violation
                {
                    Description = $"Truck speed exceeded 60 (Speed = {observation.Speed})",
                    Fee = 300
                };
            }

            return null;
        }
    }

    public class PrivateCarSpeedRule : IRule
    {
        public Violation Check(CarObservation observation)
        {
            if (observation.CarType == "Private" && observation.Speed > 80)
            {
                return new Violation
                {
                    Description = $"Speed exceeded max allowed 80 (Speed = {observation.Speed})",
                    Fee = 300
                };
            }

            return null;
        }
    }

    public class SeatbeltRule : IRule
    {
        public Violation Check(CarObservation observation)
        {
            if (!observation.SeatbeltFastened)
            {
                return new Violation
                {
                    Description = "Seatbelt not fastened",
                    Fee = 100
                };
            }

            return null;
        }
    }

    // Radar

    public class Radar
    {
        private readonly List<IRule> rules;
        private readonly List<TrafficFine> fines = new();

        public Radar(List<IRule> rules)
        {
            this.rules = rules;
        }

        public void Process(CarObservation observation)
        {
            var fine = new TrafficFine
            {
                PlateNumber = observation.PlateNumber
            };

            foreach (var rule in rules)
            {
                var violation = rule.Check(observation);

                if (violation != null)
                    fine.Violations.Add(violation);
            }

            if (fine.Violations.Any())
                fines.Add(fine);
        }

        public void PrintFines()
        {
            foreach (var fine in fines)
            {
                Console.WriteLine("-------------------------------------");
                Console.WriteLine($"Traffic fine for car {fine.PlateNumber}");
                Console.WriteLine($"Total amount: {fine.TotalAmount} EGP");
                Console.WriteLine("Violations:");

                foreach (var violation in fine.Violations)
                {
                    Console.WriteLine($"- {violation.Description} : {violation.Fee} EGP");
                }

                Console.WriteLine();
            }
        }

        public void PrintPlateNumbers()
        {
            Console.WriteLine("\n========== All Fines ==========");

            foreach (var fine in fines)
            {
                Console.WriteLine($"{fine.PlateNumber} ---> {fine.TotalAmount} EGP");
            }
        }

        public void PrintViolationStatistics()
        {
            Console.WriteLine("\n========== Violated Rules ==========");

            var statistics = fines
                .SelectMany(f => f.Violations)
                .GroupBy(v => v.Description);

            foreach (var group in statistics)
            {
                Console.WriteLine($"{group.Key} : {group.Count()}");
            }
        }
    }

    // Main

    class Program
    {
        static void Main(string[] args)
        {
            var rules = new List<IRule>
            {
                new TruckSpeedRule(),
                new PrivateCarSpeedRule(),
                new SeatbeltRule()
            };

            var radar = new Radar(rules);

            var observations = new List<CarObservation>
            {
                new CarObservation
                {
                    PlateNumber = "ABC1234",
                    Date = DateTime.Now,
                    CarType = "Private",
                    Speed = 94,
                    SeatbeltFastened = false
                },

                new CarObservation
                {
                    PlateNumber = "TRK555",
                    Date = DateTime.Now,
                    CarType = "Truck",
                    Speed = 75,
                    SeatbeltFastened = true
                },

                new CarObservation
                {
                    PlateNumber = "CAR111",
                    Date = DateTime.Now,
                    CarType = "Private",
                    Speed = 70,
                    SeatbeltFastened = true
                },

                new CarObservation
                {
                    PlateNumber = "CAR222",
                    Date = DateTime.Now,
                    CarType = "Private",
                    Speed = 90,
                    SeatbeltFastened = false
                }
            };

            foreach (var observation in observations)
            {
                radar.Process(observation);
            }

            radar.PrintFines();

            radar.PrintPlateNumbers();

            radar.PrintViolationStatistics();

            Console.ReadKey();
        }
    }
}