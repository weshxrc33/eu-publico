// Dll : mscorlib.dll
// Namespace: 
internal static class Interop // TypeDefIndex: 39829
{

	// Methods

	// RVA: 0x897A310 Offset: 0x897A310 VA: 0x897A310
	private static void ThrowExceptionForIoErrno(Interop.ErrorInfo errorInfo, string path, bool isDirectory, Func<Interop.ErrorInfo, Interop.ErrorInfo> errorRewriter) { }

	// RVA: 0x897AAF0 Offset: 0x897AAF0 VA: 0x897AAF0
	internal static long CheckIo(long result, string path, bool isDirectory = false, Func<Interop.ErrorInfo, Interop.ErrorInfo> errorRewriter) { }

	// RVA: 0x897AC64 Offset: 0x897AC64 VA: 0x897AC64
	internal static int CheckIo(int result, string path, bool isDirectory = false, Func<Interop.ErrorInfo, Interop.ErrorInfo> errorRewriter) { }

	// RVA: 0x897A370 Offset: 0x897A370 VA: 0x897A370
	internal static Exception GetExceptionForIoErrno(Interop.ErrorInfo errorInfo, string path, bool isDirectory = false) { }

	// RVA: 0x897AD00 Offset: 0x897AD00 VA: 0x897AD00
	internal static Exception GetIOException(Interop.ErrorInfo errorInfo) { }

	// RVA: 0x897AF94 Offset: 0x897AF94 VA: 0x897AF94
	internal static void GetRandomBytes(byte* buffer, int length) { }
}

// Dll : mscorlib.dll
// Namespace: 
internal enum Error // TypeDefIndex: 39821
{

	// Fields
	public int value__; // 0x0
	public const Interop.Error SUCCESS = 0;
	public const Interop.Error E2BIG = 65537;
	public const Interop.Error EACCES = 65538;
	public const Interop.Error EADDRINUSE = 65539;
	public const Interop.Error EADDRNOTAVAIL = 65540;
	public const Interop.Error EAFNOSUPPORT = 65541;
	public const Interop.Error EAGAIN = 65542;
	public const Interop.Error EALREADY = 65543;
	public const Interop.Error EBADF = 65544;
	public const Interop.Error EBADMSG = 65545;
	public const Interop.Error EBUSY = 65546;
	public const Interop.Error ECANCELED = 65547;
	public const Interop.Error ECHILD = 65548;
	public const Interop.Error ECONNABORTED = 65549;
	public const Interop.Error ECONNREFUSED = 65550;
	public const Interop.Error ECONNRESET = 65551;
	public const Interop.Error EDEADLK = 65552;
	public const Interop.Error EDESTADDRREQ = 65553;
	public const Interop.Error EDOM = 65554;
	public const Interop.Error EDQUOT = 65555;
	public const Interop.Error EEXIST = 65556;
	public const Interop.Error EFAULT = 65557;
	public const Interop.Error EFBIG = 65558;
	public const Interop.Error EHOSTUNREACH = 65559;
	public const Interop.Error EIDRM = 65560;
	public const Interop.Error EILSEQ = 65561;
	public const Interop.Error EINPROGRESS = 65562;
	public const Interop.Error EINTR = 65563;
	public const Interop.Error EINVAL = 65564;
	public const Interop.Error EIO = 65565;
	public const Interop.Error EISCONN = 65566;
	public const Interop.Error EISDIR = 65567;
	public const Interop.Error ELOOP = 65568;
	public const Interop.Error EMFILE = 65569;
	public const Interop.Error EMLINK = 65570;
	public const Interop.Error EMSGSIZE = 65571;
	public const Interop.Error EMULTIHOP = 65572;
	public const Interop.Error ENAMETOOLONG = 65573;
	public const Interop.Error ENETDOWN = 65574;
	public const Interop.Error ENETRESET = 65575;
	public const Interop.Error ENETUNREACH = 65576;
	public const Interop.Error ENFILE = 65577;
	public const Interop.Error ENOBUFS = 65578;
	public const Interop.Error ENODEV = 65580;
	public const Interop.Error ENOENT = 65581;
	public const Interop.Error ENOEXEC = 65582;
	public const Interop.Error ENOLCK = 65583;
	public const Interop.Error ENOLINK = 65584;
	public const Interop.Error ENOMEM = 65585;
	public const Interop.Error ENOMSG = 65586;
	public const Interop.Error ENOPROTOOPT = 65587;
	public const Interop.Error ENOSPC = 65588;
	public const Interop.Error ENOSYS = 65591;
	public const Interop.Error ENOTCONN = 65592;
	public const Interop.Error ENOTDIR = 65593;
	public const Interop.Error ENOTEMPTY = 65594;
	public const Interop.Error ENOTSOCK = 65596;
	public const Interop.Error ENOTSUP = 65597;
	public const Interop.Error ENOTTY = 65598;
	public const Interop.Error ENXIO = 65599;
	public const Interop.Error EOVERFLOW = 65600;
	public const Interop.Error EPERM = 65602;
	public const Interop.Error EPIPE = 65603;
	public const Interop.Error EPROTO = 65604;
	public const Interop.Error EPROTONOSUPPORT = 65605;
	public const Interop.Error EPROTOTYPE = 65606;
	public const Interop.Error ERANGE = 65607;
	public const Interop.Error EROFS = 65608;
	public const Interop.Error ESPIPE = 65609;
	public const Interop.Error ESRCH = 65610;
	public const Interop.Error ESTALE = 65611;
	public const Interop.Error ETIMEDOUT = 65613;
	public const Interop.Error ETXTBSY = 65614;
	public const Interop.Error EXDEV = 65615;
	public const Interop.Error ESOCKTNOSUPPORT = 65630;
	public const Interop.Error EPFNOSUPPORT = 65632;
	public const Interop.Error ESHUTDOWN = 65644;
	public const Interop.Error EHOSTDOWN = 65648;
	public const Interop.Error ENODATA = 65649;
	public const Interop.Error EOPNOTSUPP = 65597;
	public const Interop.Error EWOULDBLOCK = 65542;
}

