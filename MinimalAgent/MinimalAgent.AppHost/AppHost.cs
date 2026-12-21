var builder = DistributedApplication.CreateBuilder(args);

//var apiService = builder.AddDotnetProject("apiservice", "../MinimalAgent.ApiService/MinimalAgent.ApiService.csproj")
//    .WithHttpHealthCheck("/health");

//builder.AddDotnetProject("webfrontend", "../MinimalAgent.Web/MinimalAgent.Web.csproj")
//    .WithExternalHttpEndpoints()
//    .WithHttpHealthCheck("/health")
//    .WithReference(apiService)
//    .WaitFor(apiService);

//builder.Build().Run();

builder.AddDotnetProject("webapi", "../MinimalAgent.ApiService/MinimalAgent.ApiService.csproj")
    .WithUrls(context =>
    {
        var baseUrl = context.Urls.FirstOrDefault();
        if (baseUrl is not null)
        {
            context.Urls.Add(new()
            {
                Url = baseUrl.Url.TrimEnd('/') + "/devui",
                DisplayText = "DevUI Visual App"
            });
        }
    });

builder.Build().Run();
