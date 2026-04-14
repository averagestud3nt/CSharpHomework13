using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class ClassWorkWork17
    {
        static int OverallDaysPassed(Phone phone)
        {
            return ((phone.ReleaseDate.Month * 30) + phone.ReleaseDate.Day + (365 * phone.ReleaseDate.Year));
        }
        static void Main(string[] args)
        {
            // # 1

            //string[] countries1 = { "USA", "Britain", "Ukraine", "USA" };
            //string[] countries2 = { "Spain", "Britain", "France" };

            //var result1 = countries1.Except(countries2);
            //foreach (var item in result1)
            //{
            //    Console.Write($"{item} ");
            //}
            //Console.WriteLine();

            //var result2 = countries1.Intersect(countries2);
            //foreach (var item in result2)
            //{
            //    Console.Write($"{item} ");
            //}
            //Console.WriteLine();

            //var result3 = countries1.Union(countries2);
            //foreach (var item in result3)
            //{
            //    Console.Write($"{item} ");
            //}
            //Console.WriteLine();

            //Console.WriteLine("Before Distinct:");
            //foreach (var item in countries1)
            //{
            //    Console.Write($"{item} ");
            //}
            //Console.WriteLine();
            //var result4 = countries1.Distinct();
            //Console.WriteLine("After Distinct:");
            //foreach (var item in result4)
            //{
            //    Console.Write($"{item} ");
            //}
            //Console.WriteLine();

            // # 2

            //List<Device> devices1 = new List<Device>
            //{
            //    new Device("Galaxy A25","Samsung", 10000),
            //    new Device("Pixel10","Goolge", 20000),
            //    new Device("Iphone15","Apple", 30000),
            //};

            //List<Device> devices2 = new List<Device>
            //{
            //    new Device("Galaxy A19","Samsung", 9000),
            //    new Device("Pixel10","Goolge", 20000),
            //    new Device("Iphone9","Apple", 13400),
            //};

            //var result1 = devices1.Except(devices2);
            //foreach (var item in result1)
            //{
            //    Console.WriteLine($"{item}");
            //}
            //Console.WriteLine();

            //var result2 = devices1.Intersect(devices2);
            //foreach (var item in result2)
            //{
            //    Console.WriteLine($"{item}");
            //}
            //Console.WriteLine();

            //var result3 = devices1.Union(devices2);
            //foreach (var item in result3)
            //{
            //    Console.WriteLine($"{item}");
            //}
            //Console.WriteLine();

            // # 3

            //List<Phone> phones = new List<Phone>
            //{
            //    new Phone("A10","Samsung",40,new Date(10,2,2022)),
            //    new Phone("A10","Samsung",100,new Date(20,8,2024)),
            //    new Phone("Iphone10","Apple",500,new Date(8,4,2010)),
            //    new Phone("Pixel10","Microsoft",800,new Date(9,10,2007)),
            //    new Phone("Iphone10","Aplle",600,new Date(21,9,2009))
            //};

            //var Result1 = phones.Count;

            //Console.WriteLine(Result1);

            //Console.WriteLine();

            //var Result2 = phones.Count(x => x.Price > 100);

            //Console.WriteLine(Result2);

            //Console.WriteLine();

            //var Result3 = phones.Count(x => x.Price > 400 && x.Price < 700);

            //Console.WriteLine(Result3);

            //Console.WriteLine();

            //var Result4 = phones.Count(x => x.Producer == "Apple");

            //Console.WriteLine(Result4);

            //Console.WriteLine();

            //var Result5 = phones.MinBy(x => x.Price);

            //Console.WriteLine(Result5);

            //Console.WriteLine();

            //var Result6 = phones.MaxBy(x => x.Price);

            //Console.WriteLine(Result6);

            //Console.WriteLine();

            //var Result7 = phones.MinBy(x => OverallDaysPassed(x));

            //Console.WriteLine(Result7);

            //Console.WriteLine();

            //var Result8 = phones.MaxBy(x => OverallDaysPassed(x));

            //Console.WriteLine(Result8);

            //Console.WriteLine();

            //var Result9 = phones.Average(x => x.Price);

            //Console.WriteLine(Result9);

            //Console.WriteLine();

            //// # 4

            //var Result10 = phones.OrderBy(x => x.Price).Reverse().Take(5);

            //foreach (var item in Result10)
            //{
            //    Console.WriteLine(item);
            //}

            //Console.WriteLine();

            //var Result11 = phones.OrderBy(x => x.Price).Take(5);

            //foreach (var item in Result11)
            //{
            //    Console.WriteLine(item);
            //}

            //Console.WriteLine();

            //var Result12 = phones.OrderBy(x => OverallDaysPassed(x)).Take(3);

            //foreach (var item in Result12)
            //{
            //    Console.WriteLine(item);
            //}

            //Console.WriteLine();

            //var Result13 = phones.OrderBy(x => OverallDaysPassed(x)).Reverse().Take(3);

            //foreach (var item in Result13)
            //{
            //    Console.WriteLine(item);
            //}

            //// # 5

            //Console.WriteLine();

            //var Result14 = from item in phones
            //               group item by item.Producer into item
            //               select new { Name = item.Key, Count = item.Count()};

            
            //foreach (var item in Result14)
            //{
            //    Console.WriteLine(item.Name + " - " + item.Count );
            //}

            //Console.WriteLine();

            //var Result15 = from item in phones
            //               group item by item.Name into item
            //               select new { Name = item.Key, Count = item.Count()};


            //foreach (var item in Result15)
            //{
            //    Console.WriteLine(item.Name + " - " + item.Count);
            //}

            //Console.WriteLine();

            //var Result16 = from item in phones
            //               group item by item.ReleaseDate.Year into item
            //               select new { Name = item.Key, Count = item.Count() };


            //foreach (var item in Result16)
            //{
            //    Console.WriteLine(item.Name + " - " + item.Count);
            //}
        }
    }

    //public class Device
    //{
    //    public string Name { get; set; }
    //    public string Producer { get; set; }
    //    public int Cost { get; set; }

    //    public Device(string name, string producer, int cost)
    //    {
    //        Name = name;
    //        Producer = producer;
    //        Cost = cost;
    //    }

    //    public override string ToString()
    //    {
    //        return $"Name: {Name}, Producer: {Producer}, Cost: {Cost}";
    //    }

    //    public override bool Equals(object? obj)
    //    {
    //        return obj is Device device &&
    //               Name == device.Name &&
    //               Producer == device.Producer &&
    //               Cost == device.Cost;
    //    }

    //    public override int GetHashCode()
    //    {
    //        return HashCode.Combine(Name, Producer, Cost);
    //    }
    //}

    //public struct Date
    //{
    //    public int Day { get; set; }
    //    public int Month { get; set; }
    //    public int Year { get; set; }
    //    public Date(int day, int month, int year)
    //    {
    //        this.Day = day;
    //        this.Month = month;
    //        this.Year = year;
    //    }
    //}

    //public class Phone
    //{
    //    public string Name { get; set; }
    //    public string Producer { get; set; }
    //    public int Price { get; set; }
    //    public Date ReleaseDate { get; set; }

    //    public Phone(string name, string producer, int price, Date releaseDate)
    //    {
    //        Name = name;
    //        Producer = producer;
    //        Price = price;
    //        ReleaseDate = releaseDate;
    //    }

    //    public override string ToString()
    //    {
    //        return $"Name: {Name}, Producer: {Producer}, Price: {Price}, Release Date: {ReleaseDate.Day}/{ReleaseDate.Month}/{ReleaseDate.Year}";
    //    }
    //}
}
