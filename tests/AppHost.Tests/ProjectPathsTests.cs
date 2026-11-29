// ============================================
// Copyright (c) 2026. All rights reserved.
// File Name :     ProjectPathsTests.cs
// Company :       mpaulosky
// Author :        Matthew Paulosky
// Solution Name : IssueTracker
// Project Name :  AppHost.Tests
// =============================================

namespace AppHost.Tests;

/// <summary>
/// Tests for the project paths the AppHost starts its project resources by.
/// </summary>
public class ProjectPathsTests
{
	/// <summary>
	/// Tests that the UI path, resolved from the AppHost's folder as AddDotnetProject resolves it, names the UI project.
	/// The compiler doesn't check a path string, as it did Projects.IssueTracker_UI.
	/// </summary>
	[Fact]
	public void UI_Path_From_The_AppHost_Folder_Should_Name_The_UI_Project_Test()
	{
		// Arrange
		string repoRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
		string expected = Path.Combine(repoRoot, "src", "UI", "IssueTracker.UI", "IssueTracker.UI.csproj");

		// Act
		string resolved = Path.GetFullPath(Path.Combine(repoRoot, "src", "AppHost", ProjectPaths.UI));

		// Assert
		File.Exists(expected).Should().BeTrue();
		resolved.Should().Be(expected);
	}
}
