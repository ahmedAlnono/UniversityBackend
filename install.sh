#!bash/bin

echo "download the packages"


# Install required packages
dotnet add package Microsoft.EntityFrameworkCore.PostgreSQL
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection
dotnet add package FluentValidation.AspNetCore
dotnet add package Swashbuckle.AspNetCore
dotnet add package Serilog.AspNetCore
dotnet add package Serilog.Sinks.Console
dotnet add package Serilog.Sinks.File
dotnet add package BCrypt.Net-Next
dotnet add package Hangfire
dotnet add package StackExchange.Redis
dotnet add package Microsoft.Extensions.Caching.StackExchangeRedis
dotnet add package AspNetCoreRateLimit
dotnet add package QuestPDF
dotnet add package CsvHelper
dotnet add package QRCoder
dotnet add package SixLabors.ImageSharp
dotnet add package Microsoft.AspNetCore.SignalR
echo "finish Download the packages\n"