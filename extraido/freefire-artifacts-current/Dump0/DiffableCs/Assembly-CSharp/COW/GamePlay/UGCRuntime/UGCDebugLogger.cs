// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCDebugLogger // TypeDefIndex: 38310
{

	// Fields
	public static string UGC_COMMON; // 0x0
	public static bool IsLogEnabled; // 0x8
	public static bool IsLog2ClientConsole; // 0x9
	private UGCRuntime ugcRuntime; // 0x10
	private IGameBridge bridgingGame; // 0x18
	private bool debugEvent; // 0x20
	private bool debugFunction; // 0x21
	private List<string> debugEventWhitelist; // 0x28
	private List<string> debugEventBlacklist; // 0x30
	private List<string> debugFunctionWhitelist; // 0x38
	private List<string> debugFunctionBlacklist; // 0x40
	private int perFrameLogsLimit; // 0x48
	private StackContext curStack; // 0x50
	private UIModelUGCDebugger debugger; // 0x58

	// Methods

	// RVA: 0x6F53AA0 Offset: 0x6F53AA0 VA: 0x6F53AA0
	public UGCDebugLogger Create(IGameBridge bridgingGame, UGCRuntime ugcRuntime) { }

	// RVA: 0x6F53CDC Offset: 0x6F53CDC VA: 0x6F53CDC
	public void OnTickEventHandle() { }

	// RVA: 0x6F53D4C Offset: 0x6F53D4C VA: 0x6F53D4C
	public bool IsLogEnable() { }

	// RVA: 0x6F53F54 Offset: 0x6F53F54 VA: 0x6F53F54
	public void ForceLog(LOGGER_CHANNEL channel, object[] msgs) { }

	// RVA: 0x6F54468 Offset: 0x6F54468 VA: 0x6F54468
	private void _Log(LOGGER_CHANNEL channel, object[] msgs) { }

	// RVA: 0x6F54500 Offset: 0x6F54500 VA: 0x6F54500
	public void LogInfo(object[] msgs) { }

	// RVA: 0x6F545BC Offset: 0x6F545BC VA: 0x6F545BC
	public void LogDebug(object[] msgs) { }

	// RVA: 0x6F54680 Offset: 0x6F54680 VA: 0x6F54680
	public void LogWarning(object[] msgs) { }

	// RVA: 0x6F5473C Offset: 0x6F5473C VA: 0x6F5473C
	public void LogError(object[] msgs) { }

	// RVA: 0x6F547F8 Offset: 0x6F547F8 VA: 0x6F547F8
	private void PrintOnFE(uint logType, string graphID, string context) { }

	// RVA: 0x6F54208 Offset: 0x6F54208 VA: 0x6F54208
	public void LogConsole(int logType, string logText, string codeID = "") { }

	// RVA: 0x6F54878 Offset: 0x6F54878 VA: 0x6F54878
	public void .ctor() { }

	// RVA: 0x6F54970 Offset: 0x6F54970 VA: 0x6F54970
	private static void .cctor() { }
}
