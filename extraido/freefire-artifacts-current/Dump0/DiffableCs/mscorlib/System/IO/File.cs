// Dll : mscorlib.dll
// Namespace: System.IO
public static class File // TypeDefIndex: 41155
{

	// Methods

	// RVA: 0x8AA6B40 Offset: 0x8AA6B40 VA: 0x8AA6B40
	public static void Copy(string sourceFileName, string destFileName) { }

	// RVA: 0x8AA6B48 Offset: 0x8AA6B48 VA: 0x8AA6B48
	public static void Copy(string sourceFileName, string destFileName, bool overwrite) { }

	// RVA: 0x8AA7194 Offset: 0x8AA7194 VA: 0x8AA7194
	public static FileStream Create(string path) { }

	// RVA: 0x8AA7218 Offset: 0x8AA7218 VA: 0x8AA7218
	public static FileStream Create(string path, int bufferSize) { }

	// RVA: 0x8AA72C4 Offset: 0x8AA72C4 VA: 0x8AA72C4
	public static void Delete(string path) { }

	// RVA: 0x8AA75DC Offset: 0x8AA75DC VA: 0x8AA75DC
	public static bool Exists(string path) { }

	// RVA: 0x8AA7850 Offset: 0x8AA7850 VA: 0x8AA7850
	public static FileStream Open(string path, FileMode mode) { }

	// RVA: 0x8AA791C Offset: 0x8AA791C VA: 0x8AA791C
	public static FileStream Open(string path, FileMode mode, FileAccess access, FileShare share) { }

	// RVA: 0x8AA79DC Offset: 0x8AA79DC VA: 0x8AA79DC
	public static DateTime GetCreationTimeUtc(string path) { }

	// RVA: 0x8AA7C10 Offset: 0x8AA7C10 VA: 0x8AA7C10
	public static DateTime GetLastWriteTime(string path) { }

	// RVA: 0x8AA7E44 Offset: 0x8AA7E44 VA: 0x8AA7E44
	public static DateTime GetLastWriteTimeUtc(string path) { }

	// RVA: 0x8AA7F58 Offset: 0x8AA7F58 VA: 0x8AA7F58
	public static FileStream OpenRead(string path) { }

	// RVA: 0x8AA7FDC Offset: 0x8AA7FDC VA: 0x8AA7FDC
	public static string ReadAllText(string path) { }

	// RVA: 0x8AA8254 Offset: 0x8AA8254 VA: 0x8AA8254
	public static string ReadAllText(string path, Encoding encoding) { }

	// RVA: 0x8AA80B8 Offset: 0x8AA80B8 VA: 0x8AA80B8
	private static string InternalReadAllText(string path, Encoding encoding) { }

	// RVA: 0x8AA8340 Offset: 0x8AA8340 VA: 0x8AA8340
	public static void WriteAllText(string path, string contents) { }

	// RVA: 0x8AA8574 Offset: 0x8AA8574 VA: 0x8AA8574
	public static void WriteAllText(string path, string contents, Encoding encoding) { }

	// RVA: 0x8AA87D8 Offset: 0x8AA87D8 VA: 0x8AA87D8
	public static byte[] ReadAllBytes(string path) { }

	// RVA: 0x8AA8AA4 Offset: 0x8AA8AA4 VA: 0x8AA8AA4
	private static byte[] ReadAllBytesUnknownLength(FileStream fs) { }

	// RVA: 0x8AA9008 Offset: 0x8AA9008 VA: 0x8AA9008
	public static void WriteAllBytes(string path, byte[] bytes) { }

	// RVA: 0x8AA9130 Offset: 0x8AA9130 VA: 0x8AA9130
	private static void InternalWriteAllBytes(string path, byte[] bytes) { }

	// RVA: 0x8AA92D8 Offset: 0x8AA92D8 VA: 0x8AA92D8
	public static string[] ReadAllLines(string path, Encoding encoding) { }

	// RVA: 0x8AA93C4 Offset: 0x8AA93C4 VA: 0x8AA93C4
	private static string[] InternalReadAllLines(string path, Encoding encoding) { }

	// RVA: 0x8AA9694 Offset: 0x8AA9694 VA: 0x8AA9694
	public static void Move(string sourceFileName, string destFileName) { }
}
