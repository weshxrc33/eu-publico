// Dll : UnityEngine.UnityWebRequestModule.dll
// Namespace: UnityEngine.Networking
[NativeHeader("Modules/UnityWebRequest/Public/UnityWebRequest.h")]
public class UnityWebRequest : IDisposable // TypeDefIndex: 44292
{

	// Fields
	internal IntPtr m_Ptr; // 0x10
	internal DownloadHandler m_DownloadHandler; // 0x18
	internal UploadHandler m_UploadHandler; // 0x20
	internal CertificateHandler m_CertificateHandler; // 0x28
	internal Uri m_Uri; // 0x30
	public const string kHttpVerbGET = "GET";
	public const string kHttpVerbHEAD = "HEAD";
	public const string kHttpVerbPOST = "POST";
	public const string kHttpVerbPUT = "PUT";
	public const string kHttpVerbCREATE = "CREATE";
	public const string kHttpVerbDELETE = "DELETE";
	[CompilerGenerated]
	[DebuggerBrowsable]
	private bool <disposeCertificateHandlerOnDispose>k__BackingField; // 0x38
	[DebuggerBrowsable]
	[CompilerGenerated]
	private bool <disposeDownloadHandlerOnDispose>k__BackingField; // 0x39
	[DebuggerBrowsable]
	[CompilerGenerated]
	private bool <disposeUploadHandlerOnDispose>k__BackingField; // 0x3A

	// Properties
	public bool disposeCertificateHandlerOnDispose { get; set; }
	public bool disposeDownloadHandlerOnDispose { get; set; }
	public bool disposeUploadHandlerOnDispose { get; set; }
	public string method { set; }
	public string error { get; }
	public string url { get; set; }
	public Uri uri { set; }
	public long responseCode { get; }
	public bool isModifiable { get; }
	public bool isDone { get; }
	[Obsolete("UnityWebRequest.isNetworkError is deprecated. Use (UnityWebRequest.result == UnityWebRequest.Result.ConnectionError) instead.", false)]
	public bool isNetworkError { get; }
	[Obsolete("UnityWebRequest.isHttpError is deprecated. Use (UnityWebRequest.result == UnityWebRequest.Result.ProtocolError) instead.", false)]
	public bool isHttpError { get; }
	public UnityWebRequest.Result result { get; }
	public float downloadProgress { get; }
	public ulong downloadedBytes { get; }
	[Obsolete("HTTP/2 and many HTTP/1.1 servers don't support this; we recommend leaving it set to false (default).", false)]
	public bool chunkedTransfer { set; }
	public UploadHandler uploadHandler { get; set; }
	public DownloadHandler downloadHandler { get; set; }
	public CertificateHandler certificateHandler { get; }
	public int timeout { set; }

	// Methods

	[NativeMethod(IsThreadSafe = true)]
	[NativeConditional("ENABLE_UNITYWEBREQUEST")]
	// RVA: 0x8E39B6C Offset: 0x8E39B6C VA: 0x8E39B6C
	private static string GetWebErrorString(UnityWebRequest.UnityWebRequestError err) { }

	[VisibleToOtherModules]
	// RVA: 0x8E39BBC Offset: 0x8E39BBC VA: 0x8E39BBC
	internal static string GetHTTPStatusString(long responseCode) { }

	[CompilerGenerated]
	// RVA: 0x8E39C0C Offset: 0x8E39C0C VA: 0x8E39C0C
	public bool get_disposeCertificateHandlerOnDispose() { }

	[CompilerGenerated]
	// RVA: 0x8E39C14 Offset: 0x8E39C14 VA: 0x8E39C14
	public void set_disposeCertificateHandlerOnDispose(bool value) { }

	[CompilerGenerated]
	// RVA: 0x8E39C1C Offset: 0x8E39C1C VA: 0x8E39C1C
	public bool get_disposeDownloadHandlerOnDispose() { }

