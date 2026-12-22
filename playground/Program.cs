//Stimulas test




// I could also do this without ref by changing the reuturn type of these methods to be the 
//custom enumeration, and setting the original location in memory to this returned object
void LockItem(ref LockCondition state){
    //If the item is closed, lock it
    if (state == LockCondition.Closed)
    {
        state = LockCondition.Locked;
        Console.WriteLine("The item has been locked succesfully");
        return;
    }

    //otherwise, inform the user its not in a state that can be locked
    else
    {
        Console.WriteLine("The item can not be locked right now, try closing it ");
    }


    }

void UnlockItem(ref LockCondition state)
{
    if (state == LockCondition.Locked) {
        state = LockCondition.Closed;
        Console.WriteLine("The item has been unlocked");
        return;


    }

    else
    {
        Console.WriteLine("The item could not be unlocked");
        return;
    }
}

void openItem(ref LockCondition state)
{

    if(state == LockCondition.Locked)
    {
        Console.WriteLine("The object is locked and cannot be opened");
        return;
    }

    else if( state == LockCondition.Open)
    {
        Console.WriteLine("the object is already open");
        return;
    }

    state = LockCondition.Open;
    Console.WriteLine("The object has been opened succesfully");






}

void CloseItem(ref LockCondition state)
{
    if (state != LockCondition.Open) ;
    {
        Console.WriteLine("The Item is not open, and cannot be closed.");
        return;
    }

    if (state == LockCondition.Open)
    {
        state = LockCondition.Closed;
        Console.WriteLine("The item has been succesfully closed");
        return;
    }




}

void Main()
{
    LockCondition item;
    item = LockCondition.Locked;
    Console.WriteLine("a LockCondition Item has been created");
    Console.WriteLine(item);
    while (true)
    {
        Console.WriteLine($"The item is currently { item}");
       

        Console.WriteLine("Open,Close,Lock,Unlock");
        string choice = Console.ReadLine();



        //Execute the users choice

        if (choice == "Open")
        {
            openItem(ref item);
        }


        if (choice == "Close")
        {
            CloseItem(ref item);
        }


        if (choice == "Lock")
        {
            LockItem(ref item);
        }


        if (choice == "Unlock")
        {
            UnlockItem(ref item);
        }
    }
}
 
 
    



Main();

enum LockCondition { Open, Closed , Locked};


 




