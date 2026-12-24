sealed partial class Colony
{
    sealed class PopUp(StallSpec shop,Rectangle area,bool demo,bool automatic,bool right,int stock) : DayScene(area,demo,automatic)
    {
        internal readonly StallSpec Shop=shop;
        readonly Point center=Snap(new(automatic?(right?area.Right-182:area.Left+182):area.Left+area.Width/2,
            automatic?area.Bottom-18:area.Top+area.Height*3/4));
        public static bool Fits(Rectangle a)=>a.Width>=384 && a.Height>=252;
        public Rectangle Footprint=>new(center.X-172,center.Y-178,344,194);
        Pet? owner,buyer;
        readonly List<int> served=[];
        int waiting=-1,queued=-1;
        double waitFor;
        bool stocked,gift;
        internal bool CoinsVisible=>Layer(1).Visible;
        public int Left {get;private set;}=stock;
        public int Income {get;private set;}
        public int Sold=>served.Count;
        public int Customer=>buyer?.Id??waiting;
        public override string Status=>Prefix+Shop.Name+$" · {Shop.Goods} {Shop.Price} 文　余 {Left}　已售 {Sold}　入账 {Income} 文\n"+
            (Phase switch{0=>"搭摊",1=>"候客",2=>gift?"赠送 · 本单免单":"交货",_=>"打烊"})+
            (Customer>=0?" · "+People(Customer):"")+(queued>=0?"　下一位 "+People(queued):"")+"　"+Shop.Lines[Phase];

        public string Restock()
        {
            if(Sample || Phase==3 || stocked)return "仅正式营业时可补货一次";
            stocked=true;Left+=2;
            return "已添两份 · "+Status;
        }
        public string Invite(Colony c,int id)
        {
            if(Sample || Phase==3 || Left<=(Customer>=0?1:0))return "没有空着的份额了，可在正式营业期间补货一次";
            if(queued>=0)return "已留一份给"+People(queued);
            if(id<0 || id==Shop.Owner || id==Customer || c.pets.Any(p=>p.Id==id && !p.Leaving))
                return "请指定一位尚未到场的顾客，例如 shop guest 灵梦";
            queued=id;
            return "已留一份"+Shop.Goods+"给"+People(id);
        }
        int NextBuyer(Colony c)
        {
            if(queued>=0){int id=queued;queued=-1;return id;}
            if(Sample)return Shop.Fans[0];
            bool Absent(int id)=>id!=Shop.Owner && c.pets.All(p=>p.Id!=id) && !served.Contains(id);
            var fans=Shop.Fans.Where(Absent).ToArray();
            var pool=fans.Length>0 && c.villageRng.Next(4)>0?fans:Roster.Ids.Where(Absent).ToArray();
            return pool[c.villageRng.Next(pool.Length)];
        }
        void Sell(Colony c)
        {
            int id=buyer!.Id;
            served.Add(id);Left--;
            int price=Sample?Shop.Price:c.Ledger.Counter(Shop.Key).Sell(id,Shop.Price);
            Income+=price;
            if(!Sample)
            {
                c.Ledger.LastShop=Shop.Key;
                string detail=price>0?$"{People(id)}付了{price}文，接过{Shop.Goods}。":
                    $"{People(id)}集齐三枚印章，店主送了一份{Shop.Goods}。";
                c.gazette.Record(new(c.localTime,"市集",Shop.Name,detail+Shop.Lines[2],[Shop.Owner,id],VillageCels.Goods(Shop.Key)));
            }
            Unbind(buyer);
            buyer.F.Depart();buyer=null;waiting=-1;
            waitFor=c.villageRng.Next(6,12);
            Next(Left==0?3:1);
        }
        public override bool Run(Colony c,double dt)
        {
            owner??=Seat(c,Shop.Owner,new(center.X-128,center.Y));
            if(owner==null)return false;
            if(Phase==1)
            {
                if(Age>=waitFor || queued>=0 && Age>=1.2)
                {
                    if(waiting<0)waiting=NextBuyer(c);
                    buyer=Seat(c,waiting,new(center.X+128,center.Y));
                    if(buyer!=null)
                    {
                        // Quote without creating a ledger entry. Only a finished handover earns a stamp.
                        gift=!Sample && c.Ledger.Shops.GetValueOrDefault(Shop.Key)?.Due(buyer.Id,Shop.Price)==0;
                        Next(2);
                    }
                }
                if(Phase==1)
                {
                    Age+=dt;Beat=(int)(Age*(Sample?10:4))%32;
                    owner.F.PlayCue(VillageScore.Counter(Shop,center,true,1,Beat));return false;
                }
            }
            bool end=Advance(dt,Sample?3.2:Phase==2?4.8:4);
            owner.F.PlayCue(VillageScore.Counter(Shop,center,true,Phase,Beat));
            buyer?.F.PlayCue(VillageScore.Counter(Shop,center,false,Phase,Beat));
            if(!end)return false;
            if(Phase==3)return true;
            if(Phase==2)Sell(c);
            else {Next(1);waitFor=Sample?1.8:c.villageRng.Next(4,9);}
            return false;
        }
        public override void Present()
        {
            if(owner==null)return;
            Backdrop(VillageCels.Stall(Shop.Key,Phase),center,new(120,160),Frame);
            if(Phase==2)
            {
                Layer(0).Present(VillageCels.Goods(Shop.Key),Frame,VillageScore.Payment(center,Beat,false),new(32,28));
                if(!gift && Beat is >=10 and <=28)
                    Layer(1).Present(VillageCels.Change,Beat%8,VillageScore.Payment(center,Beat,true),new(16,16));
                else Layer(1).Hide();
            }
            else {Layer(0).Hide();Layer(1).Hide();}
        }
        public override void Finish(Colony c)
        {
            c.gazette.Record(new(c.localTime,Sample?"试映":"市集",Shop.Name+"打烊",
                Shop.Lines[3]+$"　售出{Sold}份{Shop.Goods}，共收{Income}文。",
                [Shop.Owner],VillageCels.Goods(Shop.Key)));
        }
    }
}
