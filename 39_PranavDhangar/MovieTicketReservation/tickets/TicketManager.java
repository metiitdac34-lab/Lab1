package tickets;

import java.util.HashSet;
import java.util.Iterator;

public class TicketManager<T extends Ticket> {
HashSet<T> tics = new HashSet<>();
int count = 4;

   public void bookTicket(T ticket) throws TicketNotAvailableException {

    if(count == 0){
        throw new TicketNotAvailableException("No seats available");
    }
       tics.add(ticket);
       count--;
       System.out.println("Ticked Booked");
   
   }

   public void cancelTicket(int ticketId) throws InvalidTicketException{
    Iterator<T>  it = tics.iterator();
    while(it.hasNext()){
        T t = (T) it.next();
        if(t.getTicketId() == ticketId)it.remove();
        else{
            throw new InvalidTicketException("Ticket id not present");
        }
        
    }
   }

   public void ListAllBooking(){
    for(T v : tics){
        System.out.println(v.getTicketId() + " " + v.getMovieName() + " " +v.getPrice());
    }
   }
   
}
