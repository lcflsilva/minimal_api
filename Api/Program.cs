using MinimalApi;

/// <summary>
/// Ponto de entrada principal da aplicação.
/// Configura e inicia o host da aplicação web usando a classe Startup
/// para definir a configuração detalhada.
/// </summary>
/// <param name="args">Argumentos de linha de comando</param>
IHostBuilder CreateHostBuilder(string[] args){
    return Host.CreateDefaultBuilder(args)
        .ConfigureWebHostDefaults(webBuilder =>
        {
            // Usa a classe Startup para configuração da aplicação
            webBuilder.UseStartup<Startup>();
        });
}

// Cria e executa o host da aplicação
CreateHostBuilder(args).Build().Run();