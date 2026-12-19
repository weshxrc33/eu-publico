// Dll : Assembly-CSharp.dll
// Namespace: TsiU
public class TLogger : TStaticHelperBase<TLogger> // TypeDefIndex: 2580
{

	// Fields
	private bool[] _enabledChannel; // 0x18
	private List<TILoggerListener> _listeners; // 0x20

	// Methods

	// RVA: 0x241B608 Offset: 0x241B608 VA: 0x241B608
	public static void DEBUG(string msg) { }

	// RVA: 0x241B200 Offset: 0x241B200 VA: 0x241B200
	public static void WARNING(string msg) { }

	// RVA: 0x241BA70 Offset: 0x241BA70 VA: 0x241BA70
	public static void INFO(string msg) { }

	// RVA: 0x241BAD8 Offset: 0x241BAD8 VA: 0x241BAD8
	public static void TODO(string msg) { }

	// RVA: 0x241BB40 Offset: 0x241BB40 VA: 0x241BB40
	public static void ERROR(string msg) { }

	// RVA: 0x241BBA8 Offset: 0x241BBA8 VA: 0x241BBA8
	public static void PROFILE(string msg) { }

	// RVA: 0x241BC10 Offset: 0x241BC10 VA: 0x241BC10 Slot: 4
	protected override void onInit() { }

	// RVA: 0x241BCEC Offset: 0x241BCEC VA: 0x241BCEC
	public void EnableChannel(TLogger.LOGGER_CHANNEL channel, bool isEnabled) { }

	// RVA: 0x241BD6C Offset: 0x241BD6C VA: 0x241BD6C
	public void AddLogListener(TILoggerListener listener) { }

	// RVA: 0x241B670 Offset: 0x241B670 VA: 0x241B670
	public void Log(string msg, TLogger.LOGGER_CHANNEL channel, bool simpleMode) { }

	// RVA: 0x241BEA0 Offset: 0x241BEA0 VA: 0x241BEA0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LOGGER_CHANNEL // TypeDefIndex: 2578
{

	// Fields
	public int value__; // 0x0
	public const TLogger.LOGGER_CHANNEL DEFAULT = 0;
	public const TLogger.LOGGER_CHANNEL WARNING = 1;
	public const TLogger.LOGGER_CHANNEL INFO = 2;
	public const TLogger.LOGGER_CHANNEL TODO = 3;
	public const TLogger.LOGGER_CHANNEL ERROR = 4;
	public const TLogger.LOGGER_CHANNEL DEBUG = 5;
	public const TLogger.LOGGER_CHANNEL PROFILE = 6;
	public const TLogger.LOGGER_CHANNEL NUM = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LOGGER_REDIRECTION // TypeDefIndex: 2579
{

	// Fields
	public int value__; // 0x0
	public const TLogger.LOGGER_REDIRECTION CONSOLE = 0;
	public const TLogger.LOGGER_REDIRECTION STRING = 1;
	public const TLogger.LOGGER_REDIRECTION FILE = 2;
}
