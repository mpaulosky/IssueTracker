// ============================================
// Copyright (c) 2026. All rights reserved.
// File Name :     ProjectPaths.cs
// Company :       mpaulosky
// Author :        Matthew Paulosky
// Solution Name : IssueTracker
// Project Name :  AppHost
// =============================================

namespace AppHost;

/// <summary>
/// The project files the AppHost starts as project resources, relative to the AppHost's folder, as
/// <c>AddDotnetProject</c> takes them. Keep each in step with its ProjectReference in AppHost.csproj, which builds the
/// project before the AppHost.
/// </summary>
public static class ProjectPaths
{
	/// <summary>
	/// The Blazor UI project.
	/// </summary>
	public const string UI = "../UI/IssueTracker.UI/IssueTracker.UI.csproj";
}
