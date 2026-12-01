using Structures_Enumerations;

Train[] trains = new Train[8]; 

for (int i = 0; i < trains.Length; i++)
{
    trains[i].set_train();
}

Train.print_train(trains);