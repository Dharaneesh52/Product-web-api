using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ProductInventory.Domain.Entities;

namespace ProductInventory.WebAPI.Filters
{
    public class ProductValidationFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            // Get Product object from request
            var product = context.ActionArguments
                                .FirstOrDefault(x => x.Value is Product)
                                .Value as Product;

            if (product == null)
            {
                context.Result = new BadRequestObjectResult("Product data is required");
                return;
            }

            if (string.IsNullOrWhiteSpace(product.Name))
            {
                context.Result = new BadRequestObjectResult("Product name cannot be empty");
                return;
            }

            if (product.Price <= 0)
            {
                context.Result = new BadRequestObjectResult("Price must be greater than zero");
                return;
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // Nothing needed after execution
        }
    }
}
