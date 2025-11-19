using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.cs.Models.cs
{
    public abstract class Media
    {
        private string _title;
        private int _year;

        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Title boş ola bilməz!");
                _title = value;

            }

        }
        public int Year
        {
            get => _year;
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("İl mənfi ola bilməz!");
                    return;
                }
                if (value > 2025)
                {
                    Console.WriteLine("İl 2025-dən çox ola bilməz!");
                    return;
                }
                _year = value;





            }   

        }
        public abstract void DisplayInfo();





    }
}


        
