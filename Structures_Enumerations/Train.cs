using System;
using System.Collections.Generic;
using System.Text;

namespace Structures_Enumerations
{
    public struct Train
    {
        public string point_name;
        public int train_number;
        public string departure_time;

        public Train(string point_name, int train_number, string departure_time)
        {
            this.point_name = point_name;
            this.train_number = train_number;
            this.departure_time = departure_time;
        }

        public void set_train()
        {
            Console.Write("Enter point name: ");
            point_name = Console.ReadLine();
            Console.Write("Enter train number: ");
            train_number = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter departure time(like 12am or 4pm...): ");
            departure_time = Console.ReadLine();
        }

        public static void print_train(Train[] trains)
        {
            bool isFounded = false;
            int train_num = -1;
            Console.WriteLine("Enter train number: ");
            train_num = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < trains.Length; i++)
            {
                if (train_num == trains[i].train_number)
                {
                    Console.Write($"Point name: {trains[i].point_name}\nTrain number: {trains[i].train_number}\nDeparture time: {trains[i].departure_time}");
                    isFounded = true;
                }
            }
            if (!isFounded)
                Console.WriteLine("Error");
        }
    }
}