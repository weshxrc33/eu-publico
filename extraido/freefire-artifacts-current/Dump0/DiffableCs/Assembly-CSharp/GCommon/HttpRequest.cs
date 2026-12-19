// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class HttpRequest : IHttpRequest, IEventContext // TypeDefIndex: 39047
{

	// Fields
	public static bool DelegateCheck; // 0x0
	private const int MAX_RETRY_COUNT = 5;
	private const string GGP_REQUEST_SIGN_VERSION_HEADER = "X-GA-SV";
	private const string GGP_RESPONSE_SIGN_VERSION_HEADER = "X-GA-RV";
	private const string GGP_RESPONSE_SIGN_VERSION = "1";
	private const int GGP_SIGNATURE_LENGTH = 64;
	public string URL; // 0x10
	private string cmd; // 0x18
	public float Timeout; // 0x20
	public byte[] Data; // 0x28
	public object BackendLogData; // 0x30
	public Dictionary<string, string> Headers; // 0x38
	public WWW www; // 0x40
	public Action<HttpErrorCode, object> OnFinished; // 0x48
	public Action OnDeserialize; // 0x50
	public Type ResponseType; // 0x58
	public EHttpDataType DataType; // 0x60
	public uint HttpOption; // 0x64
	private bool isDone; // 0x68
	public bool IsBlock; // 0x69
	public bool IsTimeOut; // 0x6A
	private HttpManager.Priority priority; // 0x6C
	public int StartFrameCount; // 0x70
	private static long s_LastSendOrder; // 0x8
	[CompilerGenerated]
	private long <SendOrder>k__BackingField; // 0x78
	public object DeserializedObject; // 0x80
	public bool HaveDeserializeObject; // 0x88
	public HttpRequestState State; // 0x8C
	public byte[] ThreadSerializedBytes; // 0x90
	private int m_SendCount; // 0x98
	private float m_ReqStartTime; // 0x9C
	private ulong m_RequestSignTimestamp; // 0xA0
	private Dictionary<string, string> m_CachedResponseHeaders; // 0xA8
	private string m_LastErrorMessage; // 0xB0
	private string m_LastTransportErrorMessage; // 0xB8
	private HttpErrorCode m_LastHttpErrorCode; // 0xC0
	public LoadingType loadingType; // 0xC4

	// Properties
	public string Cmd { get; set; }
	public bool IsDone { get; set; }
	public HttpManager.Priority Priority { get; set; }
	public long SendOrder { get; set; }
	public float ReqStartTime { get; }
	public string LastHttpErrorMessage { get; }
	public string LastHttpTransportErrorMessage { get; }
	public HttpErrorCode LastHttpErrorCode { get; }

	// Methods

	// RVA: 0x71BD338 Offset: 0x71BD338 VA: 0x71BD338 Slot: 6
	public string get_Cmd() { }

	// RVA: 0x71BD340 Offset: 0x71BD340 VA: 0x71BD340 Slot: 7
	public void set_Cmd(string value) { }

	// RVA: 0x71BD348 Offset: 0x71BD348 VA: 0x71BD348 Slot: 11
	public bool get_IsDone() { }

	// RVA: 0x71BD350 Offset: 0x71BD350 VA: 0x71BD350 Slot: 12
	public void set_IsDone(bool value) { }

	// RVA: 0x71BD358 Offset: 0x71BD358 VA: 0x71BD358 Slot: 4
	public HttpManager.Priority get_Priority() { }

	// RVA: 0x71BD360 Offset: 0x71BD360 VA: 0x71BD360 Slot: 5
	public void set_Priority(HttpManager.Priority value) { }

	[CompilerGenerated]
	// RVA: 0x71BD368 Offset: 0x71BD368 VA: 0x71BD368
	public long get_SendOrder() { }

	[CompilerGenerated]
	// RVA: 0x71BD370 Offset: 0x71BD370 VA: 0x71BD370
	private void set_SendOrder(long value) { }

	// RVA: 0x71BD378 Offset: 0x71BD378 VA: 0x71BD378
	public float get_ReqStartTime() { }

	// RVA: 0x71BD380 Offset: 0x71BD380 VA: 0x71BD380 Slot: 8
	public string get_LastHttpErrorMessage() { }

	// RVA: 0x71BD388 Offset: 0x71BD388 VA: 0x71BD388 Slot: 9
	public string get_LastHttpTransportErrorMessage() { }

	// RVA: 0x71BD390 Offset: 0x71BD390 VA: 0x71BD390 Slot: 10
	public HttpErrorCode get_LastHttpErrorCode() { }

	// RVA: 0x71BD398 Offset: 0x71BD398 VA: 0x71BD398 Slot: 13
	public bool Start() { }

	// RVA: 0x71B8130 Offset: 0x71B8130 VA: 0x71B8130 Slot: 14
	public bool Start(string token, string releaseVersion) { }

	// RVA: 0x71BD438 Offset: 0x71BD438 VA: 0x71BD438
	public bool NeedRetry() { }

	// RVA: 0x71BD448 Offset: 0x71BD448 VA: 0x71BD448 Slot: 15
	public bool IsStarted() { }

	// RVA: 0x71BD458 Offset: 0x71BD458 VA: 0x71BD458 Slot: 16
	public bool IsExpired() { }

	// RVA: 0x71B899C Offset: 0x71B899C VA: 0x71B899C Slot: 17
	public bool IsFinished() { }

	// RVA: 0x71B8B14 Offset: 0x71B8B14 VA: 0x71B8B14 Slot: 18
	public bool IsUnauthorized() { }

	// RVA: 0x71B8B88 Offset: 0x71B8B88 VA: 0x71B8B88 Slot: 19
	public void OnUnauthorized() { }

	// RVA: 0x71BC4D8 Offset: 0x71BC4D8 VA: 0x71BC4D8
	public void DeserializeInThread() { }

	// RVA: 0x71B9294 Offset: 0x71B9294 VA: 0x71B9294
	public void Deserialize(byte[] data) { }

	// RVA: 0x71BD5C4 Offset: 0x71BD5C4 VA: 0x71BD5C4
	private bool TryStripGgpSignature(byte[] responseBytes, out byte[] payload) { }

	// RVA: 0x71B9090 Offset: 0x71B9090 VA: 0x71B9090
	public bool TryProcessResponseBody(byte[] responseBytes, out byte[] processedResponseBytes) { }

	// RVA: 0x71BD95C Offset: 0x71BD95C VA: 0x71BD95C
	private Dictionary<string, string> GetCachedResponseHeaders() { }

	// RVA: 0x71BD704 Offset: 0x71BD704 VA: 0x71BD704
	public bool TryGetResponseHeader(string headerName, out string headerValue) { }

	// RVA: 0x71B8B94 Offset: 0x71B8B94 VA: 0x71B8B94 Slot: 20
	public bool NeedNotify() { }

	// RVA: 0x71B8BA4 Offset: 0x71B8BA4 VA: 0x71B8BA4 Slot: 21
	public bool RecordIfHasError() { }

	// RVA: 0x71B97C4 Offset: 0x71B97C4 VA: 0x71B97C4
	public void Notify() { }

	// RVA: 0x71B9248 Offset: 0x71B9248 VA: 0x71B9248
	public void InvokeOnDeserialize() { }

	// RVA: 0x71BDF48 Offset: 0x71BDF48 VA: 0x71BDF48 Slot: 22
	public void Dispose() { }

	// RVA: 0x71BD490 Offset: 0x71BD490 VA: 0x71BD490
	private HttpErrorCode GetResponseCode() { }

	// RVA: 0x71BDFC4 Offset: 0x71BDFC4 VA: 0x71BDFC4
	private HttpErrorCode GetDetailedExectionError() { }

	// RVA: 0x71BD9BC Offset: 0x71BD9BC VA: 0x71BD9BC
	private void InvokeFinished(HttpErrorCode errorCode, object res, string errorMsg) { }

	// RVA: 0x71BA224 Offset: 0x71BA224 VA: 0x71BA224
	public void .ctor() { }
}
