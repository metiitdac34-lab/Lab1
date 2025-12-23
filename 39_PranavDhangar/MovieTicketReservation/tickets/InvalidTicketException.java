package tickets;

public class InvalidTicketException extends RuntimeException {
    InvalidTicketException(String message){
        super(message);
    }
}