	[CompilerGenerated]
	// RVA: 0x8E39C24 Offset: 0x8E39C24 VA: 0x8E39C24
	public void set_disposeDownloadHandlerOnDispose(bool value) { }

	[CompilerGenerated]
	// RVA: 0x8E39C2C Offset: 0x8E39C2C VA: 0x8E39C2C
	public bool get_disposeUploadHandlerOnDispose() { }

	[CompilerGenerated]
	// RVA: 0x8E39C34 Offset: 0x8E39C34 VA: 0x8E39C34
	public void set_disposeUploadHandlerOnDispose(bool value) { }

	[NativeThrows]
	// RVA: 0x8E39C3C Offset: 0x8E39C3C VA: 0x8E39C3C
	internal static IntPtr Create() { }

	[NativeMethod(IsThreadSafe = true)]
	// RVA: 0x8E39C7C Offset: 0x8E39C7C VA: 0x8E39C7C
	private void Release() { }

	// RVA: 0x8E39CCC Offset: 0x8E39CCC VA: 0x8E39CCC
	internal void InternalDestroy() { }

	// RVA: 0x8E39DB8 Offset: 0x8E39DB8 VA: 0x8E39DB8
	private void InternalSetDefaults() { }

	// RVA: 0x8E39DCC Offset: 0x8E39DCC VA: 0x8E39DCC
	public void .ctor(string url) { }

	// RVA: 0x8E39F2C Offset: 0x8E39F2C VA: 0x8E39F2C
	public void .ctor(string url, string method) { }

	// RVA: 0x8E3A1CC Offset: 0x8E3A1CC VA: 0x8E3A1CC
	public void .ctor(string url, string method, DownloadHandler downloadHandler, UploadHandler uploadHandler) { }

	// RVA: 0x8E3A508 Offset: 0x8E3A508 VA: 0x8E3A508
	public void .ctor(Uri uri, string method, DownloadHandler downloadHandler, UploadHandler uploadHandler) { }

	// RVA: 0x8E3A6A4 Offset: 0x8E3A6A4 VA: 0x8E3A6A4 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8E3A868 Offset: 0x8E3A868 VA: 0x8E3A868 Slot: 4
	public void Dispose() { }

	// RVA: 0x8E3A7A0 Offset: 0x8E3A7A0 VA: 0x8E3A7A0
	private void DisposeHandlers() { }

	[NativeThrows]
	// RVA: 0x8E3A990 Offset: 0x8E3A990 VA: 0x8E3A990
	internal UnityWebRequestAsyncOperation BeginWebRequest() { }

	[Obsolete("Use SendWebRequest.  It returns a UnityWebRequestAsyncOperation which contains a reference to the WebRequest object.", false)]
	// RVA: 0x8E3A9E0 Offset: 0x8E3A9E0 VA: 0x8E3A9E0
	public AsyncOperation Send() { }

	// RVA: 0x8E3AA44 Offset: 0x8E3AA44 VA: 0x8E3AA44
	public UnityWebRequestAsyncOperation SendWebRequest() { }

	[NativeMethod(IsThreadSafe = true)]
	// RVA: 0x8E39D68 Offset: 0x8E39D68 VA: 0x8E39D68
	public void Abort() { }

	// RVA: 0x8E3AAA8 Offset: 0x8E3AAA8 VA: 0x8E3AAA8
	private UnityWebRequest.UnityWebRequestError SetMethod(UnityWebRequest.UnityWebRequestMethod methodType) { }

	// RVA: 0x8E3AB0C Offset: 0x8E3AB0C VA: 0x8E3AB0C
	internal void InternalSetMethod(UnityWebRequest.UnityWebRequestMethod methodType) { }

	// RVA: 0x8E3AC68 Offset: 0x8E3AC68 VA: 0x8E3AC68
	private UnityWebRequest.UnityWebRequestError SetCustomMethod(string customMethodName) { }

