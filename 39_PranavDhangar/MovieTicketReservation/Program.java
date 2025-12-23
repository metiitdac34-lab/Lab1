import tickets.InvalidTicketException;
import tickets.PremiumTicket;
import tickets.RegularTicket;
import tickets.Ticket;
import tickets.TicketManager;
import tickets.TicketNotAvailableException;
import tickets.VIPTicket;

public class Program {
  
    public static void main(String[] args) {

        TicketManager<Ticket> manager = new TicketManager<>();
    
       try {
        manager.bookTicket( new RegularTicket(1, "movie1", 22, 120));
        manager.bookTicket( new PremiumTicket(2, "movie2", 22, 220));
        manager.bookTicket( new VIPTicket(3, "movie3", 22, 300));

          
       } catch ( TicketNotAvailableException e) {
        System.out.println(e);
       }

       manager.ListAllBooking();
       try {
        manager.cancelTicket(2);
        manager.cancelTicket(10);
       } catch (InvalidTicketException e) {
        System.out.println(e);
       }

       manager.ListAllBooking();
     
        
    }
}
