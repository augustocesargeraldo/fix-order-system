namespace OrderGenerator.Services;

public interface IFixClientService
{
    void SendOrder(string symbol, int quantity, decimal price, string side);
}
