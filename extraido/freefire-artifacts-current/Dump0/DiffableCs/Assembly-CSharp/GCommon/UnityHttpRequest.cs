// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UnityHttpRequest : IHttpRequest // TypeDefIndex: 39048
{

	// Fields
	public static bool DelegateCheck; // 0x0
	private const int MAX_RETRY_COUNT = 5;
	public string URL; // 0x10
	[CompilerGenerated]
	private string <Cmd>k__BackingField; // 0x18
	public float Timeout; // 0x20
	public byte[] Data; // 0x28
	public object BackendLogData; // 0x30
	public Dictionary<string, string> Headers; // 0x38
	public UnityWebRequest Request; // 0x40
	public StreamingDownloadHandler DownloadHandler; // 0x48
	public Action<HttpErrorCode, byte[], int> OnFinished; // 0x50
	public Action<byte[], int, int> OnUpdate; // 0x58
	public uint HttpOption; // 0x60
	public int PreHandledContentLen; // 0x64
	public int PreContentLen; // 0x68
	[CompilerGenerated]
	private bool <IsDone>k__BackingField; // 0x6C
	public bool IsTimeOut; // 0x6D
	private HttpManager.Priority priority; // 0x70
	public int StartFrameCount; // 0x74
	public HttpRequestState State; // 0x78
	private int m_SendCount; // 0x7C
	private float m_ReqStartTime; // 0x80
	private float m_LastActiveTime; // 0x84
	[CompilerGenerated]
	private string <LastHttpErrorMessage>k__BackingField; // 0x88
	[CompilerGenerated]
	private string <LastHttpTransportErrorMessage>k__BackingField; // 0x90
	private HttpErrorCode m_LastHttpErrorCode; // 0x98

	// Properties
	public string Cmd { get; set; }
	public bool IsDone { get; set; }
	public HttpManager.Priority Priority { get; set; }
	public string LastHttpErrorMessage { get; set; }
	public string LastHttpTransportErrorMessage { get; set; }
	public HttpErrorCode LastHttpErrorCode { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x71BDFE8 Offset: 0x71BDFE8 VA: 0x71BDFE8 Slot: 6
	public string get_Cmd() { }

	[CompilerGenerated]
	// RVA: 0x71BDFF0 Offset: 0x71BDFF0 VA: 0x71BDFF0 Slot: 7
	public void set_Cmd(string value) { }

	[CompilerGenerated]
	// RVA: 0x71BDFF8 Offset: 0x71BDFF8 VA: 0x71BDFF8 Slot: 11
	public bool get_IsDone() { }

	[CompilerGenerated]
	// RVA: 0x71BE000 Offset: 0x71BE000 VA: 0x71BE000 Slot: 12
	public void set_IsDone(bool value) { }

	// RVA: 0x71BE008 Offset: 0x71BE008 VA: 0x71BE008 Slot: 4
	public HttpManager.Priority get_Priority() { }

	// RVA: 0x71BE010 Offset: 0x71BE010 VA: 0x71BE010 Slot: 5
	public void set_Priority(HttpManager.Priority value) { }

	[CompilerGenerated]
	// RVA: 0x71BE018 Offset: 0x71BE018 VA: 0x71BE018 Slot: 8
	public string get_LastHttpErrorMessage() { }

	[CompilerGenerated]
	// RVA: 0x71BE020 Offset: 0x71BE020 VA: 0x71BE020
	private void set_LastHttpErrorMessage(string value) { }

	[CompilerGenerated]
	// RVA: 0x71BE028 Offset: 0x71BE028 VA: 0x71BE028 Slot: 9
	public string get_LastHttpTransportErrorMessage() { }

	[CompilerGenerated]
	// RVA: 0x71BE030 Offset: 0x71BE030 VA: 0x71BE030
	private void set_LastHttpTransportErrorMessage(string value) { }

	// RVA: 0x71BE038 Offset: 0x71BE038 VA: 0x71BE038 Slot: 10
	public HttpErrorCode get_LastHttpErrorCode() { }

	// RVA: 0x71BE040 Offset: 0x71BE040 VA: 0x71BE040
	private void set_LastHttpErrorCode(HttpErrorCode value) { }

	// RVA: 0x71BE048 Offset: 0x71BE048 VA: 0x71BE048 Slot: 13
	public bool Start() { }

	// RVA: 0x71BE0E8 Offset: 0x71BE0E8 VA: 0x71BE0E8 Slot: 14
	public bool Start(string token, string releaseVersion) { }

	// RVA: 0x71BEB30 Offset: 0x71BEB30 VA: 0x71BEB30 Slot: 15
	public bool IsStarted() { }

	// RVA: 0x71BEB40 Offset: 0x71BEB40 VA: 0x71BEB40 Slot: 16
	public bool IsExpired() { }

	// RVA: 0x71BEB78 Offset: 0x71BEB78 VA: 0x71BEB78 Slot: 17
	public bool IsFinished() { }

	// RVA: 0x71BEB8C Offset: 0x71BEB8C VA: 0x71BEB8C Slot: 18
	public bool IsUnauthorized() { }

	// RVA: 0x71BEC30 Offset: 0x71BEC30 VA: 0x71BEC30
	public void UpdateLastActiveTime() { }

	// RVA: 0x71BEC58 Offset: 0x71BEC58 VA: 0x71BEC58 Slot: 19
	public void OnUnauthorized() { }

	// RVA: 0x71BEC64 Offset: 0x71BEC64 VA: 0x71BEC64 Slot: 20
	public bool NeedNotify() { }

	// RVA: 0x71BEC74 Offset: 0x71BEC74 VA: 0x71BEC74 Slot: 21
	public bool RecordIfHasError() { }

	// RVA: 0x71BF110 Offset: 0x71BF110 VA: 0x71BF110 Slot: 22
	public void Dispose() { }

	// RVA: 0x71BEC08 Offset: 0x71BEC08 VA: 0x71BEC08
	private HttpErrorCode GetResponseCode() { }

	// RVA: 0x71BF288 Offset: 0x71BF288 VA: 0x71BF288
	public void InvokeOnFinished(HttpErrorCode httpErrorCode, byte[] allDownloadedData, string httpErrorMsg, int downloadedSize) { }

	// RVA: 0x71BF7FC Offset: 0x71BF7FC VA: 0x71BF7FC
	public void Cancel() { }

	// RVA: 0x71BF8EC Offset: 0x71BF8EC VA: 0x71BF8EC
	public void .ctor() { }
}
