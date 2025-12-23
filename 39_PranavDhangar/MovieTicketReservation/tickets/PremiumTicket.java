package tickets;

public class PremiumTicket  extends Ticket{

    public PremiumTicket(int tickid, String name, int seat, double price) {
        super(tickid, name, seat, price);
   
    }

    public double discount(int numberTics){
        super.setPrice(super.getPrice() + 200);
        double discountedPrice = 0;
        if(numberTics > 3){
             discountedPrice = super.getPrice() * 0.08 * numberTics;
    
        }
        return super.getPrice() + discountedPrice;
    
       }
    
}
