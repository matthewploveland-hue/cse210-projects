using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Reflection.PortableExecutable;
class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("742 Birchwood Ave, Apt 4B", "Denver", "CO", 80202, "United States of America");
        Address address2 = new Address("1850 Barton Springs Rd", "Austin", "TX", 78704, "United States of America");
        Address address3 = new Address("419 NW Flanders St", "Portland", "OR", 97209, "United States of America");
        OutdoorGathering outdoorGathering = new OutdoorGathering("Burgers and Books", "In this event we will have a cookout-bookclub mix!", "March 30, 2029", "5:30 PM", address1, "Cloudy, 56 Degrees F");
        Lecture lecture = new Lecture("Corporate Strategy Masterclass", "Learn from the serial entrepreneur, Billy Bob!", "November 11th, 2027", "10:00 AM", address2, "Billy Bob", 58);
        Reception reception = new Reception("Matthew and Mia's Reception", "Come, celebrate this couple with us!", "December 27th, 2024", "6:00 PM", address3, "mploveland@outlook.com");

        //OutdoorGathering Info
        Console.WriteLine(outdoorGathering.DisplayStandardDetails());
        Console.WriteLine("~~~");
        Console.WriteLine(outdoorGathering.DisplayFullDetails());
        Console.WriteLine("~~~");
        Console.WriteLine(outdoorGathering.DisplaySimpleDetails());
        Console.WriteLine();
        Console.WriteLine();
        //Lecture Info
        Console.WriteLine(lecture.DisplayStandardDetails());
        Console.WriteLine("~~~");
        Console.WriteLine(lecture.DisplayFullDetails());
        Console.WriteLine("~~~");
        Console.WriteLine(lecture.DisplaySimpleDetails());
        Console.WriteLine();
        Console.WriteLine();
        //Reception Info
        Console.WriteLine(reception.DisplayStandardDetails());
        Console.WriteLine("~~~");
        Console.WriteLine(reception.DisplayFullDetails());
        Console.WriteLine("~~~");
        Console.WriteLine(reception.DisplaySimpleDetails());
        Console.WriteLine();
        Console.WriteLine();

    }

}