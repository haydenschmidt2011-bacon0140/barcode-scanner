Management Prices = new Management(0.75f, 0.75f, 0.5f, 2, 2, 1.25f, 4, 4.25f, 3.75f, 1.5f, 3.25f, 2.5f, 5, 2.5f, 1.75f);
Status status = Status.Idle;
string temp;
int bar;
float cost = 0;
while (status == Status.Idle)
{
    List<string> cart = new List<string>();
    status = Status.Using;
    Console.WriteLine("Welcome To Corney's Cornerstore!\nScan The Items, Type Pay To Purchase Them, Type Help For A List Of Commands, And Press Enter To Put In A Command Or Item!\n");
    while (status == Status.Using)
    {
        temp = Console.ReadLine();
        if (int.TryParse(temp, out bar))
        {
            bar /= 10000;
            switch(bar)
            {
                case 12902789:
                    cart.Add("Raspberry");
                    break;
                case 12902048:
                    cart.Add("Strawberry");
                    break;
                case 12902463:
                    cart.Add("Raisels");
                    break;
                case 34782347:
                    cart.Add("Chocolate Ice Cream");
                    break;
                case 34785892:
                    cart.Add("Vanilla Ice Cream");
                    break;
                case 34782932:
                    cart.Add("Ice Cream Sandwich");
                    break;
                case 56565289:
                    cart.Add("Hamburger");
                    break;
                case 56562363:
                    cart.Add("Taco");
                    break;
                case 56569834:
                    cart.Add("Hotdog");
                    break;
                case 78343495:
                    cart.Add("Pepsi");
                    break;
                case 78349034:
                    cart.Add("Big Gulp");
                    break;
                case 78342839:
                    cart.Add("Beer");
                    break;
                case 90129020:
                    cart.Add("Lottery Ticket");
                    break;
                case 90129025:
                    cart.Add("Lighter");
                    break;
                case 90129234:
                    cart.Add("Mints");
                    break;
                default:
                    Console.WriteLine("Item Not Found");
                    break;
            }
        }
        else
        {
            if (temp.Contains("Pay") || temp.Contains("pay"))
            {
                if (cart.Contains("Beer"))
                {
                    Console.WriteLine("Scan Your ID To Purchase Alcohol");
                    temp = Console.ReadLine();
                    if (temp == "285904205839")
                    {
                        status = Status.CheckingOut18;
                    }
                    else
                    {
                        foreach (string x in cart)
                        {
                            int counter = 0;
                            if (x == "Beer")
                            {
                                cart.RemoveAt(counter);
                            }
                        }
                        status = Status.CheckingOutNot18;
                    }
                } 
                else
                {
                    status = Status.CheckingOutNot18;
                }
            }
            else if (temp.Contains("help") || temp.Contains("Help"))
        {
            Console.WriteLine("\tFor Customers:\nTo Report A Malfunction, Type /broke\nTo Clear The Cart, Type /clear\nTo Remove The Last Item Scanned, Type /remove\nTo View The Cart, Type /view\n\n\tFor Management:\nTo Shutdown The System, Type /shutdown\n");
        }
        else if (temp.Contains("/broke") || temp.Contains("/Broke"))
        {
            status = Status.Broke;
        }
        else if (temp.Contains("/clear") || temp.Contains("/Clear"))
        {
            cart.Clear();
            Console.Clear();
            Console.WriteLine("Welcome To Corney's Cornerstore!\nScan The Items, Type Pay To Purchase Them, Type Help For A List Of Commands, And Press Enter To Put In A Command Or Item!\n");
        }
        else if (temp.Contains("/remove") || temp.Contains("/Remove"))
        {
            cart.RemoveAt(cart.Count - 1);
        }
        else if (temp.Contains("/view") || temp.Contains("/View"))
        {
            Console.WriteLine(string.Join(", ", cart));
        }
        else if (temp.Contains("/shutdown") || temp.Contains("/Shutdown"))
        {
            Console.WriteLine("Scan/Enter The Management Code");
            temp = Console.ReadLine();
            if (temp == "156329614470")
            {
                status = Status.Shutdown;
            }
            }
            else
            {
                Console.WriteLine("Invalid Input");
            }
        }
    }
    if (status == Status.CheckingOut18 || status == Status.CheckingOutNot18)
    {
        foreach (string x in cart)
        {
            if (x == "Beer")
            {
                cost += Prices.beer;
            }
            if (x == "Big Gulp")
            {
            cost += Prices.bigGulp;
            }
            if (x == "Chocolate Ice Cream")
            {
                cost += Prices.chocolateIceCream;
            }
            if (x == "Hamburger")
            {
                cost += Prices.hamburger;
            }
            if (x == "Hot Dog")
            {
                cost += Prices.hotdog;
            }
            if (x == "Ice Cream Sandwich")
            {
                cost += Prices.iceCreamSandwich;
            }
            if (x == "Lighter")
            {
                cost += Prices.lighter;
            }
            if (x == "Lottery Ticket")
            {
                cost += Prices.lotteryTicket;
            }
            if (x == "Mints")
            {
                cost += Prices.mints;
            }
            if (x == "Pepsi")
            {
                cost += Prices.pepsi;
            }
            if (x == "Raisels")
            {
                cost += Prices.raisels;
            }
            if (x == "Raspberry")
            {
                cost += Prices.raspberry;
            }
            if (x == "Strawberry")
            {
                cost += Prices.strawberry;
            }
            if (x == "Taco")
            {
                cost += Prices.taco;
            }
            if (x == "Vanilla Ice Cream")
            {
                cost += Prices.vanillaIceCream;
            }
        }
    Console.WriteLine("You Owe $" + cost);
    Console.Clear();
    cart.Clear();
    cost = 0;    
    status = Status.Idle;
    }
}
if (status == Status.Broke)
{
    Console.WriteLine("Waiting To Be Fixed...");
}
else if (status == Status.Shutdown)
{
    Console.WriteLine("Shutting Down...");
}
else
{
    Console.WriteLine("Error 0\nManagement.Status.Unknown ---> System Needs Reboot...");
}