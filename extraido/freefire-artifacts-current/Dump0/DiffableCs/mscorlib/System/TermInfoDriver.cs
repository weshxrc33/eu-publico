// Dll : mscorlib.dll
// Namespace: System
internal class TermInfoDriver : IConsoleDriver // TypeDefIndex: 40206
{

	// Fields
	private static int* native_terminal_size; // 0x0
	private static int terminal_size; // 0x8
	private static readonly string[] locations; // 0x10
	private TermInfoReader reader; // 0x10
	private int cursorLeft; // 0x18
	private int cursorTop; // 0x1C
	private string title; // 0x20
	private string titleFormat; // 0x28
	private bool cursorVisible; // 0x30
	private string csrVisible; // 0x38
	private string csrInvisible; // 0x40
	private string clear; // 0x48
	private string bell; // 0x50
	private string term; // 0x58
	private StreamReader stdin; // 0x60
	private CStreamWriter stdout; // 0x68
	private int windowWidth; // 0x70
	private int windowHeight; // 0x74
	private int bufferHeight; // 0x78
	private int bufferWidth; // 0x7C
	private char[] buffer; // 0x80
	private int readpos; // 0x88
	private int writepos; // 0x8C
	private string keypadXmit; // 0x90
	private string keypadLocal; // 0x98
	private bool inited; // 0xA0
	private object initLock; // 0xA8
	private bool initKeys; // 0xB0
	private string origPair; // 0xB8
	private string origColors; // 0xC0
	private string cursorAddress; // 0xC8
	private ConsoleColor fgcolor; // 0xD0
	private string setfgcolor; // 0xD8
	private string setbgcolor; // 0xE0
	private int maxColors; // 0xE8
	private bool noGetPosition; // 0xEC
	private Hashtable keymap; // 0xF0
	private ByteMatcher rootmap; // 0xF8
	private int rl_startx; // 0x100
	private int rl_starty; // 0x104
	private byte[] control_characters; // 0x108
	private static readonly int[] _consoleColorToAnsiCode; // 0x18
	private char[] echobuf; // 0x110
	private int echon; // 0x118

	// Properties
	public bool Initialized { get; }
	public int WindowHeight { get; }
	public int WindowWidth { get; }

	// Methods

	// RVA: 0x8BCFE74 Offset: 0x8BCFE74 VA: 0x8BCFE74
	private static string TryTermInfoDir(string dir, string term) { }

	// RVA: 0x8BCFF98 Offset: 0x8BCFF98 VA: 0x8BCFF98
	private static string SearchTerminfo(string term) { }

	// RVA: 0x8BD0114 Offset: 0x8BD0114 VA: 0x8BD0114
	private void WriteConsole(string str) { }

	// RVA: 0x8BC509C Offset: 0x8BC509C VA: 0x8BC509C
	public void .ctor(string term) { }

	// RVA: 0x8BD04A4 Offset: 0x8BD04A4 VA: 0x8BD04A4 Slot: 5
	public bool get_Initialized() { }

	// RVA: 0x8BD04AC Offset: 0x8BD04AC VA: 0x8BD04AC Slot: 6
	public void Init() { }

	// RVA: 0x8BD13C4 Offset: 0x8BD13C4 VA: 0x8BD13C4
	private void IncrementX() { }

	// RVA: 0x8BD14D0 Offset: 0x8BD14D0 VA: 0x8BD14D0
	public void WriteSpecialKey(ConsoleKeyInfo key) { }

	// RVA: 0x8BD18DC Offset: 0x8BD18DC VA: 0x8BD18DC
	public void WriteSpecialKey(char c) { }

	// RVA: 0x8BD1BD4 Offset: 0x8BD1BD4 VA: 0x8BD1BD4
	public bool IsSpecialKey(ConsoleKeyInfo key) { }

	// RVA: 0x8BD1D08 Offset: 0x8BD1D08 VA: 0x8BD1D08
	public bool IsSpecialKey(char c) { }

	// RVA: 0x8BD1054 Offset: 0x8BD1054 VA: 0x8BD1054
	private void GetCursorPosition() { }

	// RVA: 0x8BD1F90 Offset: 0x8BD1F90 VA: 0x8BD1F90
	private void CheckWindowDimensions() { }

	// RVA: 0x8BD1498 Offset: 0x8BD1498 VA: 0x8BD1498 Slot: 7
	public int get_WindowHeight() { }

	// RVA: 0x8BD1460 Offset: 0x8BD1460 VA: 0x8BD1460 Slot: 8
	public int get_WindowWidth() { }

	// RVA: 0x8BD1E98 Offset: 0x8BD1E98 VA: 0x8BD1E98
	private void AddToBuffer(int b) { }

	// RVA: 0x8BD21D8 Offset: 0x8BD21D8 VA: 0x8BD21D8
	private void AdjustBuffer() { }

	// RVA: 0x8BD1A6C Offset: 0x8BD1A6C VA: 0x8BD1A6C
	private ConsoleKeyInfo CreateKeyInfoFromInt(int n, bool alt) { }

	// RVA: 0x8BD21EC Offset: 0x8BD21EC VA: 0x8BD21EC
	private object GetKeyFromBuffer(bool cooked) { }

	// RVA: 0x8BD2D08 Offset: 0x8BD2D08 VA: 0x8BD2D08
	private ConsoleKeyInfo ReadKeyInternal(out bool fresh) { }

	// RVA: 0x8BD3224 Offset: 0x8BD3224 VA: 0x8BD3224
	private bool InputPending() { }

	// RVA: 0x8BD3254 Offset: 0x8BD3254 VA: 0x8BD3254
	private void QueueEcho(char c) { }

	// RVA: 0x8BD336C Offset: 0x8BD336C VA: 0x8BD336C
	private void Echo(ConsoleKeyInfo key) { }

	// RVA: 0x8BD33EC Offset: 0x8BD33EC VA: 0x8BD33EC
	private void EchoFlush() { }

	// RVA: 0x8BD3430 Offset: 0x8BD3430 VA: 0x8BD3430
	public int Read([In] [Out] char[] dest, int index, int count) { }

	// RVA: 0x8BD382C Offset: 0x8BD382C VA: 0x8BD382C Slot: 4
	public ConsoleKeyInfo ReadKey(bool intercept) { }

	// RVA: 0x8BD3904 Offset: 0x8BD3904 VA: 0x8BD3904 Slot: 9
	public string ReadLine() { }

	// RVA: 0x8BD3B6C Offset: 0x8BD3B6C VA: 0x8BD3B6C
	public string ReadToEnd() { }

	// RVA: 0x8BD390C Offset: 0x8BD390C VA: 0x8BD390C
	private string ReadUntilConditionInternal(bool haltOnNewLine) { }

	// RVA: 0x8BD169C Offset: 0x8BD169C VA: 0x8BD169C Slot: 10
	public void SetCursorPosition(int left, int top) { }

	// RVA: 0x8BD3D48 Offset: 0x8BD3D48 VA: 0x8BD3D48
	private void CreateKeyMap() { }

	// RVA: 0x8BD3084 Offset: 0x8BD3084 VA: 0x8BD3084
	private void InitKeys() { }

	// RVA: 0x8BD5F5C Offset: 0x8BD5F5C VA: 0x8BD5F5C
	private void AddStringMapping(TermInfoStrings s) { }

	// RVA: 0x8BD627C Offset: 0x8BD627C VA: 0x8BD627C
	private static void .cctor() { }
}
