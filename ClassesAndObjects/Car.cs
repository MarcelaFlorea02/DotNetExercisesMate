using System;
using System.Collections.Generic;
using System.Text;

namespace ClassesAndObjects
{
    internal class Car
    {
        //field 
        private string model;

        //property 
        public string Model
        {
            get
            {
                return model;
            }
            set
            {
                model = value;
            }
        }

        //auto implemented property 
        public int Speed { get; set; }

        //constructor 
        public Car()
        {
        }

        //constructor with parameters 
        public Car(string m, int s)
        {
            Model = m;
            Speed = s;
        }

        //constructor with one parameter 
        public Car(string model) : this(model, 40)
        {
        }

        //method 
        public void AccSpeed(int speedIncrement)
        {
            Speed = Speed + speedIncrement;
        }

    }
}
