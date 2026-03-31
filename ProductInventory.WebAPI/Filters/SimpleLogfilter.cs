using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;

namespace ProductInventory.WebAPI.Filters
{
    public class SimpleLogFilter : IActionFilter
    {
        private readonly ILogger<SimpleLogFilter> _logger;

        public SimpleLogFilter(ILogger<SimpleLogFilter> logger)
        {
            _logger = logger;
        }

        // Runs BEFORE controller action
        public void OnActionExecuting(ActionExecutingContext context)
        {
            _logger.LogInformation(
                $"➡️ Action Started: {context.ActionDescriptor.DisplayName}"
            );
        }

        // Runs AFTER controller action
        public void OnActionExecuted(ActionExecutedContext context)
        {
            _logger.LogInformation(
                $"✅ Action Finished: {context.ActionDescriptor.DisplayName}"
            );
        }
    }
}
