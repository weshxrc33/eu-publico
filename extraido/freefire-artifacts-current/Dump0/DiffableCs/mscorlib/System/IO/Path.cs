// Dll : mscorlib.dll
// Namespace: System.IO
[ComVisible(true)]
public static class Path // TypeDefIndex: 41188
{

	// Fields
	[Obsolete("see GetInvalidPathChars and GetInvalidFileNameChars methods.")]
	public static readonly char[] InvalidPathChars; // 0x0
	public static readonly char AltDirectorySeparatorChar; // 0x8
	public static readonly char DirectorySeparatorChar; // 0xA
	public static readonly char PathSeparator; // 0xC
	internal static readonly string DirectorySeparatorStr; // 0x10
	public static readonly char VolumeSeparatorChar; // 0x18
	internal static readonly char[] PathSeparatorChars; // 0x20
	private static readonly bool dirEqualsVolume; // 0x28
	internal static readonly char[] trimEndCharsWindows; // 0x30
	internal static readonly char[] trimEndCharsUnix; // 0x38

	// Methods

	// RVA: 0x8ABCE80 Offset: 0x8ABCE80 VA: 0x8ABCE80
	public static string ChangeExtension(string path, string extension) { }

	// RVA: 0x8AAB5B8 Offset: 0x8AAB5B8 VA: 0x8AAB5B8
	public static string Combine(string path1, string path2) { }

	// RVA: 0x8ABD310 Offset: 0x8ABD310 VA: 0x8ABD310
	internal static string CleanPath(string s) { }

	// RVA: 0x8AAA268 Offset: 0x8AAA268 VA: 0x8AAA268
	public static string GetDirectoryName(string path) { }

	// RVA: 0x8ABD844 Offset: 0x8ABD844 VA: 0x8ABD844
	public static ReadOnlySpan<char> GetDirectoryName(ReadOnlySpan<char> path) { }

	// RVA: 0x8ABD95C Offset: 0x8ABD95C VA: 0x8ABD95C
	public static string GetExtension(string path) { }

	// RVA: 0x8AA9DC4 Offset: 0x8AA9DC4 VA: 0x8AA9DC4
	public static string GetFileName(string path) { }

	// RVA: 0x8ABDB28 Offset: 0x8ABDB28 VA: 0x8ABDB28
	public static string GetFileNameWithoutExtension(string path) { }

	// RVA: 0x8AA2D98 Offset: 0x8AA2D98 VA: 0x8AA2D98
	public static string GetFullPath(string path) { }

	// RVA: 0x8AAC860 Offset: 0x8AAC860 VA: 0x8AAC860
	internal static string GetFullPathInternal(string path) { }

	// RVA: 0x8AB7BBC Offset: 0x8AB7BBC VA: 0x8AB7BBC
	internal static string InsecureGetFullPath(string path) { }

	// RVA: 0x8AB1E14 Offset: 0x8AB1E14 VA: 0x8AB1E14
	internal static bool IsDirectorySeparator(char c) { }

	// RVA: 0x8AA48EC Offset: 0x8AA48EC VA: 0x8AA48EC
	public static string GetPathRoot(string path) { }

	// RVA: 0x8ABE2F8 Offset: 0x8ABE2F8 VA: 0x8ABE2F8
	public static string GetTempPath() { }

	// RVA: 0x8ABE450 Offset: 0x8ABE450 VA: 0x8ABE450
	private static string get_temp_path() { }

	// RVA: 0x8ABE454 Offset: 0x8ABE454 VA: 0x8ABE454
	public static bool IsPathRooted(ReadOnlySpan<char> path) { }

	// RVA: 0x8ABD1C8 Offset: 0x8ABD1C8 VA: 0x8ABD1C8
	public static bool IsPathRooted(string path) { }

	// RVA: 0x8ABE5B0 Offset: 0x8ABE5B0 VA: 0x8ABE5B0
	public static char[] GetInvalidFileNameChars() { }

	// RVA: 0x8ABE668 Offset: 0x8ABE668 VA: 0x8ABE668
	public static char[] GetInvalidPathChars() { }

	// RVA: 0x8ABD12C Offset: 0x8ABD12C VA: 0x8ABD12C
	private static int findExtension(string path) { }

	// RVA: 0x8ABE6FC Offset: 0x8ABE6FC VA: 0x8ABE6FC
	private static void .cctor() { }

	// RVA: 0x8ABDB90 Offset: 0x8ABDB90 VA: 0x8ABDB90
	private static string CanonicalizePath(string path) { }

	// RVA: 0x8ABE970 Offset: 0x8ABE970 VA: 0x8ABE970
	public static string Combine(string[] paths) { }

	// RVA: 0x8ABECAC Offset: 0x8ABECAC VA: 0x8ABECAC
	public static string Combine(string path1, string path2, string path3) { }

	// RVA: 0x8AA5E28 Offset: 0x8AA5E28 VA: 0x8AA5E28
	public static ReadOnlySpan<char> GetFileName(ReadOnlySpan<char> path) { }

	// RVA: 0x8ABEE50 Offset: 0x8ABEE50 VA: 0x8ABEE50
	public static string Join(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2) { }

	// RVA: 0x8ABF1C8 Offset: 0x8ABF1C8 VA: 0x8ABF1C8
	public static string Join(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2, ReadOnlySpan<char> path3) { }

	// RVA: 0x8ABF698 Offset: 0x8ABF698 VA: 0x8ABF698
	public static bool TryJoin(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2, Span<char> destination, out int charsWritten) { }

	// RVA: 0x8ABEF2C Offset: 0x8ABEF2C VA: 0x8ABEF2C
	private static string JoinInternal(ReadOnlySpan<char> first, ReadOnlySpan<char> second) { }

	// RVA: 0x8ABF2FC Offset: 0x8ABF2FC VA: 0x8ABF2FC
	private static string JoinInternal(ReadOnlySpan<char> first, ReadOnlySpan<char> second, ReadOnlySpan<char> third) { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 41187
{

	// Fields
	public static readonly Path.<>c <>9; // 0x0
	[TupleElementNames]
	public static SpanAction<char, ValueTuple<IntPtr, int, IntPtr, int, bool>> <>9__56_0; // 0x8
	[TupleElementNames]
	public static SpanAction<char, ValueTuple<IntPtr, int, IntPtr, int, IntPtr, int, bool, ValueTuple<bool>>> <>9__57_0; // 0x10

	// Methods

	// RVA: 0x8ABF93C Offset: 0x8ABF93C VA: 0x8ABF93C
	private static void .cctor() { }

	// RVA: 0x8ABF9A0 Offset: 0x8ABF9A0 VA: 0x8ABF9A0
	public void .ctor() { }

	// RVA: 0x8ABF9A8 Offset: 0x8ABF9A8 VA: 0x8ABF9A8
	internal void <JoinInternal>b__56_0(Span<char> destination, ValueTuple<IntPtr, int, IntPtr, int, bool> state) { }

	// RVA: 0x8ABFB3C Offset: 0x8ABFB3C VA: 0x8ABFB3C
	internal void <JoinInternal>b__57_0(Span<char> destination, ValueTuple<IntPtr, int, IntPtr, int, IntPtr, int, bool, ValueTuple<bool>> state) { }
}
