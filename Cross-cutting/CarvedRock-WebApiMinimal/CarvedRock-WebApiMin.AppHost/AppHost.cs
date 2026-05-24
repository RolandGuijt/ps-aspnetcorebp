var builder = DistributedApplication.CreateBuilder(args);

//var db = builder.AddMySql("mysql");

var api =
    builder.AddProject<Projects.CarvedRock_WebApi>("carvedrock-webapi");
      //.WithReference(db)
      //.WaitFor(db);

builder.AddProject<Projects.CarvedRock_MVC>("carvedrock-mvc")
    .WithReference(api)
    .WaitFor(api);

builder.Build().Run();
