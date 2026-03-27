class Management
{
    public Status status;
    public float raspberry, strawberry, raisels, chocolateIceCream, vanillaIceCream, iceCreamSandwich, hamburger, taco, hotdog, pepsi, bigGulp, beer, lotteryTicket, lighter, mints;
    public Management (float rasp, float strb, float rais, float CIC, float VIC, float ICS, float hamb, float taco, float hotd, float psi, float big, float beer, float ltkt, float light, float mint)
    {
        this.raspberry = rasp;
        this.strawberry = strb;
        this.raisels = rais;
        this.chocolateIceCream = CIC;
        this.vanillaIceCream = VIC;
        this.iceCreamSandwich = ICS;
        this.hamburger = hamb;
        this.taco = taco;
        this.hotdog = hotd;
        this.pepsi = psi;
        this.bigGulp = big;
        this.beer = beer;
        this.lotteryTicket = ltkt;
        this.lighter = light;
        this.mints = mint;
    }
    public string getItem(int barcode)
    {
        int bar = barcode / 10000;
        switch (bar)
        {
            case 12902789: return "Raspberry";
            case 12902048: return "Strawberry";
            case 12902463: return "Raisels";
            case 34782347: return "Chocolate Ice Cream";
            case 34785892: return "Vanilla Ice Cream";
            case 34782932: return "Ice Cream Sandwich";
            case 56565289: return "Hamburger";
            case 56562363: return "Taco";
            case 56569834: return "Hotdog";
            case 78343495: return "Pepsi";
            case 78349034: return "Big Gulp";
            case 78342839: return "Beer";
            case 90129020: return "Lottery Ticket";
            case 90129025: return "Lighter";
            case 90129234: return "Mints";
            default:       return "Null";
        }
    }
    public float sumCart(List <string> cart)
    {
        float total = 0;
        foreach (string item in cart)
        {
            switch (item)
            {
                case "Raspberry": total += this.raspberry; break;
                case "Strawberry": total += this.strawberry; break;
                case "Raisels": total += this.raisels; break;
                case "Chocolate Ice Cream": total += this.chocolateIceCream; break;
                case "Vanilla Ice Cream": total += this.vanillaIceCream; break;
                case "Ice Cream Sandwich": total += this.iceCreamSandwich; break;
                case "Hamburger": total += this.hamburger; break;
                case "Taco": total += this.taco; break;
                case "Hotdog": total += this.hotdog; break;
                case "Pepsi": total += this.pepsi; break;
                case "Big Gulp": total += this.bigGulp; break;
                case "Beer": total += this.beer; break;
                case "Lottery Ticket": total += this.lotteryTicket; break;
                case "Lighter": total += this.lighter; break;
                case "Mints": total += this.mints; break;
            }
        }
        return total;
    }
    public Status checkOut(string temp, List<string> cart)
    {
        if (cart.Contains("Beer"))
        {
            Console.WriteLine("Scan Your ID To Purchase Alcohol");
            temp = Console.ReadLine();
            if (temp == "285904205830")
            {
                return Status.CheckingOut18;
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
                return Status.CheckingOutNot18;
            }
        } 
        else
        {
            return Status.CheckingOutNot18;
        }
    }
    public void tryPay(string temp)
    {
        int bar = 0;
        if (int.TryParse(temp, out bar))
        {
            if (temp == "395028573026")
            {
                Console.WriteLine("Payment Accepted, Thank You For Shopping At Corney's Cornerstore!");
                Console.Clear();
            }
            else if (temp == "/Decline" || temp == "/decline")
            {
                Console.WriteLine("Payment Terminated. Please Wait For A Member To Grab Your Item's And Have A Nice Day!");
                status = Status.DecliningPayment;
            }
            else
            {
                Console.WriteLine("Payment Declined, Please Try Again");
            }
        }
    }
}