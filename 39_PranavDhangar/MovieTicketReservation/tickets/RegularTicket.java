package tickets;

public class RegularTicket extends Ticket{

    public RegularTicket(int tickid, String name, int seat, double price) {
        super(tickid, name, seat, price);
     
    }
    
   public double discount(int numberTics){
  
    double discountedPrice = 0;
    if(numberTics > 5){
         discountedPrice = super.getPrice() * 0.06 * numberTics;  

    }
    return super.getPrice() + discountedPrice;

   }
}
