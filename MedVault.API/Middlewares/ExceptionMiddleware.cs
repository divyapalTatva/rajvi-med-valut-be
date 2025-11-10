namespace MedVault.API.Middlewares
{
    public class ExceptionMiddleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                await ManageException(context, ex);
            }
        }

        private static Task ManageException(HttpContext context, Exception ex)
        {
            return Task.CompletedTask;
        }
    }
}
