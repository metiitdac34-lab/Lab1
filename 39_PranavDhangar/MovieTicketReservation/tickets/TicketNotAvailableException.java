package tickets;

public class TicketNotAvailableException  extends RuntimeException{
    TicketNotAvailableException(String message){
        super(message);
    }
}
