using OrderGenerator.Requests;

namespace OrderGenerator.Fix;

public interface IFixSenderService
{
    void SendOrder(string symbol, int quantity, decimal price, OrderSide side);
}
