class Management
{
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
    public enum Status
    {
        CheckingOut18,
        CheckingOutNot18, 
        Using,
        Idle,
        Broke,
        Shutdown
    }
}