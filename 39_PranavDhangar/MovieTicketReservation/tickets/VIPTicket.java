package tickets;

public class VIPTicket extends Ticket {

    public VIPTicket(int tickid, String name, int seat, double price) {
        super(tickid, name, seat, price);
        
    }


    public double discount(int numberTics){
        super.setPrice(super.getPrice() + 300);
        double discountedPrice = 0;
        if(numberTics > 2){
             discountedPrice = super.getPrice() * 0.15 * numberTics;
    
        }
        return super.getPrice() + discountedPrice;
    
       }
    
}
