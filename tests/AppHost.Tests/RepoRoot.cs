// ============================================
// Copyright (c) 2026. All rights reserved.
// File Name :     RepoRoot.cs
// Company :       mpaulosky
// Author :        Matthew Paulosky
// Solution Name : IssueTracker
// Project Name :  AppHost.Tests
// =============================================

namespace AppHost.Tests;

/// <summary>
/// Finds the repository's root from the test's output folder, whatever its depth (a RID or a custom output path adds
/// folders).
/// </summary>
internal static class RepoRoot
{
	/// <summary>
	/// Returns the nearest folder at or above the test's output folder that holds IssueTracker.slnx.
	/// </summary>
	/// <exception cref="InvalidOperationException">No folder above the output folder holds IssueTracker.slnx.</exception>
	public static string Find()
	{
		for (DirectoryInfo? folder = new(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
		{
			if (File.Exists(Path.Combine(folder.FullName, "IssueTracker.slnx")))
			{
				return folder.FullName;
			}
		}

		throw new InvalidOperationException($"No folder at or above {AppContext.BaseDirectory} holds IssueTracker.slnx.");
	}
}