	// RVA: 0x8E3ACCC Offset: 0x8E3ACCC VA: 0x8E3ACCC
	internal void InternalSetCustomMethod(string customMethodName) { }

	// RVA: 0x8E3A010 Offset: 0x8E3A010 VA: 0x8E3A010
	public void set_method(string value) { }

	// RVA: 0x8E3ADD8 Offset: 0x8E3ADD8 VA: 0x8E3ADD8
	private UnityWebRequest.UnityWebRequestError GetError() { }

	// RVA: 0x8E3AE28 Offset: 0x8E3AE28 VA: 0x8E3AE28
	public string get_error() { }

	// RVA: 0x8E3B0E8 Offset: 0x8E3B0E8 VA: 0x8E3B0E8
	public string get_url() { }

	// RVA: 0x8E39E98 Offset: 0x8E39E98 VA: 0x8E39E98
	public void set_url(string value) { }

	// RVA: 0x8E3A5AC Offset: 0x8E3A5AC VA: 0x8E3A5AC
	public void set_uri(Uri value) { }

	// RVA: 0x8E3B138 Offset: 0x8E3B138 VA: 0x8E3B138
	private string GetUrl() { }

	// RVA: 0x8E3B294 Offset: 0x8E3B294 VA: 0x8E3B294
	private UnityWebRequest.UnityWebRequestError SetUrl(string url) { }

	// RVA: 0x8E3B188 Offset: 0x8E3B188 VA: 0x8E3B188
	private void InternalSetUrl(string url) { }

	// RVA: 0x8E3B098 Offset: 0x8E3B098 VA: 0x8E3B098
	public long get_responseCode() { }

	// RVA: 0x8E3B2F8 Offset: 0x8E3B2F8 VA: 0x8E3B2F8
	private bool IsExecuting() { }

	[NativeMethod("IsModifiable")]
	// RVA: 0x8E3AC18 Offset: 0x8E3AC18 VA: 0x8E3AC18
	public bool get_isModifiable() { }

	// RVA: 0x8E3B348 Offset: 0x8E3B348 VA: 0x8E3B348
	public bool get_isDone() { }

	// RVA: 0x8E3B3B0 Offset: 0x8E3B3B0 VA: 0x8E3B3B0
	public bool get_isNetworkError() { }

	// RVA: 0x8E3B418 Offset: 0x8E3B418 VA: 0x8E3B418
	public bool get_isHttpError() { }

	[NativeMethod("GetResult")]
	// RVA: 0x8E3B048 Offset: 0x8E3B048 VA: 0x8E3B048
	public UnityWebRequest.Result get_result() { }

	// RVA: 0x8E3B480 Offset: 0x8E3B480 VA: 0x8E3B480
	private float GetDownloadProgress() { }

	// RVA: 0x8E3B4D0 Offset: 0x8E3B4D0 VA: 0x8E3B4D0
	public float get_downloadProgress() { }

	// RVA: 0x8E3B5A4 Offset: 0x8E3B5A4 VA: 0x8E3B5A4
	public ulong get_downloadedBytes() { }

	// RVA: 0x8E3B5F4 Offset: 0x8E3B5F4 VA: 0x8E3B5F4
	private UnityWebRequest.UnityWebRequestError SetChunked(bool chunked) { }

	// RVA: 0x8E3B658 Offset: 0x8E3B658 VA: 0x8E3B658
	public void set_chunkedTransfer(bool value) { }

	[NativeMethod("SetRequestHeader")]
	// RVA: 0x8E3B764 Offset: 0x8E3B764 VA: 0x8E3B764
	internal UnityWebRequest.UnityWebRequestError InternalSetRequestHeader(string name, string value) { }

	// RVA: 0x8E3B7D0 Offset: 0x8E3B7D0 VA: 0x8E3B7D0
	public void SetRequestHeader(string name, string value) { }

