Management Management = new Management(0.75f, 0.75f, 0.5f, 2, 2, 1.25f, 4, 4.25f, 3.75f, 1.5f, 3.25f, 2.5f, 5, 2.5f, 1.75f);
Status status = Status.Idle;
string temp;
int bar;
float cost = 0;
List<string> cart = new List<string>();
while (status == Status.Idle)
{
    cart.Clear();
    status = Status.Using;
    Console.WriteLine("Welcome To Corney's Cornerstore!\nScan The Items, Type Pay To Purchase Them, Type Help For A List Of Commands, And Press Enter To Put In A Command Or Item!\n");
    while (status == Status.Using)
    {
        temp = Console.ReadLine();
        if (int.TryParse(temp, out bar))
        {
            cart.Add(Management.getItem(bar));
        }
        else if (temp.Contains("Pay") || temp.Contains("pay"))
        {
            status = Management.checkOut(temp, cart);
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
    if (status == Status.CheckingOut18 || status == Status.CheckingOutNot18)
    {
        cost = Management.sumCart(cart);
        Console.WriteLine("You Owe $" + cost, "Enter Your Credit Card Number To Pay");
        temp = Console.ReadLine();
        while (status == Status.CheckingOut18 || status == Status.CheckingOutNot18)
        {
            Management.tryPay(temp);
        }
        if (Management.status != Status.DecliningPayment)
        {
            cost = 0;    
            status = Status.Idle;
        }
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