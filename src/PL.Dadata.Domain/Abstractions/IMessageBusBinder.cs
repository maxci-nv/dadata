namespace PL.Dadata.Domain.Abstractions;

public interface IMessageBusBinder
{
    void Bind(object context);
}
