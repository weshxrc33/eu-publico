// Dll : mscorlib.dll
// Namespace: System.IO
internal static class MonoIO // TypeDefIndex: 41184
{

	// Fields
	public static readonly IntPtr InvalidHandle; // 0x0
	private static bool dump_handles; // 0x8

	// Properties
	public static IntPtr ConsoleOutput { get; }
	public static IntPtr ConsoleInput { get; }
	public static IntPtr ConsoleError { get; }
	public static char VolumeSeparatorChar { get; }
	public static char DirectorySeparatorChar { get; }
	public static char AltDirectorySeparatorChar { get; }
	public static char PathSeparator { get; }

	// Methods

	// RVA: 0x8AA57D4 Offset: 0x8AA57D4 VA: 0x8AA57D4
	public static Exception GetException(MonoIOError error) { }

	// RVA: 0x8AB87FC Offset: 0x8AB87FC VA: 0x8AB87FC
	public static Exception GetException(string path, MonoIOError error) { }

	// RVA: 0x8AA57D0 Offset: 0x8AA57D0 VA: 0x8AA57D0
	public static string GetCurrentDirectory(out MonoIOError error) { }

	// RVA: 0x8ABCD58 Offset: 0x8ABCD58 VA: 0x8ABCD58
	private static MonoFileType GetFileType(IntPtr handle, out MonoIOError error) { }

	// RVA: 0x8AB8EE0 Offset: 0x8AB8EE0 VA: 0x8AB8EE0
	public static MonoFileType GetFileType(SafeHandle safeHandle, out MonoIOError error) { }

	// RVA: 0x8ABCDB4 Offset: 0x8ABCDB4 VA: 0x8ABCDB4
	private static IntPtr Open(char* filename, FileMode mode, FileAccess access, FileShare share, FileOptions options, out MonoIOError error) { }

	// RVA: 0x8AB8658 Offset: 0x8AB8658 VA: 0x8AB8658
	public static IntPtr Open(string filename, FileMode mode, FileAccess access, FileShare share, FileOptions options, out MonoIOError error) { }

	// RVA: 0x8ABC844 Offset: 0x8ABC844 VA: 0x8ABC844
	public static bool Close(IntPtr handle, out MonoIOError error) { }

	// RVA: 0x8ABCDB8 Offset: 0x8ABCDB8 VA: 0x8ABCDB8
	private static int Read(IntPtr handle, byte[] dest, int dest_offset, int count, out MonoIOError error) { }

	// RVA: 0x8ABC8D8 Offset: 0x8ABC8D8 VA: 0x8ABC8D8
	public static int Read(SafeHandle safeHandle, byte[] dest, int dest_offset, int count, out MonoIOError error) { }

	// RVA: 0x8ABCDBC Offset: 0x8ABCDBC VA: 0x8ABCDBC
	private static int Write(IntPtr handle, [In] byte[] src, int src_offset, int count, out MonoIOError error) { }

	// RVA: 0x8ABB2C0 Offset: 0x8ABB2C0 VA: 0x8ABB2C0
	public static int Write(SafeHandle safeHandle, byte[] src, int src_offset, int count, out MonoIOError error) { }

	// RVA: 0x8ABCDC0 Offset: 0x8ABCDC0 VA: 0x8ABCDC0
	private static long Seek(IntPtr handle, long offset, SeekOrigin origin, out MonoIOError error) { }

	// RVA: 0x8AB93C0 Offset: 0x8AB93C0 VA: 0x8AB93C0
	public static long Seek(SafeHandle safeHandle, long offset, SeekOrigin origin, out MonoIOError error) { }

	// RVA: 0x8ABCDC4 Offset: 0x8ABCDC4 VA: 0x8ABCDC4
	private static long GetLength(IntPtr handle, out MonoIOError error) { }

	// RVA: 0x8AB973C Offset: 0x8AB973C VA: 0x8AB973C
	public static long GetLength(SafeHandle safeHandle, out MonoIOError error) { }

	// RVA: 0x8ABCDC8 Offset: 0x8ABCDC8 VA: 0x8ABCDC8
	private static bool SetLength(IntPtr handle, long length, out MonoIOError error) { }

	// RVA: 0x8ABC228 Offset: 0x8ABC228 VA: 0x8ABC228
	public static bool SetLength(SafeHandle safeHandle, long length, out MonoIOError error) { }

	// RVA: 0x8ABCDCC Offset: 0x8ABCDCC VA: 0x8ABCDCC
	public static IntPtr get_ConsoleOutput() { }

	// RVA: 0x8ABCDD0 Offset: 0x8ABCDD0 VA: 0x8ABCDD0
	public static IntPtr get_ConsoleInput() { }

	// RVA: 0x8ABCDD4 Offset: 0x8ABCDD4 VA: 0x8ABCDD4
	public static IntPtr get_ConsoleError() { }

	// RVA: 0x8ABCDD8 Offset: 0x8ABCDD8 VA: 0x8ABCDD8
	public static char get_VolumeSeparatorChar() { }

	// RVA: 0x8ABCDDC Offset: 0x8ABCDDC VA: 0x8ABCDDC
	public static char get_DirectorySeparatorChar() { }

	// RVA: 0x8ABCDE0 Offset: 0x8ABCDE0 VA: 0x8ABCDE0
	public static char get_AltDirectorySeparatorChar() { }

	// RVA: 0x8ABCDE4 Offset: 0x8ABCDE4 VA: 0x8ABCDE4
	public static char get_PathSeparator() { }

	// RVA: 0x8ABCD54 Offset: 0x8ABCD54 VA: 0x8ABCD54
	private static void DumpHandles() { }

	// RVA: 0x8ABCDE8 Offset: 0x8ABCDE8 VA: 0x8ABCDE8
	public static bool RemapPath(string path, out string newPath) { }

	// RVA: 0x8ABCDEC Offset: 0x8ABCDEC VA: 0x8ABCDEC
	private static void .cctor() { }
}
