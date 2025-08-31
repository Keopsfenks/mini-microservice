namespace Logger.Api.Installers;

public static class MiddlewareInstaller {
    public static void AddMiddlewares(this WebApplication app) {
        // Configure the HTTP request pipeline
        if (app.Environment.IsDevelopment()) {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseCors("AllowAll");
        app.UseAuthorization();
        app.MapControllers();
    }
}
