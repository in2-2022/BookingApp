using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xaml.Schema;
using BookingApp.Model;
using BookingApp.Serializer;

namespace BookingApp.Model
{
    public class Visitor : ISerializable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }

        public Visitor() { }

        public Visitor(string name, string surname, int age)
        {
            Name = name;
            Surname = surname;
            Age = age;
        }


        public Visitor(string[] values)
        {
            FromCSV(values);
        }

        public string[] ToCSV()
        {
            string[] csvValues =
            {
                Id.ToString() ?? "",
                Name ?? "",
                Surname ?? "",
                Age.ToString() ?? ""
            };

            return csvValues;
        }

        public void FromCSV(string[] values)
        {
            if (values.Length < 4)
            {
                throw new ArgumentException("Invalid CSV format: Insufficient elements");
            }

            Id = Convert.ToInt32(values[0]);
            Name = values[1];
            Surname = values[2];
            Age = Convert.ToInt32(values[3]);
        }

        public override string ToString() => $"{Name}-{Surname}-{Age}";
    }
}