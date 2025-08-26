using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

// 1) Recurso MySQL (contenedor) + una base de datos llamada "psicologia"
//var mysql = builder.AddMySql("mysql");                  // Contenedor MySQL para dev
//var psicologiaDb = mysql.AddDatabase("psicologia");     // DB "psicologia"

// 2) Proyectos existentes de la plantilla
var api = builder.AddProject<Projects.Psicologia_ApiService>("apiservice");
                 //.WithReference(psicologiaDb); // <-- inyecta ConnectionString en la API

var web = builder.AddProject<Projects.Psicologia_Web>("web")
                 .WithReference(api); // para discovery/routing interno si lo necesitas

builder.Build().Run();
