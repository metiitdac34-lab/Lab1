package tickets;

public class Ticket{
  private int ticketId;
  private String movieName;
  private int seatNumber;
  private double price;

  public Ticket(int tickid, String name, int seat, double price){
    this.ticketId = tickid;
    this.movieName = name;
    this.seatNumber = seat;
    this.price = price;
  }
  
  public int getTicketId() {
    return ticketId;
  }
  public void setTicketId(int ticketId) {
    this.ticketId = ticketId;
  }
  public String getMovieName() {
    return movieName;
  }
  public void setMovieName(String movieName) {
    this.movieName = movieName;
  }
  public int getSeatNumber() {
    return seatNumber;
  }
  public void setSeatNumber(int seatNumber) {
    this.seatNumber = seatNumber;
  }
  public double getPrice() {
    return price;
  }
  public void setPrice(double price) {
    this.price = price;
  }

  

  
    
}