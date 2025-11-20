using MassTransit;
using OrdersAPI.Data;
using OrdersAPI.Models;
using Shared.Models;


namespace OrdersAPI.Consumer
{
    public class ProductCreatedConsumer : IConsumer<ProductCreated>
    {
        private readonly OrdersAPIContext _ordersAPIContext;

        public ProductCreatedConsumer(OrdersAPIContext ordersAPIContext)
        {
            _ordersAPIContext = ordersAPIContext;
        }

        public async Task Consume(ConsumeContext<ProductCreated> context)
        {
            var newProduct = new Product
            {
                // Id = context.Message.Id, // tu peux utiliser si tu veux synchroniser les IDs
                Name = context.Message.Name
            };

            _ordersAPIContext.Add(newProduct);
            await _ordersAPIContext.SaveChangesAsync();
        }
    }
}
