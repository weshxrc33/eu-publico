// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelUGCDebugger : UIBaseModel // TypeDefIndex: 27369
{

	// Fields
	public Dictionary<string, UIModelUGCDebugger.VariableValue> VariableWatch; // 0x20
	private Dictionary<string, UIModelUGCDebugger.BreakpointStatus> m_localBreakPoints; // 0x28
	private Dictionary<string, UIModelUGCDebugger.BreakpointStatus> m_breakPoints; // 0x30
	private List<UIModelUGCDebugger.DebuggerContext> m_debuggerContextList; // 0x38
	private int m_currentDebuggerContext; // 0x40
	private bool m_debugEnabled; // 0x44
	private bool m_WaitingForDatabaseResponse; // 0x45
	private Action m_PendingQuitAction; // 0x48
	private uint m_DatabaseGetTimeoutDelayCall; // 0x50
	public List<UIModelUGCDebugger.LogData> AllLogs; // 0x58
	private List<UIModelUGCDebugger.LogData> m_pendingLogs; // 0x60
	private float m_beginDebugTimeThisTime; // 0x68
	private uint m_totalDebugCountThisTime; // 0x6C
	private float m_totalDebugTimeThisTime; // 0x70

	// Properties
	public Dictionary<string, UIModelUGCDebugger.BreakpointStatus> BreakPoints { get; }
	public Dictionary<string, UIModelUGCDebugger.BreakpointStatus> LocalBreakPoints { get; }
	public List<UIModelUGCDebugger.DebuggerContext> AllDebuggerContext { get; }
	public int CurrentDebuggerContext { get; set; }
	public uint TotalDebugCount { get; }
	public uint TotalDebugTime { get; }

	// Methods

	// RVA: 0x4D933B8 Offset: 0x4D933B8 VA: 0x4D933B8
	public Dictionary<string, UIModelUGCDebugger.BreakpointStatus> get_BreakPoints() { }

	// RVA: 0x4D93418 Offset: 0x4D93418 VA: 0x4D93418
	public Dictionary<string, UIModelUGCDebugger.BreakpointStatus> get_LocalBreakPoints() { }

	// RVA: 0x4D93478 Offset: 0x4D93478 VA: 0x4D93478
	public List<UIModelUGCDebugger.DebuggerContext> get_AllDebuggerContext() { }

	// RVA: 0x4D934D0 Offset: 0x4D934D0 VA: 0x4D934D0
	public int get_CurrentDebuggerContext() { }

	// RVA: 0x4D93530 Offset: 0x4D93530 VA: 0x4D93530
	public void set_CurrentDebuggerContext(int value) { }

	// RVA: 0x4D93598 Offset: 0x4D93598 VA: 0x4D93598
	public void AddBreakPoint(string codeID) { }

	// RVA: 0x4D93750 Offset: 0x4D93750 VA: 0x4D93750
	public void ToggleBreakPoint(string codeID, bool isRemove) { }

	// RVA: 0x4D93988 Offset: 0x4D93988 VA: 0x4D93988
	public void Step() { }

	// RVA: 0x4D93C38 Offset: 0x4D93C38 VA: 0x4D93C38
	public void Continue() { }

	// RVA: 0x4D93D3C Offset: 0x4D93D3C VA: 0x4D93D3C
	public void Pause() { }

	[IDTag(0)]
	// RVA: 0x4D93E1C Offset: 0x4D93E1C VA: 0x4D93E1C
	public void RequestVariable(List<string> variableNameList) { }

	[IDTag(1)]
	// RVA: 0x4D93F80 Offset: 0x4D93F80 VA: 0x4D93F80
	public void RequestVariable(UIModelUGCDebugger.DebuggerContext dbgCtx) { }

	// RVA: 0x4D940EC Offset: 0x4D940EC VA: 0x4D940EC
	public void ExecGMCmd(NGGOECPJEFN gmCmdID) { }

	// RVA: 0x4D9431C Offset: 0x4D9431C VA: 0x4D9431C
	private int MapGMCmdToDebugCommandType(int gmCmdID) { }

	// RVA: 0x4D9438C Offset: 0x4D9438C VA: 0x4D9438C
	public void OnDebugInformation(List<string> breakPointList) { }

	// RVA: 0x4D94768 Offset: 0x4D94768 VA: 0x4D94768
	public void OnBreakpointHited(int contextID, string hitCodeID) { }

	// RVA: 0x4D949B4 Offset: 0x4D949B4 VA: 0x4D949B4
	public void OnDebuggerContextSuspend(int contextID) { }

	// RVA: 0x4D94B9C Offset: 0x4D94B9C VA: 0x4D94B9C
	public void OnVariableResponse(int contextID, List<string> varNames, List<string> varValues, List<sbyte> varTypes) { }

	// RVA: 0x4D94F34 Offset: 0x4D94F34 VA: 0x4D94F34
	public void OnCodeParamValueResponse(int contextID, List<string> varValues, List<sbyte> varTypes) { }

	// RVA: 0x4D95268 Offset: 0x4D95268 VA: 0x4D95268
	public void ClearLogs() { }

	// RVA: 0x4D95344 Offset: 0x4D95344 VA: 0x4D95344
	public void OnConsoleLog(int logType, string codeID, string logText, long unixTimeStamp, bool isSystemLog, string logLocText, List<string> logLocTextParams) { }

	// RVA: 0x4D95938 Offset: 0x4D95938 VA: 0x4D95938
	public void ProcessPendingLogs(int perFrameLogsLimit) { }

	// RVA: 0x4D95C88 Offset: 0x4D95C88 VA: 0x4D95C88
	public void OnNotifyCmd(int cmdID) { }

	// RVA: 0x4D960D0 Offset: 0x4D960D0 VA: 0x4D960D0
	public void OnStopDebug() { }

	// RVA: 0x4D93A88 Offset: 0x4D93A88 VA: 0x4D93A88
	public UIModelUGCDebugger.DebuggerContext GetDebugContextByID(int contextID) { }

	// RVA: 0x4D94A8C Offset: 0x4D94A8C VA: 0x4D94A8C
	private void RemoveDebugContext(int contextID) { }

	// RVA: 0x4D962B0 Offset: 0x4D962B0 VA: 0x4D962B0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4D96310 Offset: 0x4D96310 VA: 0x4D96310
	public bool IsDebuggerActive() { }

	// RVA: 0x4D963D0 Offset: 0x4D963D0 VA: 0x4D963D0
	public bool IsDebugSwitchOpened() { }

	// RVA: 0x4D96678 Offset: 0x4D96678 VA: 0x4D96678
	public uint get_TotalDebugCount() { }

	// RVA: 0x4D966D0 Offset: 0x4D966D0 VA: 0x4D966D0
	public uint get_TotalDebugTime() { }

	// RVA: 0x4D96738 Offset: 0x4D96738 VA: 0x4D96738
	public void LogEventClear() { }

	// RVA: 0x4D96070 Offset: 0x4D96070 VA: 0x4D96070
	private void LogEventBeginDebug() { }

	// RVA: 0x4D961E8 Offset: 0x4D961E8 VA: 0x4D961E8
	private void LogEventEndDebug() { }

	// RVA: 0x4D96794 Offset: 0x4D96794 VA: 0x4D96794
	public static UGCRuntime GetUGCClientRuntime() { }

	// RVA: 0x4D96834 Offset: 0x4D96834 VA: 0x4D96834
	public static void ExportAndSaveEditorData(Action<bool> exportCallback) { }

	// RVA: 0x4D96AF4 Offset: 0x4D96AF4 VA: 0x4D96AF4
	public static UGCDebugStartReq BuildUGCDebugStartReq(bool startFromCurCamera, bool isFillFullBot, bool isStrictMode, bool enableBreakPoints, out KLNCPLBIKCL debugSettings, CODKNFLIBBP workflowOverride) { }

	// RVA: 0x4D97A24 Offset: 0x4D97A24 VA: 0x4D97A24
	private static void OnHandleReturnToEdit() { }

	// RVA: 0x4D97B94 Offset: 0x4D97B94 VA: 0x4D97B94
	public static bool ClientStartDebugGame(string serverAdd, ulong serviceRoomID, string secret, string udpHeadSecret, uint mapid, uint gamemode, uint groupmode, uint resourceLevel, bool isRejoin) { }

	// RVA: 0x4D97E88 Offset: 0x4D97E88 VA: 0x4D97E88
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class VariableValue // TypeDefIndex: 27363
{

	// Fields
	public string Name; // 0x10
	public string Value; // 0x18
	public int ValueType; // 0x20

	// Methods

	// RVA: 0x4D98058 Offset: 0x4D98058 VA: 0x4D98058
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DebuggerContext // TypeDefIndex: 27364
{

	// Fields
	public int ContextID; // 0x10
	public string HitCodeID; // 0x18
	public Dictionary<string, UIModelUGCDebugger.VariableValue> StackVariable; // 0x20
	public List<UIModelUGCDebugger.VariableValue> CodeParamVariable; // 0x28

	// Methods

	// RVA: 0x4D94C48 Offset: 0x4D94C48 VA: 0x4D94C48
	public void UpdateVariableValue(List<string> varNames, List<string> varValues, List<sbyte> varTypes, Dictionary<string, UIModelUGCDebugger.VariableValue> watch) { }

	// RVA: 0x4D94FC4 Offset: 0x4D94FC4 VA: 0x4D94FC4
	public void UpdateCodeParamValue(List<string> varValues, List<sbyte> varTypes) { }

	// RVA: 0x4D948D4 Offset: 0x4D948D4 VA: 0x4D948D4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BreakpointStatus // TypeDefIndex: 27365
{

	// Fields
	public string CodeID; // 0x10
	public bool IsEnable; // 0x18

	// Methods

	// RVA: 0x4D93748 Offset: 0x4D93748 VA: 0x4D93748
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LogDataType // TypeDefIndex: 27366
{

	// Fields
	public int value__; // 0x0
	public const UIModelUGCDebugger.LogDataType LOGGER_CHANNEL_DEFAULT = 0;
	public const UIModelUGCDebugger.LogDataType LOGGER_CHANNEL_DEBUG = 1;
	public const UIModelUGCDebugger.LogDataType LOGGER_CHANNEL_INFO = 2;
	public const UIModelUGCDebugger.LogDataType LOGGER_CHANNEL_WARNING = 3;
	public const UIModelUGCDebugger.LogDataType LOGGER_CHANNEL_ERROR = 4;
	public const UIModelUGCDebugger.LogDataType LOGGER_CHANNEL_NUM = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LogData : IEventContext // TypeDefIndex: 27367
{

	// Fields
	public bool IsSystemLog; // 0x10
	public int LogType; // 0x14
	public string CodeID; // 0x18
	public string LogText; // 0x20
	public int LogLocTextID; // 0x28
	public DateTime Time; // 0x30
	public string GraphID; // 0x38
	public string FinalDisplayText; // 0x40
	public bool IsExportLog; // 0x48
	public string Category; // 0x50
	public Action<string> EditAction; // 0x58
	public bool CanEdit; // 0x60

	// Methods

	// RVA: 0x4D95844 Offset: 0x4D95844 VA: 0x4D95844
	public void BuildFinalDisplayText() { }

	// RVA: 0x4D9583C Offset: 0x4D9583C VA: 0x4D9583C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass60_0 // TypeDefIndex: 27368
{

	// Fields
	public BNOIPMIBMLF game; // 0x10
	public Action<bool> exportCallback; // 0x18
	public UIModelSceneEdit sceneEdit; // 0x20

	// Methods

	// RVA: 0x4D96AEC Offset: 0x4D96AEC VA: 0x4D96AEC
	public void .ctor() { }

	// RVA: 0x4D98060 Offset: 0x4D98060 VA: 0x4D98060
	internal void <ExportAndSaveEditorData>b__0(bool result) { }
}
