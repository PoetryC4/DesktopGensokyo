// Optional v1 archive extension. A completed purchase is the smallest durable
// unit. Interrupting a trade before the goods change hands never credits it.
internal sealed class ShopAccount
{
    public int Revenue {get;set;}
    public int Gifts {get;set;}
    public Dictionary<int,int> Visits {get;set;}=[];
    [System.Text.Json.Serialization.JsonIgnore]
    public int Units=>Visits.Values.Sum();

    public int Due(int customer,int price)=>(Visits.GetValueOrDefault(customer)+1)%3==0?0:price;
    public int Sell(int customer,int price)
    {
        int charge=Due(customer,price);
        Visits[customer]=Visits.GetValueOrDefault(customer)+1;
        if(charge==0)Gifts++;
        Revenue+=charge;return charge;
    }
    internal bool Valid(StallSpec spec)=>Visits!=null && Visits.All(kv=>kv.Key>=0 && kv.Key<Roster.Count &&
        kv.Key!=spec.Owner && kv.Value is >0 and <100000) && Gifts==Visits.Values.Sum(v=>v/3) &&
        Revenue==(Units-Gifts)*spec.Price;
}

internal sealed class VillageLedger
{
    public Dictionary<string,ShopAccount> Shops {get;set;}=[];
    public Dictionary<string,int> Seen {get;set;}=[];
    public DateTime? Weekend {get;set;}
    public DateTime? Occasion {get;set;}
    public string? LastFair {get;set;}
    public string? LastShop {get;set;}
    public string? LastAnimal {get;set;}
    public VillageLedger Sanitized()
    {
        VillageLedger clean=new(){Weekend=Weekend,Occasion=Occasion,LastFair=LastFair,
            LastAnimal=LastAnimal,LastShop=LastShop};
        foreach(var s in StallBook.All)
            if(Shops?.GetValueOrDefault(s.Key) is { } ledger && ledger.Valid(s))clean.Shops.Add(s.Key,ledger);
        foreach(var f in FaunaBook.All)
            if(Seen?.GetValueOrDefault(f.Key) is >0 and <100000000)clean.Seen.Add(f.Key,Seen[f.Key]);
        return clean;
    }
    public ShopAccount Counter(string key)
    {
        if(!Shops.TryGetValue(key,out var ledger))Shops[key]=ledger=new();
        return ledger;
    }
    public FairSpec? Due(DateTime local,Random rng)
    {
        bool weekend=local.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
        if(weekend && Weekend?.Date!=local.Date)return FairBook.All[0];
        if(Occasion?.Date==local.Date)return null;
        var plan=FairBook.Pick(local,rng,false);
        // Alternate seasonal outings where the calendar offers a choice.
        if(plan!=null && plan.Key==LastFair)
            return FairBook.All.FirstOrDefault(f=>f.Key!=plan.Key && f.When==plan.When)??plan;
        return plan;
    }
    public void Attend(FairSpec s,DateTime local)
    {
        if(s.Key=="shrine")Weekend=local;
        else {Occasion=local;LastFair=s.Key;}
    }
}
