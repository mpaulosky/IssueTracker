// ============================================
// Copyright (c) 2023. All rights reserved.
// File Name :     Program.cs
// Company :       mpaulosky
// Author :        Matthew Paulosky
// Solution Name : IssueTracker
// Project Name :  AppHost
// =============================================

using Aspire.Hosting;
using AppHost;
using AppHost.Extensions;

var builder = DistributedApplication.CreateBuilder(args);

// MongoDB container resource with management commands
var mongodb = builder.AddMongoDBWithManagement("mongodb");

// Redis cache resource using extension method
var redis = builder.AddRedisCache();

// Blazor UI service
var ui = builder
	.AddDotnetProject("ui", ProjectPaths.UI)
	.WithReference(mongodb)
	.WithReference(redis);

var app = builder.Build();

await app.RunAsync();