	// RVA: 0x8E3B960 Offset: 0x8E3B960 VA: 0x8E3B960
	public string GetResponseHeader(string name) { }

	// RVA: 0x8E3B9C4 Offset: 0x8E3B9C4 VA: 0x8E3B9C4
	internal string[] GetResponseHeaderKeys() { }

	// RVA: 0x8E3BA14 Offset: 0x8E3BA14 VA: 0x8E3BA14
	public Dictionary<string, string> GetResponseHeaders() { }

	// RVA: 0x8E3BC58 Offset: 0x8E3BC58 VA: 0x8E3BC58
	private UnityWebRequest.UnityWebRequestError SetUploadHandler(UploadHandler uh) { }

	// RVA: 0x8E3A980 Offset: 0x8E3A980 VA: 0x8E3A980
	public UploadHandler get_uploadHandler() { }

	// RVA: 0x8E3A3F0 Offset: 0x8E3A3F0 VA: 0x8E3A3F0
	public void set_uploadHandler(UploadHandler value) { }

	// RVA: 0x8E3BCBC Offset: 0x8E3BCBC VA: 0x8E3BCBC
	private UnityWebRequest.UnityWebRequestError SetDownloadHandler(DownloadHandler dh) { }

	// RVA: 0x8E3A978 Offset: 0x8E3A978 VA: 0x8E3A978
	public DownloadHandler get_downloadHandler() { }

	// RVA: 0x8E3A2D8 Offset: 0x8E3A2D8 VA: 0x8E3A2D8
	public void set_downloadHandler(DownloadHandler value) { }

	// RVA: 0x8E3A988 Offset: 0x8E3A988 VA: 0x8E3A988
	public CertificateHandler get_certificateHandler() { }

	// RVA: 0x8E3BD20 Offset: 0x8E3BD20 VA: 0x8E3BD20
	private UnityWebRequest.UnityWebRequestError SetTimeoutMsec(int timeout) { }

	// RVA: 0x8E3BD84 Offset: 0x8E3BD84 VA: 0x8E3BD84
	public void set_timeout(int value) { }

	// RVA: 0x8E3BEF8 Offset: 0x8E3BEF8 VA: 0x8E3BEF8
	public static UnityWebRequest Get(string uri) { }

	// RVA: 0x8E3BFD8 Offset: 0x8E3BFD8 VA: 0x8E3BFD8
	public static UnityWebRequest Get(Uri uri) { }

	// RVA: 0x8E3C114 Offset: 0x8E3C114 VA: 0x8E3C114
	public static UnityWebRequest Head(string uri) { }

	// RVA: 0x8E3C190 Offset: 0x8E3C190 VA: 0x8E3C190
	public static UnityWebRequest Put(string uri, byte[] bodyData) { }

	// RVA: 0x8E3C3A4 Offset: 0x8E3C3A4 VA: 0x8E3C3A4
	public static UnityWebRequest Put(Uri uri, byte[] bodyData) { }
}

// Dll : UnityEngine.UnityWebRequestModule.dll
// Namespace: 
internal enum UnityWebRequestMethod // TypeDefIndex: 44289
{

	// Fields
	public int value__; // 0x0
	public const UnityWebRequest.UnityWebRequestMethod Get = 0;
	public const UnityWebRequest.UnityWebRequestMethod Post = 1;
	public const UnityWebRequest.UnityWebRequestMethod Put = 2;
	public const UnityWebRequest.UnityWebRequestMethod Head = 3;
	public const UnityWebRequest.UnityWebRequestMethod Custom = 4;
}

// Dll : UnityEngine.UnityWebRequestModule.dll
// Namespace: 
internal enum UnityWebRequestError // TypeDefIndex: 44290
{

