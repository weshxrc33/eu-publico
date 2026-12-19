// Dll : mscorlib.dll
// Namespace: System.IO
public static class Directory // TypeDefIndex: 41152
{

	// Methods

	// RVA: 0x8AA2B8C Offset: 0x8AA2B8C VA: 0x8AA2B8C
	public static DirectoryInfo CreateDirectory(string path) { }

	// RVA: 0x8AA3574 Offset: 0x8AA3574 VA: 0x8AA3574
	public static bool Exists(string path) { }

	// RVA: 0x8AA3764 Offset: 0x8AA3764 VA: 0x8AA3764
	public static string[] GetFiles(string path) { }

	// RVA: 0x8AA3904 Offset: 0x8AA3904 VA: 0x8AA3904
	public static string[] GetFiles(string path, string searchPattern) { }

	// RVA: 0x8AA3A10 Offset: 0x8AA3A10 VA: 0x8AA3A10
	public static string[] GetFiles(string path, string searchPattern, SearchOption searchOption) { }

	// RVA: 0x8AA388C Offset: 0x8AA388C VA: 0x8AA388C
	public static string[] GetFiles(string path, string searchPattern, EnumerationOptions enumerationOptions) { }

	// RVA: 0x8AA3E80 Offset: 0x8AA3E80 VA: 0x8AA3E80
	public static string[] GetDirectories(string path) { }

	// RVA: 0x8AA3FA8 Offset: 0x8AA3FA8 VA: 0x8AA3FA8
	public static string[] GetDirectories(string path, string searchPattern, EnumerationOptions enumerationOptions) { }

	// RVA: 0x8AA4020 Offset: 0x8AA4020 VA: 0x8AA4020
	public static string[] GetFileSystemEntries(string path) { }

	// RVA: 0x8AA4148 Offset: 0x8AA4148 VA: 0x8AA4148
	public static string[] GetFileSystemEntries(string path, string searchPattern, EnumerationOptions enumerationOptions) { }

	// RVA: 0x8AA3C78 Offset: 0x8AA3C78 VA: 0x8AA3C78
	internal static IEnumerable<string> InternalEnumeratePaths(string path, string searchPattern, SearchTarget searchTarget, EnumerationOptions options) { }

	// RVA: 0x8AA41C0 Offset: 0x8AA41C0 VA: 0x8AA41C0
	public static IEnumerable<string> EnumerateFileSystemEntries(string path) { }

	// RVA: 0x8AA42A8 Offset: 0x8AA42A8 VA: 0x8AA42A8
	public static IEnumerable<string> EnumerateFileSystemEntries(string path, string searchPattern, EnumerationOptions enumerationOptions) { }

	// RVA: 0x8AA42B4 Offset: 0x8AA42B4 VA: 0x8AA42B4
	internal static string InternalGetDirectoryRoot(string path) { }

	// RVA: 0x8AA4380 Offset: 0x8AA4380 VA: 0x8AA4380
	public static string GetCurrentDirectory() { }

	// RVA: 0x8AA4388 Offset: 0x8AA4388 VA: 0x8AA4388
	public static void Move(string sourceDirName, string destDirName) { }

	// RVA: 0x8AA556C Offset: 0x8AA556C VA: 0x8AA556C
	public static void Delete(string path, bool recursive) { }

	// RVA: 0x8AA5710 Offset: 0x8AA5710 VA: 0x8AA5710
	internal static string InsecureGetCurrentDirectory() { }
}
