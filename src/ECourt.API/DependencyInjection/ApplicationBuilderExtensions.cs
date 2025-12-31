using ECourt.API.Middleware;

namespace ECourt.API.DependencyInjection
{
    public static class ApplicationBuilderExtensions
    {
        public static WebApplication UsePresentation(
            this WebApplication app,
            IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Dynamic Form API v1");
                    c.RoutePrefix = string.Empty;
                });
            }

            //app.UseHttpsRedirection();
            app.UseCors("AllowAll");

            // ✅ Routing MUST come first
            app.UseRouting();

            // 🔥 Exception handling middleware
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            app.MapHealthChecks("/health");

            return app;
        }
    }
}
