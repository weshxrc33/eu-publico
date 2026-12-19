// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class HttpManager : TSingleton<HttpManager> // TypeDefIndex: 39044
{

	// Fields
	public const uint HTTPOPTION_DEFAULT = 0;
	public const uint HTTPOPTION_SILENCE = 2;
	public const uint HTTPOPTION_BLOCK = 4;
	private const float DEFAULT_TIMEOUT = 10;
	private static readonly HashSet<string> s_BackendLogSendExcludedCmds; // 0x0
	public static string ReleaseVersion; // 0x8
	public static bool HttpRequestDispose; // 0x10
	public static bool HttpDeserializeInThread; // 0x11
	public static bool SendNextSameFrame; // 0x12
	public static bool OpenBackgroundChannel; // 0x13
	private bool m_RunResponseDeserializeThread; // 0x10
	private static byte[] placeholder; // 0x18
	private Dictionary<int, HttpManager.HttpChannel> m_HttpChannels; // 0x18
	private HttpManager.TokenInfo m_TokenInfo; // 0x20
	private IHttpManagerMonitor m_Impl; // 0x28
	private EHttpDataType m_ReqDataType; // 0x30
	private EHttpDataType m_ResDataType; // 0x34
	private AesManaged m_aes; // 0x38
	private bool m_EnableEncrypt; // 0x40
	private Queue<HttpRequest> m_ResponseQueue; // 0x48
	private AntiAddicHistoryInfo m_AntiAddicHistoryInfo; // 0x50
	private Thread m_ResponseDesrializeThread; // 0x58
	private AutoResetEvent m_NotifyDesrializeEvent; // 0x60
	private HttpManager.EHttpChannel m_CurrentChannel; // 0x68

	// Properties
	public HttpManager.EHttpChannel CurrentChannel { get; }
	public string LastErrorMessage { get; }
	public string LastTransportErrorMessage { get; }
	public HttpErrorCode LastErrorCode { get; }

	// Methods

	// RVA: 0x71B6130 Offset: 0x71B6130 VA: 0x71B6130
	public static bool IsBackendLogSendExcluded(string cmd) { }

	// RVA: 0x71B61D4 Offset: 0x71B61D4 VA: 0x71B61D4
	public HttpManager.EHttpChannel get_CurrentChannel() { }

	// RVA: 0x71B61DC Offset: 0x71B61DC VA: 0x71B61DC
	public string get_LastErrorMessage() { }

	// RVA: 0x71B63E8 Offset: 0x71B63E8 VA: 0x71B63E8
	public string get_LastTransportErrorMessage() { }

	// RVA: 0x71B656C Offset: 0x71B656C VA: 0x71B656C
	public HttpErrorCode get_LastErrorCode() { }

	// RVA: 0x71B66D4 Offset: 0x71B66D4 VA: 0x71B66D4
	public void Init() { }

	// RVA: 0x71B7034 Offset: 0x71B7034 VA: 0x71B7034
	public void SetImpl(IHttpManagerMonitor impl) { }

	// RVA: 0x71B703C Offset: 0x71B703C VA: 0x71B703C
	public void UpdateTokenInfo(string token, uint ttl) { }

	// RVA: 0x71B707C Offset: 0x71B707C VA: 0x71B707C
	public string GetToken() { }

	// RVA: 0x71B7098 Offset: 0x71B7098 VA: 0x71B7098
	public uint GetTokenValidTime() { }

	// RVA: 0x71B70B4 Offset: 0x71B70B4 VA: 0x71B70B4
	public void Clear() { }

	// RVA: 0x71B73F8 Offset: 0x71B73F8 VA: 0x71B73F8
	public void Update(float gameTime) { }

	// RVA: 0x71B7818 Offset: 0x71B7818 VA: 0x71B7818
	private void UpdateRequestState(HttpManager.HttpChannel channel, HttpManager.EHttpChannel channelType, IHttpRequest curIReq, out bool isDone) { }

	// RVA: 0x71B7928 Offset: 0x71B7928 VA: 0x71B7928
	private void UpdateHttpRequestStateInternal(HttpManager.HttpChannel channel, HttpManager.EHttpChannel channelType, HttpRequest curReq, out bool isDone) { }

	// RVA: 0x71B9854 Offset: 0x71B9854 VA: 0x71B9854
	private void DoneHttpRequest(HttpManager.HttpChannel channel, HttpManager.EHttpChannel channelType, IHttpRequest req) { }

	// RVA: 0x71B9C7C Offset: 0x71B9C7C VA: 0x71B9C7C
	public HttpManager.EHttpChannel OverrideChannel(HttpManager.EHttpChannel channel, string cmd) { }

	// RVA: -1 Offset: -1
	public HttpRequest RequestPost<T>(string url, string cmd, object data, Action<HttpErrorCode, object> onFinished, float timeout = 0, uint http_option = 0, EHttpDataType reqDataType = 0, EHttpDataType resDataType = 0, HttpManager.EHttpChannel channel = 0, bool encrypt = true, LoadingType loadingType = 0, HttpManager.Priority priority = 0, int urgentAfterIndex = -1, bool sendImmediately = false, Dictionary<string, string> customHeaders, Action OnDeserialize) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x795C538 Offset: 0x795C538 VA: 0x795C538
	|-HttpManager.RequestPost<object>
	|
	|-RVA: 0x795C748 Offset: 0x795C748 VA: 0x795C748
	|-HttpManager.RequestPost<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void RequestGet<T>(string url, string cmd, Action<HttpErrorCode, object> onFinished, float timeout, uint http_option = 0, EHttpDataType resDataType = 0, HttpManager.EHttpChannel channel = 0, LoadingType loadingType = 0, object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x795B6A4 Offset: 0x795B6A4 VA: 0x795B6A4
	|-HttpManager.RequestGet<object>
	|
	|-RVA: 0x795B780 Offset: 0x795B780 VA: 0x795B780
	|-HttpManager.RequestGet<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void RequestGet<T>(string url, string cmd, Action<HttpErrorCode, object> onFinished, float timeout, uint http_option, EHttpDataType resDataType, HttpManager.EHttpChannel channel, LoadingType loadingType, bool sendImmediately, object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x795B880 Offset: 0x795B880 VA: 0x795B880
	|-HttpManager.RequestGet<object>
	|
	|-RVA: 0x795BEDC Offset: 0x795BEDC VA: 0x795BEDC
	|-HttpManager.RequestGet<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x71B9D60 Offset: 0x71B9D60 VA: 0x71B9D60
	private HttpRequest CreatePostReq(string url, string cmd, object data, EHttpDataType reqDataType = 0, EHttpDataType resDataType = 0) { }

	// RVA: -1 Offset: -1
	private HttpRequest CreatePostReq<T>(string url, string cmd, object data, Action<HttpErrorCode, object> onFinished, float timeout = 0, uint http_option = 0, EHttpDataType reqDataType = 0, EHttpDataType resDataType = 0, bool encrypt = true, LoadingType loadingType = 0, HttpManager.Priority priority = 0, Dictionary<string, string> customHeaders, Action OnDeserialize) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x795AAE8 Offset: 0x795AAE8 VA: 0x795AAE8
	|-HttpManager.CreatePostReq<object>
	|
	|-RVA: 0x795B0B8 Offset: 0x795B0B8 VA: 0x795B0B8
	|-HttpManager.CreatePostReq<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x71BA22C Offset: 0x71BA22C VA: 0x71BA22C
	private void ProcessCustomHeaders(Dictionary<string, string> targetHeaders, Dictionary<string, string> customHeaders) { }

	// RVA: 0x71BA39C Offset: 0x71BA39C VA: 0x71BA39C
	public byte[] Encrypt(byte[] data) { }

	// RVA: 0x71BA6C4 Offset: 0x71BA6C4 VA: 0x71BA6C4
	public bool IsCmdInQueue(string cmd, ref IHttpRequest httpReq) { }

	// RVA: 0x71BAC3C Offset: 0x71BAC3C VA: 0x71BAC3C
	public bool IsCmdInQueue(string cmd) { }

	// RVA: 0x71BB160 Offset: 0x71BB160 VA: 0x71BB160
	public void FindRequest(string cmd, out HttpManager.EHttpChannel requestChannel, out int index) { }

	// RVA: 0x71BB510 Offset: 0x71BB510 VA: 0x71BB510
	public bool FindRequest(IHttpRequest req, out HttpManager.EHttpChannel requestChannel) { }

	// RVA: 0x71BB9E0 Offset: 0x71BB9E0 VA: 0x71BB9E0
	public void SetUrgentKeepOrder(string cmd) { }

	// RVA: 0x71BBEF8 Offset: 0x71BBEF8 VA: 0x71BBEF8
	public void RemoveRequest(IHttpRequest req) { }

	// RVA: 0x71BBFD8 Offset: 0x71BBFD8 VA: 0x71BBFD8
	public void UpdateAntiAddictionInfo(AntiAddicHistoryInfo antiAddicHistoryInfo) { }

	// RVA: 0x71BBFE0 Offset: 0x71BBFE0 VA: 0x71BBFE0
	public AntiAddicHistoryInfo GetAntiAddicHistoryInfo() { }

	// RVA: 0x71BBFE8 Offset: 0x71BBFE8 VA: 0x71BBFE8
	private void ResponseDeserializeThread() { }

	// RVA: 0x71BC4E0 Offset: 0x71BC4E0 VA: 0x71BC4E0
	public void OnApplicationQuit() { }

	// RVA: 0x71B7E40 Offset: 0x71B7E40 VA: 0x71B7E40
	private void UpdateUnityWebRequestStateInternal(HttpManager.HttpChannel channel, HttpManager.EHttpChannel channelType, UnityHttpRequest curReq, out bool isDone) { }

	// RVA: 0x71BC600 Offset: 0x71BC600 VA: 0x71BC600
	public UnityHttpRequest RequestPostStream(string url, string cmd, object requestData, Action<HttpErrorCode, byte[], int> onFinished, Action<byte[], int, int> onUpdate, float timeout, EHttpDataType reqDataType, HttpManager.EHttpChannel channel, bool encrypt, bool sendImmediately, Dictionary<string, string> customHeaders) { }

	// RVA: 0x71BC7C4 Offset: 0x71BC7C4 VA: 0x71BC7C4
	private UnityHttpRequest CreateRequest(string url, string cmd, object data, Action<HttpErrorCode, byte[], int> onFinished, Action<byte[], int, int> onUpdate, float timeout, uint http_option, EHttpDataType reqDataType, bool encrypt, HttpManager.Priority priority, Dictionary<string, string> customHeaders) { }

	// RVA: 0x71BCBD8 Offset: 0x71BCBD8 VA: 0x71BCBD8
	private void AddRequestToChannel(HttpManager.EHttpChannel channel, int urgentAfterIndex, bool sendImmediately, UnityHttpRequest req) { }

	// RVA: 0x71BCE58 Offset: 0x71BCE58 VA: 0x71BCE58
	public void .ctor() { }

	// RVA: 0x71BCF08 Offset: 0x71BCF08 VA: 0x71BCF08
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class TokenInfo // TypeDefIndex: 39038
{

	// Fields
	public string Token; // 0x10
	public uint TTL; // 0x18
	public uint ValidTime; // 0x1C

	// Methods

	// RVA: 0x71B6FC0 Offset: 0x71B6FC0 VA: 0x71B6FC0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EHttpChannel // TypeDefIndex: 39039
{

	// Fields
	public int value__; // 0x0
	public const HttpManager.EHttpChannel Main = 0;
	public const HttpManager.EHttpChannel Second = 1;
	public const HttpManager.EHttpChannel Background = 2;
	public const HttpManager.EHttpChannel LLM = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Priority // TypeDefIndex: 39040
{

	// Fields
	public int value__; // 0x0
	public const HttpManager.Priority Normal = 0;
	public const HttpManager.Priority Urgent = 1;
	public const HttpManager.Priority UrgentKeepOrder = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class HttpChannel // TypeDefIndex: 39041
{

	// Fields
	private LinkedList<IHttpRequest> m_Requests; // 0x10
	public bool UseSystemTimeout; // 0x18
	public static bool HttpRequestDispose; // 0x0
	public bool SendNextSameFrame; // 0x19
	public bool CanUseProxy; // 0x1A

	// Properties
	public IEnumerable<IHttpRequest> HttpRequests { get; }

	// Methods

	// RVA: 0x71B6F34 Offset: 0x71B6F34 VA: 0x71B6F34
	public void .ctor() { }

	// RVA: 0x71B6360 Offset: 0x71B6360 VA: 0x71B6360
	public IHttpRequest GetCurrentRequest() { }

	// RVA: 0x71BCD0C Offset: 0x71BCD0C VA: 0x71BCD0C
	public void Append(IHttpRequest req) { }

	// RVA: 0x71BD0C8 Offset: 0x71BD0C8 VA: 0x71BD0C8
	public void Insert(IHttpRequest req) { }

	// RVA: 0x71BCD70 Offset: 0x71BCD70 VA: 0x71BCD70
	public void Insert(IHttpRequest req, int index) { }

	// RVA: 0x71BBD10 Offset: 0x71BBD10 VA: 0x71BBD10
	public void InsertUrgentKeepOrder(IHttpRequest req) { }

	// RVA: 0x71BB318 Offset: 0x71BB318 VA: 0x71BB318
	public int FindRequest(string httpMessgeType) { }

	// RVA: 0x71BBBE4 Offset: 0x71BBBE4 VA: 0x71BBBE4
	public LinkedListNode<IHttpRequest> GetNode(int index) { }

	// RVA: 0x71BBC98 Offset: 0x71BBC98 VA: 0x71BBC98
	public void RemoveNode(IHttpRequest node) { }

	// RVA: 0x71B89B0 Offset: 0x71B89B0 VA: 0x71B89B0
	public bool IsExpired(IHttpRequest req) { }

	// RVA: 0x71B9A18 Offset: 0x71B9A18 VA: 0x71B9A18
	public void Done(IHttpRequest req) { }

	// RVA: 0x71B9C30 Offset: 0x71B9C30 VA: 0x71B9C30
	public int ReuqestCount() { }

	// RVA: 0x71B7364 Offset: 0x71B7364 VA: 0x71B7364
	public void Clear() { }

	// RVA: 0x71BD1C0 Offset: 0x71BD1C0 VA: 0x71BD1C0
	public IEnumerable<IHttpRequest> get_HttpRequests() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass52_0<T> // TypeDefIndex: 39042
{

	// Fields
	public HttpManager <>4__this; // 0x0
	public string cmd; // 0x0
	public Action<HttpErrorCode, object> onFinished; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B36AC4 Offset: 0x7B36AC4 VA: 0x7B36AC4
	|-HttpManager.<>c__DisplayClass52_0<object>..ctor
	|
	|-RVA: 0x7B36C24 Offset: 0x7B36C24 VA: 0x7B36C24
	|-HttpManager.<>c__DisplayClass52_0<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void <CreatePostReq>b__0(HttpErrorCode errCode, object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B36ACC Offset: 0x7B36ACC VA: 0x7B36ACC
	|-HttpManager.<>c__DisplayClass52_0<object>.<CreatePostReq>b__0
	|
	|-RVA: 0x7B36C2C Offset: 0x7B36C2C VA: 0x7B36C2C
	|-HttpManager.<>c__DisplayClass52_0<__Il2CppFullySharedGenericType>.<CreatePostReq>b__0
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass66_0 // TypeDefIndex: 39043
{

	// Fields
	public HttpManager <>4__this; // 0x10
	public string cmd; // 0x18
	public Action<HttpErrorCode, byte[], int> onFinished; // 0x20

	// Methods

	// RVA: 0x71BC7BC Offset: 0x71BC7BC VA: 0x71BC7BC
	public void .ctor() { }

	// RVA: 0x71BD1C8 Offset: 0x71BD1C8 VA: 0x71BD1C8
	internal void <RequestPostStream>b__0(HttpErrorCode httpErrCode, byte[] allData, int dataSize) { }
}
