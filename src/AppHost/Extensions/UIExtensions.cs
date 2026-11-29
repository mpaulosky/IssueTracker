// ============================================
// Copyright (c) 2026. All rights reserved.
// File Name :     UIExtensions.cs
// Company :       mpaulosky
// Author :        Matthew Paulosky
// Solution Name : IssueTracker
// Project Name :  AppHost
// =============================================

using Aspire.Hosting.Dotnet;

namespace AppHost.Extensions;

/// <summary>
/// Extension methods for adding the Blazor UI to the distributed application.
/// </summary>
public static class UIExtensions
{
	/// <summary>
	/// Adds the Blazor UI project, IssueTracker.UI, as the resource named "ui".
	/// </summary>
	/// <param name="builder">The <see cref="IDistributedApplicationBuilder"/> to add the UI to.</param>
	/// <returns>An <see cref="IResourceBuilder{T}"/> for the UI, to add its references to.</returns>
	/// <remarks>
	/// The UI is named by the path in <see cref="ProjectPaths.UI"/>, which the compiler doesn't check as it did
	/// Projects.IssueTracker_UI, so it lives here, where a test can build it without starting the AppHost.
	/// </remarks>
	public static IResourceBuilder<DotnetProjectResource> AddUI(this IDistributedApplicationBuilder builder)
	{
		ArgumentNullException.ThrowIfNull(builder);

		return builder.AddDotnetProject("ui", ProjectPaths.UI);
	}
}
