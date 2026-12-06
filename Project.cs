
public class Product
{
    public string Name {get; set;}
    public double Price {get; set;}
    public int Quantity {get; set;}
    public List<string> Reviews =[];
    bool IsAvailable ;
     const double VateRate= 0.12;

     public Product (string N, double P, int Q )
    {
        Name = N;
        Price = P; 
        Quantity = Q;

    }
    public void Sell (int count)
    {
         if (Quantity<count) System.Console.WriteLine("Not enough products");
         else
        {
            Quantity = Quantity-count;

        }

        if(Quantity ==0)
        {
            IsAvailable = false;
        }
        else
        {
            IsAvailable = true ;
        }
    }
    public void AddStock(int count)
    {
        Quantity =Quantity + count;
       IsAvailable = true;
    }
    public void AddReview (string text)
    {
        Reviews.Add(text);
    }
    public double GetPriceWithVat()
    {
        return Price = Price + Price * VateRate;
    }


}