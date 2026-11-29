// ============================================
// Copyright (c) 2026. All rights reserved.
// File Name :     UIResourceTests.cs
// Company :       mpaulosky
// Author :        Matthew Paulosky
// Solution Name : IssueTracker
// Project Name :  AppHost.Tests
// =============================================

using Aspire.Hosting.Dotnet;
using Aspire.Hosting.Testing;

namespace AppHost.Tests;

/// <summary>
/// Tests for the UI resource the AppHost's Program.cs adds, read from the model it builds without starting it, so they
/// need no Docker.
/// </summary>
public class UIResourceTests
{
	/// <summary>
	/// Tests that the ui resource starts the UI project. Program.cs names it by a path string (AddDotnetProject), which
	/// the compiler doesn't check as it did Projects.IssueTracker_UI.
	/// </summary>
	[Fact]
	public async Task UI_Resource_With_The_AppHost_Model_Should_Start_The_UI_Project_Test()
	{
		// Arrange
		CancellationToken cancellationToken = TestContext.Current.CancellationToken;
		string expected = Path.Combine(RepoRoot.Find(), "src", "UI", "IssueTracker.UI", "IssueTracker.UI.csproj");

		// Act
		await using IDistributedApplicationTestingBuilder builder =
			await DistributedApplicationTestingBuilder.CreateAsync(typeof(ProjectPaths), cancellationToken);
		IResource ui = builder.Resources.Single(r => r.Name == "ui");

		// Assert
		File.Exists(expected).Should().BeTrue();
		ui.Should().BeOfType<DotnetProjectResource>();
		Path.GetFullPath(ui.Annotations.OfType<IProjectMetadata>().Single().ProjectPath).Should().Be(expected);
	}
}
