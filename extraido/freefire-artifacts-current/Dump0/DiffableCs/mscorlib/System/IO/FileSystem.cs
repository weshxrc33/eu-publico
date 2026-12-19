// Dll : mscorlib.dll
// Namespace: System.IO
internal static class FileSystem // TypeDefIndex: 41158
{

	// Methods

	// RVA: 0x8AAB3F8 Offset: 0x8AAB3F8 VA: 0x8AAB3F8
	private static bool CopyDanglingSymlink(string sourceFullPath, string destFullPath) { }

	// RVA: 0x8AA6D80 Offset: 0x8AA6D80 VA: 0x8AA6D80
	public static void CopyFile(string sourceFullPath, string destFullPath, bool overwrite) { }

	// RVA: 0x8AAB888 Offset: 0x8AAB888 VA: 0x8AAB888
	private static void LinkOrCopyFile(string sourceFullPath, string destFullPath) { }

	// RVA: 0x8AA99D4 Offset: 0x8AA99D4 VA: 0x8AA99D4
	public static void MoveFile(string sourceFullPath, string destFullPath) { }

	// RVA: 0x8AA73D0 Offset: 0x8AA73D0 VA: 0x8AA73D0
	public static void DeleteFile(string fullPath) { }

	// RVA: 0x8AA2E0C Offset: 0x8AA2E0C VA: 0x8AA2E0C
	public static void CreateDirectory(string fullPath) { }

	// RVA: 0x8AA5168 Offset: 0x8AA5168 VA: 0x8AA5168
	public static void MoveDirectory(string sourceFullPath, string destFullPath) { }

	// RVA: 0x8AA5640 Offset: 0x8AA5640 VA: 0x8AA5640
	public static void RemoveDirectory(string fullPath, bool recursive) { }

	// RVA: 0x8AABB90 Offset: 0x8AABB90 VA: 0x8AABB90
	private static void RemoveDirectoryInternal(DirectoryInfo directory, bool recursive, bool throwOnTopLevelDirectoryNotFound) { }

	// RVA: 0x8AA3740 Offset: 0x8AA3740 VA: 0x8AA3740
	public static bool DirectoryExists(ReadOnlySpan<char> fullPath) { }

	// RVA: 0x8AABB84 Offset: 0x8AABB84 VA: 0x8AABB84
	private static bool DirectoryExists(ReadOnlySpan<char> fullPath, out Interop.ErrorInfo errorInfo) { }

	// RVA: 0x8AA50E4 Offset: 0x8AA50E4 VA: 0x8AA50E4
	public static bool FileExists(ReadOnlySpan<char> fullPath) { }

	// RVA: 0x8AABA28 Offset: 0x8AABA28 VA: 0x8AABA28
	private static bool FileExists(ReadOnlySpan<char> fullPath, int fileType, out Interop.ErrorInfo errorInfo) { }

	// RVA: 0x8AAC2E0 Offset: 0x8AAC2E0 VA: 0x8AAC2E0
	private static bool ShouldIgnoreDirectory(string name) { }

	// RVA: 0x8AA7AF0 Offset: 0x8AA7AF0 VA: 0x8AA7AF0
	public static DateTimeOffset GetCreationTime(string fullPath) { }

	// RVA: 0x8AA7D24 Offset: 0x8AA7D24 VA: 0x8AA7D24
	public static DateTimeOffset GetLastWriteTime(string fullPath) { }
}
