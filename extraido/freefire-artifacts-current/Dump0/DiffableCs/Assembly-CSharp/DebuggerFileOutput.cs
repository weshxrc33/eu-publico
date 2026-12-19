// Dll : Assembly-CSharp.dll
// Namespace: 
public class DebuggerFileOutput : MonoBehaviour // TypeDefIndex: 560
{

	// Fields
	public static DebuggerFileOutput instance; // 0x0
	private List<string> m_OutputText; // 0x20
	private List<string> m_OutputTextBackendLog; // 0x28
	public const string RTC_LOG_NAME = "ffrtc_log.txt";
	public const string MAGICVOICE_LOG_NAME1 = "ff_magicvoice_log.txt";
	public const string MAGICVOICE_LOG_NAME2 = "ff_magicvoice_engine_log.txt";
	public const string RESHOTUPDATE_LOG_NAME = "HotUpdateFile";
	public const int FixedSizeMsgQueueLength = 4;
	public const string BackendJsonLogDirName = "BackendJsonLog";
	private string[] m_FixedSizeMsgQueue; // 0x30
	private int m_DroppedFixedSizeMsgs; // 0x38
	private int m_FixedSizeMsgQueueSize; // 0x3C
	private string m_OutputFilePath; // 0x40
	private StreamWriter m_Writer; // 0x48
	private string m_OutputFilePathBackendJson; // 0x50
	private StreamWriter m_WriterBackendJson; // 0x58
	private BackendLogRsaEncryptor m_BackendLogEncryptor; // 0x60
	private const int BackendLogEncryptMaxFailCount = 3;
	private int m_BackendLogEncryptFailCount; // 0x68
	private bool m_BackendLogEncryptDisabledByMaxFail; // 0x6C
	private JsonWriter m_BackendJsonWriter; // 0x70

	// Properties
	public string OutputFilePath { get; }
	public StreamWriter WriterBackendJson { get; }
	private JsonWriter BackendLogJsonWriter { get; }

	// Methods

	// RVA: 0x4B1B048 Offset: 0x4B1B048 VA: 0x4B1B048
	public void AddToFixedSizeQueueNoLock(string msg) { }

	// RVA: 0x4B1B0A4 Offset: 0x4B1B0A4 VA: 0x4B1B0A4
	public string get_OutputFilePath() { }

	// RVA: 0x4B1B0AC Offset: 0x4B1B0AC VA: 0x4B1B0AC
	public StreamWriter get_WriterBackendJson() { }

	// RVA: 0x4B1B280 Offset: 0x4B1B280 VA: 0x4B1B280
	private void Awake() { }

	// RVA: 0x4B1B464 Offset: 0x4B1B464 VA: 0x4B1B464
	private void Update() { }

	// RVA: 0x4B1BC34 Offset: 0x4B1BC34 VA: 0x4B1BC34
	private void OnDestroy() { }

	// RVA: 0x4B1BD4C Offset: 0x4B1BD4C VA: 0x4B1BD4C
	public void Log(string msg) { }

	// RVA: 0x4B1C0FC Offset: 0x4B1C0FC VA: 0x4B1C0FC
	private JsonWriter get_BackendLogJsonWriter() { }

	// RVA: 0x4B1C208 Offset: 0x4B1C208 VA: 0x4B1C208
	public void LogBackendJson(object msg, string prefix = "") { }

	// RVA: 0x4B1C49C Offset: 0x4B1C49C VA: 0x4B1C49C
	public string ObjectToJson(object obj) { }

	// RVA: 0x4B1B468 Offset: 0x4B1B468 VA: 0x4B1B468
	public void Flush() { }

	// RVA: 0x4B1C69C Offset: 0x4B1C69C VA: 0x4B1C69C
	public void FlushToFile() { }

	// RVA: 0x4B1BC94 Offset: 0x4B1BC94 VA: 0x4B1BC94
	public void Close() { }

	// RVA: 0x4B1C6E4 Offset: 0x4B1C6E4 VA: 0x4B1C6E4
	public static string GetLogDir() { }

	// RVA: 0x4B1C754 Offset: 0x4B1C754 VA: 0x4B1C754
	public static List<FileInfo> GetAllLogInfo() { }

	// RVA: 0x4B1C9E0 Offset: 0x4B1C9E0 VA: 0x4B1C9E0
	public void RestartWriterAsAppend() { }

	// RVA: 0x4B1CABC Offset: 0x4B1CABC VA: 0x4B1CABC
	public void .ctor() { }
}
