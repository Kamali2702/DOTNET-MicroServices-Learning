var builder = DistributedApplication.CreateBuilder(args);

// Register ProductService
var productService = builder.AddDotnetProject(
    "productservice",
    "../ProductService.API/ProductService.API.csproj");

// Register OrderService
var orderService = builder.AddDotnetProject(
    "orderservice",
    "../OrderService.API/OrderService.API.csproj")
    .WithReference(productService);

// Register API Gateway
var apiGateway = builder.AddDotnetProject(
    "apigateway",
    "../ApiGateway/ApiGateway.csproj");

builder.Build().Run();