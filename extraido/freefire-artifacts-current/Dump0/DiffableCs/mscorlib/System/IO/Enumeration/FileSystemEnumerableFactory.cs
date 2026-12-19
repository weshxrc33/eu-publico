// Dll : mscorlib.dll
// Namespace: System.IO.Enumeration
internal static class FileSystemEnumerableFactory // TypeDefIndex: 41207
{

	// Fields
	private static readonly char[] s_unixEscapeChars; // 0x0

	// Methods

	// RVA: 0x8AE76D8 Offset: 0x8AE76D8 VA: 0x8AE76D8
	internal static void NormalizeInputs(ref string directory, ref string expression, EnumerationOptions options) { }

	// RVA: 0x8AE81C4 Offset: 0x8AE81C4 VA: 0x8AE81C4
	private static bool MatchesPattern(string expression, ReadOnlySpan<char> name, EnumerationOptions options) { }

	// RVA: 0x8AE8600 Offset: 0x8AE8600 VA: 0x8AE8600
	internal static IEnumerable<string> UserFiles(string directory, string expression, EnumerationOptions options) { }

	// RVA: 0x8AE8808 Offset: 0x8AE8808 VA: 0x8AE8808
	internal static IEnumerable<string> UserDirectories(string directory, string expression, EnumerationOptions options) { }

	// RVA: 0x8AE8A10 Offset: 0x8AE8A10 VA: 0x8AE8A10
	internal static IEnumerable<string> UserEntries(string directory, string expression, EnumerationOptions options) { }

	// RVA: 0x8AE8C18 Offset: 0x8AE8C18 VA: 0x8AE8C18
	internal static IEnumerable<FileInfo> FileInfos(string directory, string expression, EnumerationOptions options) { }

	// RVA: 0x8AE8E20 Offset: 0x8AE8E20 VA: 0x8AE8E20
	internal static IEnumerable<DirectoryInfo> DirectoryInfos(string directory, string expression, EnumerationOptions options) { }

	// RVA: 0x8AE9028 Offset: 0x8AE9028 VA: 0x8AE9028
	internal static IEnumerable<FileSystemInfo> FileSystemInfos(string directory, string expression, EnumerationOptions options) { }

	// RVA: 0x8AE9230 Offset: 0x8AE9230 VA: 0x8AE9230
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass3_0 // TypeDefIndex: 41200
{

	// Fields
	public string expression; // 0x10
	public EnumerationOptions options; // 0x18

	// Methods

	// RVA: 0x8AE8800 Offset: 0x8AE8800 VA: 0x8AE8800
	public void .ctor() { }

	// RVA: 0x8AE92CC Offset: 0x8AE92CC VA: 0x8AE92CC
	internal bool <UserFiles>b__1(ref FileSystemEntry entry) { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 41201
{

	// Fields
	public static readonly FileSystemEnumerableFactory.<>c <>9; // 0x0
	public static FileSystemEnumerable.FindTransform<string> <>9__3_0; // 0x8
	public static FileSystemEnumerable.FindTransform<string> <>9__4_0; // 0x10
	public static FileSystemEnumerable.FindTransform<string> <>9__5_0; // 0x18
	public static FileSystemEnumerable.FindTransform<FileInfo> <>9__6_0; // 0x20
	public static FileSystemEnumerable.FindTransform<DirectoryInfo> <>9__7_0; // 0x28
	public static FileSystemEnumerable.FindTransform<FileSystemInfo> <>9__8_0; // 0x30

	// Methods

	// RVA: 0x8AE9388 Offset: 0x8AE9388 VA: 0x8AE9388
	private static void .cctor() { }

	// RVA: 0x8AE93EC Offset: 0x8AE93EC VA: 0x8AE93EC
	public void .ctor() { }

	// RVA: 0x8AE93F4 Offset: 0x8AE93F4 VA: 0x8AE93F4
	internal string <UserFiles>b__3_0(ref FileSystemEntry entry) { }

	// RVA: 0x8AE9400 Offset: 0x8AE9400 VA: 0x8AE9400
	internal string <UserDirectories>b__4_0(ref FileSystemEntry entry) { }

	// RVA: 0x8AE940C Offset: 0x8AE940C VA: 0x8AE940C
	internal string <UserEntries>b__5_0(ref FileSystemEntry entry) { }

	// RVA: 0x8AE9418 Offset: 0x8AE9418 VA: 0x8AE9418
	internal FileInfo <FileInfos>b__6_0(ref FileSystemEntry entry) { }

	// RVA: 0x8AE9480 Offset: 0x8AE9480 VA: 0x8AE9480
	internal DirectoryInfo <DirectoryInfos>b__7_0(ref FileSystemEntry entry) { }

	// RVA: 0x8AE94E8 Offset: 0x8AE94E8 VA: 0x8AE94E8
	internal FileSystemInfo <FileSystemInfos>b__8_0(ref FileSystemEntry entry) { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass4_0 // TypeDefIndex: 41202
{

	// Fields
	public string expression; // 0x10
	public EnumerationOptions options; // 0x18

	// Methods

	// RVA: 0x8AE8A08 Offset: 0x8AE8A08 VA: 0x8AE8A08
	public void .ctor() { }

	// RVA: 0x8AE94F4 Offset: 0x8AE94F4 VA: 0x8AE94F4
	internal bool <UserDirectories>b__1(ref FileSystemEntry entry) { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 41203
{

	// Fields
	public string expression; // 0x10
	public EnumerationOptions options; // 0x18

	// Methods

	// RVA: 0x8AE8C10 Offset: 0x8AE8C10 VA: 0x8AE8C10
	public void .ctor() { }

	// RVA: 0x8AE95AC Offset: 0x8AE95AC VA: 0x8AE95AC
	internal bool <UserEntries>b__1(ref FileSystemEntry entry) { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass6_0 // TypeDefIndex: 41204
{

	// Fields
	public string expression; // 0x10
	public EnumerationOptions options; // 0x18

	// Methods

	// RVA: 0x8AE8E18 Offset: 0x8AE8E18 VA: 0x8AE8E18
	public void .ctor() { }

	// RVA: 0x8AE9640 Offset: 0x8AE9640 VA: 0x8AE9640
	internal bool <FileInfos>b__1(ref FileSystemEntry entry) { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 41205
{

	// Fields
	public string expression; // 0x10
	public EnumerationOptions options; // 0x18

	// Methods

	// RVA: 0x8AE9020 Offset: 0x8AE9020 VA: 0x8AE9020
	public void .ctor() { }

	// RVA: 0x8AE96FC Offset: 0x8AE96FC VA: 0x8AE96FC
	internal bool <DirectoryInfos>b__1(ref FileSystemEntry entry) { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 41206
{

	// Fields
	public string expression; // 0x10
	public EnumerationOptions options; // 0x18

	// Methods

	// RVA: 0x8AE9228 Offset: 0x8AE9228 VA: 0x8AE9228
	public void .ctor() { }

	// RVA: 0x8AE97B4 Offset: 0x8AE97B4 VA: 0x8AE97B4
	internal bool <FileSystemInfos>b__1(ref FileSystemEntry entry) { }
}