// Dll : mscorlib.dll
// Namespace: 
internal struct ErrorInfo // TypeDefIndex: 39822
{

	// Fields
	private Interop.Error _error; // 0x0
	private int _rawErrno; // 0x4

	// Properties
	internal Interop.Error Error { get; }
	internal int RawErrno { get; }

	// Methods

	// RVA: 0x897B024 Offset: 0x897B024 VA: 0x897B024
	internal void .ctor(int errno) { }

	// RVA: 0x897B100 Offset: 0x897B100 VA: 0x897B100
	internal void .ctor(Interop.Error error) { }

	// RVA: 0x897B118 Offset: 0x897B118 VA: 0x897B118
	internal Interop.Error get_Error() { }

	// RVA: 0x897AE04 Offset: 0x897AE04 VA: 0x897AE04
	internal int get_RawErrno() { }

	// RVA: 0x897AEA4 Offset: 0x897AEA4 VA: 0x897AEA4
	internal string GetErrorMessage() { }

	// RVA: 0x897B2D0 Offset: 0x897B2D0 VA: 0x897B2D0 Slot: 3
	public override string ToString() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal static class Sys // TypeDefIndex: 39828
{

	// Fields
	internal static readonly bool CanSetHiddenFlag; // 0x0

	// Methods

	// RVA: 0x897ABB8 Offset: 0x897ABB8 VA: 0x897ABB8
	internal static Interop.ErrorInfo GetLastErrorInfo() { }

	// RVA: 0x897B1CC Offset: 0x897B1CC VA: 0x897B1CC
	internal static string StrError(int platformErrno) { }

	// RVA: 0x897B090 Offset: 0x897B090 VA: 0x897B090
	internal static extern Interop.Error ConvertErrorPlatformToPal(int platformErrno) { }

	// RVA: 0x897B128 Offset: 0x897B128 VA: 0x897B128
	internal static extern int ConvertErrorPalToPlatform(Interop.Error error) { }

	// RVA: 0x897B3FC Offset: 0x897B3FC VA: 0x897B3FC
	private static extern byte* StrErrorR(int platformErrno, byte* buffer, int bufferSize) { }

	// RVA: 0x897B020 Offset: 0x897B020 VA: 0x897B020
	internal static extern void GetNonCryptographicallySecureRandomBytes(byte* buffer, int length) { }

	// RVA: 0x897B400 Offset: 0x897B400 VA: 0x897B400
	internal static extern IntPtr OpenDir(string path) { }

	// RVA: 0x897B438 Offset: 0x897B438 VA: 0x897B438
	internal static extern int GetReadDirRBufferSize() { }

	// RVA: 0x897B43C Offset: 0x897B43C VA: 0x897B43C
	internal static extern int ReadDirR(IntPtr dir, byte* buffer, int bufferSize, out Interop.Sys.DirectoryEntry outputEntry) { }

	// RVA: 0x897B440 Offset: 0x897B440 VA: 0x897B440
	internal static extern int CloseDir(IntPtr dir) { }

	// RVA: 0x897B468 Offset: 0x897B468 VA: 0x897B468
	private static extern int ReadLink(string path, byte[] buffer, int bufferSize) { }

	// RVA: 0x897B4C0 Offset: 0x897B4C0 VA: 0x897B4C0
	public static string ReadLink(string path) { }

	// RVA: 0x897B9CC Offset: 0x897B9CC VA: 0x897B9CC
	internal static extern int Stat(string path, out Interop.Sys.FileStatus output) { }

	// RVA: 0x897BA0C Offset: 0x897BA0C VA: 0x897BA0C
	internal static extern int LStat(string path, out Interop.Sys.FileStatus output) { }

	// RVA: 0x897BA4C Offset: 0x897BA4C VA: 0x897BA4C
	internal static extern int Symlink(string target, string linkPath) { }

	// RVA: 0x897BAAC Offset: 0x897BAAC VA: 0x897BAAC
	internal static extern int CopyFile(SafeFileHandle source, SafeFileHandle destination) { }

	// RVA: 0x897BBA0 Offset: 0x897BBA0 VA: 0x897BBA0
	internal static extern uint GetEGid() { }

	// RVA: 0x897BBA4 Offset: 0x897BBA4 VA: 0x897BBA4
	internal static extern uint GetEUid() { }

	// RVA: 0x897BBA8 Offset: 0x897BBA8 VA: 0x897BBA8
	private static extern int LChflagsCanSetHiddenFlag() { }

	// RVA: 0x897BBAC Offset: 0x897BBAC VA: 0x897BBAC
	internal static extern int Link(string source, string link) { }

	// RVA: 0x897BC0C Offset: 0x897BC0C VA: 0x897BC0C
	internal static extern int MkDir(string path, int mode) { }

	// RVA: 0x897BC4C Offset: 0x897BC4C VA: 0x897BC4C
	internal static extern int Rename(string oldPath, string newPath) { }

	// RVA: 0x897BCAC Offset: 0x897BCAC VA: 0x897BCAC
	internal static extern int RmDir(string path) { }

	// RVA: 0x897BCE4 Offset: 0x897BCE4 VA: 0x897BCE4
	internal static extern int Stat(ref byte path, out Interop.Sys.FileStatus output) { }

	// RVA: 0x897BD0C Offset: 0x897BD0C VA: 0x897BD0C
	internal static int Stat(ReadOnlySpan<char> path, out Interop.Sys.FileStatus output) { }

	// RVA: 0x897BE5C Offset: 0x897BE5C VA: 0x897BE5C
	internal static extern int LStat(ref byte path, out Interop.Sys.FileStatus output) { }

	// RVA: 0x897BE84 Offset: 0x897BE84 VA: 0x897BE84
	internal static int LStat(ReadOnlySpan<char> path, out Interop.Sys.FileStatus output) { }

	// RVA: 0x897BFD4 Offset: 0x897BFD4 VA: 0x897BFD4
	internal static extern int Unlink(string pathname) { }

	// RVA: 0x897C00C Offset: 0x897C00C VA: 0x897C00C
	internal static int DoubleToString(double value, byte* format, byte* buffer, int bufferLength) { }

	// RVA: 0x897C010 Offset: 0x897C010 VA: 0x897C010
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
internal enum NodeType // TypeDefIndex: 39823
{

	// Fields
	public int value__; // 0x0
	public const Interop.Sys.NodeType DT_UNKNOWN = 0;
	public const Interop.Sys.NodeType DT_FIFO = 1;
	public const Interop.Sys.NodeType DT_CHR = 2;
	public const Interop.Sys.NodeType DT_DIR = 4;
	public const Interop.Sys.NodeType DT_BLK = 6;
	public const Interop.Sys.NodeType DT_REG = 8;
	public const Interop.Sys.NodeType DT_LNK = 10;
	public const Interop.Sys.NodeType DT_SOCK = 12;
	public const Interop.Sys.NodeType DT_WHT = 14;
}

// Dll : mscorlib.dll
// Namespace: 
internal struct DirectoryEntry // TypeDefIndex: 39824
{

	// Fields
	internal byte* Name; // 0x0
	internal int NameLength; // 0x8
	internal Interop.Sys.NodeType InodeType; // 0xC

	// Methods

	// RVA: 0x897C068 Offset: 0x897C068 VA: 0x897C068
	internal ReadOnlySpan<char> GetName(Span<char> buffer) { }
}

// Dll : mscorlib.dll
// Namespace: 
internal struct FileStatus // TypeDefIndex: 39825
{

	// Fields
	internal Interop.Sys.FileStatusFlags Flags; // 0x0
	internal int Mode; // 0x4
	internal uint Uid; // 0x8
	internal uint Gid; // 0xC
	internal long Size; // 0x10
	internal long ATime; // 0x18
	internal long ATimeNsec; // 0x20
	internal long MTime; // 0x28
	internal long MTimeNsec; // 0x30
	internal long CTime; // 0x38
	internal long CTimeNsec; // 0x40
	internal long BirthTime; // 0x48
	internal long BirthTimeNsec; // 0x50
	internal long Dev; // 0x58
	internal long Ino; // 0x60
	internal uint UserFlags; // 0x68
}

// Dll : mscorlib.dll
// Namespace: 
[Flags]
internal enum FileStatusFlags // TypeDefIndex: 39826
{

	// Fields
	public int value__; // 0x0
	public const Interop.Sys.FileStatusFlags None = 0;
	public const Interop.Sys.FileStatusFlags HasBirthTime = 1;
}

// Dll : mscorlib.dll
// Namespace: 
[Flags]
internal enum Permissions // TypeDefIndex: 39827
{

	// Fields
	public int value__; // 0x0
	public const Interop.Sys.Permissions Mask = 511;
	public const Interop.Sys.Permissions S_IRWXU = 448;
	public const Interop.Sys.Permissions S_IRUSR = 256;
	public const Interop.Sys.Permissions S_IWUSR = 128;
	public const Interop.Sys.Permissions S_IXUSR = 64;
	public const Interop.Sys.Permissions S_IRWXG = 56;
	public const Interop.Sys.Permissions S_IRGRP = 32;
	public const Interop.Sys.Permissions S_IWGRP = 16;
	public const Interop.Sys.Permissions S_IXGRP = 8;
	public const Interop.Sys.Permissions S_IRWXO = 7;
	public const Interop.Sys.Permissions S_IROTH = 4;
	public const Interop.Sys.Permissions S_IWOTH = 2;
	public const Interop.Sys.Permissions S_IXOTH = 1;
}
