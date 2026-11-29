// ============================================
// Copyright (c) 2026. All rights reserved.
// File Name :     UIExtensionsTests.cs
// Company :       mpaulosky
// Author :        Matthew Paulosky
// Solution Name : IssueTracker
// Project Name :  AppHost.Tests
// =============================================

using Aspire.Hosting.Dotnet;

namespace AppHost.Tests;

/// <summary>
/// Unit tests for <see cref="UIExtensions"/>.
/// </summary>
public class UIExtensionsTests
{
	/// <summary>
	/// Tests that AddUI adds the "ui" resource, which starts the UI project. AddDotnetProject resolves the path from the
	/// AppHost's folder, so it's resolved from there here too.
	/// </summary>
	[Fact]
	public void AddUI_With_A_Builder_Should_Add_The_UI_Project_As_The_Ui_Resource_Test()
	{
		// Arrange
		IDistributedApplicationBuilder builder = DistributedApplication.CreateBuilder(
			new DistributedApplicationOptions { ProjectDirectory = Path.Combine(RepoRoot.Find(), "src", "AppHost") });
		string expected = Path.Combine(RepoRoot.Find(), "src", "UI", "IssueTracker.UI", "IssueTracker.UI.csproj");

		// Act
		IResourceBuilder<DotnetProjectResource> ui = builder.AddUI();

		// Assert
		File.Exists(expected).Should().BeTrue();
		ui.Resource.Name.Should().Be("ui");
		builder.Resources.Should().ContainSingle(r => r.Name == "ui").Which.Should().BeSameAs(ui.Resource);
		Path.GetFullPath(ui.Resource.Annotations.OfType<IProjectMetadata>().Single().ProjectPath).Should().Be(expected);
	}

	/// <summary>
	/// Tests that AddUI with a null builder throws ArgumentNullException naming the builder.
	/// </summary>
	[Fact]
	public void AddUI_With_A_Null_Builder_Should_Throw_ArgumentNullException_Test()
	{
		// Arrange
		IDistributedApplicationBuilder builder = null!;

		// Act
		Func<IResourceBuilder<DotnetProjectResource>> act = () => builder.AddUI();

		// Assert
		act.Should().Throw<ArgumentNullException>().WithParameterName("builder");
	}
}