	// Fields
	public int value__; // 0x0
	public const UnityWebRequest.UnityWebRequestError OK = 0;
	public const UnityWebRequest.UnityWebRequestError OKCached = 1;
	public const UnityWebRequest.UnityWebRequestError Unknown = 2;
	public const UnityWebRequest.UnityWebRequestError SDKError = 3;
	public const UnityWebRequest.UnityWebRequestError UnsupportedProtocol = 4;
	public const UnityWebRequest.UnityWebRequestError MalformattedUrl = 5;
	public const UnityWebRequest.UnityWebRequestError CannotResolveProxy = 6;
	public const UnityWebRequest.UnityWebRequestError CannotResolveHost = 7;
	public const UnityWebRequest.UnityWebRequestError CannotConnectToHost = 8;
	public const UnityWebRequest.UnityWebRequestError AccessDenied = 9;
	public const UnityWebRequest.UnityWebRequestError GenericHttpError = 10;
	public const UnityWebRequest.UnityWebRequestError WriteError = 11;
	public const UnityWebRequest.UnityWebRequestError ReadError = 12;
	public const UnityWebRequest.UnityWebRequestError OutOfMemory = 13;
	public const UnityWebRequest.UnityWebRequestError Timeout = 14;
	public const UnityWebRequest.UnityWebRequestError HTTPPostError = 15;
	public const UnityWebRequest.UnityWebRequestError SSLCannotConnect = 16;
	public const UnityWebRequest.UnityWebRequestError Aborted = 17;
	public const UnityWebRequest.UnityWebRequestError TooManyRedirects = 18;
	public const UnityWebRequest.UnityWebRequestError ReceivedNoData = 19;
	public const UnityWebRequest.UnityWebRequestError SSLNotSupported = 20;
	public const UnityWebRequest.UnityWebRequestError FailedToSendData = 21;
	public const UnityWebRequest.UnityWebRequestError FailedToReceiveData = 22;
	public const UnityWebRequest.UnityWebRequestError SSLCertificateError = 23;
	public const UnityWebRequest.UnityWebRequestError SSLCipherNotAvailable = 24;
	public const UnityWebRequest.UnityWebRequestError SSLCACertError = 25;
	public const UnityWebRequest.UnityWebRequestError UnrecognizedContentEncoding = 26;
	public const UnityWebRequest.UnityWebRequestError LoginFailed = 27;
	public const UnityWebRequest.UnityWebRequestError SSLShutdownFailed = 28;
	public const UnityWebRequest.UnityWebRequestError RedirectLimitInvalid = 29;
	public const UnityWebRequest.UnityWebRequestError InvalidRedirect = 30;
	public const UnityWebRequest.UnityWebRequestError CannotModifyRequest = 31;
	public const UnityWebRequest.UnityWebRequestError HeaderNameContainsInvalidCharacters = 32;
	public const UnityWebRequest.UnityWebRequestError HeaderValueContainsInvalidCharacters = 33;
	public const UnityWebRequest.UnityWebRequestError CannotOverrideSystemHeaders = 34;
	public const UnityWebRequest.UnityWebRequestError AlreadySent = 35;
	public const UnityWebRequest.UnityWebRequestError InvalidMethod = 36;
	public const UnityWebRequest.UnityWebRequestError NotImplemented = 37;
	public const UnityWebRequest.UnityWebRequestError NoInternetConnection = 38;
	public const UnityWebRequest.UnityWebRequestError DataProcessingError = 39;
	public const UnityWebRequest.UnityWebRequestError InsecureConnectionNotAllowed = 40;
}

// Dll : UnityEngine.UnityWebRequestModule.dll
// Namespace: 
public enum Result // TypeDefIndex: 44291
{

	// Fields
	public int value__; // 0x0
	public const UnityWebRequest.Result InProgress = 0;
	public const UnityWebRequest.Result Success = 1;
	public const UnityWebRequest.Result ConnectionError = 2;
	public const UnityWebRequest.Result ProtocolError = 3;
	public const UnityWebRequest.Result DataProcessingError = 4;
}
