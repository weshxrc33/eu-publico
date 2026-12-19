// Dll : Assembly-CSharp.dll
// Namespace: FFNetwork
public class FFWebRequest : IDisposable // TypeDefIndex: 1343
{

	// Fields
	private const string Version = "1.0";
	private static byte[] _REQUEST_TMP_BUFFER; // 0x0
	private static bool _Inited; // 0x8
	public static int BuffSize; // 0xC
	private static bool _EnableBackGroundOptimize; // 0x10
	private string _url; // 0x10
	private List<string> _http_headers; // 0x18
	private FFWebRequest.DownloadCallBack _request_call_back; // 0x20
	private FFWebRequest.RequestTransInfo* _trans_info; // 0x28
	private object _extra_data_obj; // 0x30
	private bool _is_valid; // 0x38
	private static FFWebRequest _curRunningRequest; // 0x18

	// Methods

	// RVA: 0x1EC80B0 Offset: 0x1EC80B0 VA: 0x1EC80B0
	public static void Init(int tmp_buffer_size = 1048576, bool enableBackGroundOptimize = false) { }

	// RVA: 0x1EC85F4 Offset: 0x1EC85F4 VA: 0x1EC85F4
	public static void UnInit() { }

	// RVA: 0x1EC8778 Offset: 0x1EC8778 VA: 0x1EC8778
	public static FFWebRequest Create() { }

	// RVA: 0x1EC8868 Offset: 0x1EC8868 VA: 0x1EC8868
	public static FFWebRequest Create(string url) { }

	// RVA: 0x1EC8940 Offset: 0x1EC8940 VA: 0x1EC8940
	public static void ClearTempBuff() { }

	// RVA: 0x1EC89B0 Offset: 0x1EC89B0 VA: 0x1EC89B0 Slot: 4
	public void Dispose() { }

	// RVA: 0x1EC8AE0 Offset: 0x1EC8AE0 VA: 0x1EC8AE0
	public bool IsValid() { }

	// RVA: 0x1EC87CC Offset: 0x1EC87CC VA: 0x1EC87CC
	public void .ctor() { }

	// RVA: 0x1EC8AE8 Offset: 0x1EC8AE8 VA: 0x1EC8AE8 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x1EC8B78 Offset: 0x1EC8B78 VA: 0x1EC8B78
	private void CheckHttpHearder() { }

	// RVA: 0x1EC8C04 Offset: 0x1EC8C04 VA: 0x1EC8C04
	public void AddRange(long start_point, long end_point = 0) { }

	// RVA: 0x1EC8E28 Offset: 0x1EC8E28 VA: 0x1EC8E28
	public void AddHeader(string key, string value) { }

	[SafeOnAnyThread("???")]
	[MonoPInvokeCallback]
	// RVA: 0x1EC76E8 Offset: 0x1EC76E8 VA: 0x1EC76E8
	private static void PushDataToBuffer(IntPtr data, IntPtr request_ptr, int data_size, int error_code) { }

	// RVA: 0x1EC81FC Offset: 0x1EC81FC VA: 0x1EC81FC
	private static void InitRequestTmpBuffer(int size) { }

	// RVA: 0x1EC8FCC Offset: 0x1EC8FCC VA: 0x1EC8FCC
	private static void UpdateErrorCode(FFWebRequest.RequestTransInfo* trans_info, int error_code) { }

	// RVA: 0x1EC8FE8 Offset: 0x1EC8FE8 VA: 0x1EC8FE8
	public void UpdateErrorCode(int error_code) { }

	// RVA: 0x1EC9080 Offset: 0x1EC9080 VA: 0x1EC9080
	public static HttpStatusCode ConvertCurlErrorCodeToHttpStatusCode(int error_code) { }

	// RVA: 0x1EC9194 Offset: 0x1EC9194 VA: 0x1EC9194
	public void OnRequestEnd() { }

	// RVA: 0x1EC9358 Offset: 0x1EC9358 VA: 0x1EC9358
	public void BeginRequest(string url, FFWebRequest.DownloadCallBack call_back, object extra_data_obj) { }

	// RVA: 0x1EC9640 Offset: 0x1EC9640 VA: 0x1EC9640
	public void BeginRequest(FFWebRequest.DownloadCallBack call_back, object extra_data_obj) { }

	// RVA: 0x1EC97F4 Offset: 0x1EC97F4 VA: 0x1EC97F4
	private int DoRequest() { }

	// RVA: 0x1EC9C68 Offset: 0x1EC9C68 VA: 0x1EC9C68
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FFWebRequestManager // TypeDefIndex: 1340
{

	// Fields
	private static FFWebRequest.FFWebRequestManager _Instance; // 0x0
	private Queue<FFWebRequest> _request_queue; // 0x10
	private FFWebRequest[] _tmp_requests; // 0x18
	private Thread _web_reqeust_thread; // 0x20

	// Properties
	public static FFWebRequest.FFWebRequestManager Instance { get; }

	// Methods

	// RVA: 0x1EC83F0 Offset: 0x1EC83F0 VA: 0x1EC83F0
	public static FFWebRequest.FFWebRequestManager get_Instance() { }

	// RVA: 0x1EC8494 Offset: 0x1EC8494 VA: 0x1EC8494
	public void Init() { }

	// RVA: 0x1EC873C Offset: 0x1EC873C VA: 0x1EC873C
	public void UnInit() { }

	// RVA: 0x1EC9524 Offset: 0x1EC9524 VA: 0x1EC9524
	public void PushRequest(FFWebRequest request) { }

	// RVA: 0x1EC9CE4 Offset: 0x1EC9CE4 VA: 0x1EC9CE4
	private void ManagerLoop() { }

	// RVA: 0x1EC9CDC Offset: 0x1EC9CDC VA: 0x1EC9CDC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct RequestTransInfo // TypeDefIndex: 1341
{

	// Fields
	public int _response_size; // 0x0
	public int _last_error_code; // 0x4
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class DownloadCallBack : MulticastDelegate // TypeDefIndex: 1342
{

	// Methods

	// RVA: 0x1ECA13C Offset: 0x1ECA13C VA: 0x1ECA13C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1ECA1F8 Offset: 0x1ECA1F8 VA: 0x1ECA1F8 Slot: 13
	public virtual void Invoke(byte[] tmp_buffer, int data_offset, int data_size, int error_code, object extra_data_obj);

	// RVA: 0x1ECA20C Offset: 0x1ECA20C VA: 0x1ECA20C Slot: 14
	public virtual IAsyncResult BeginInvoke(byte[] tmp_buffer, int data_offset, int data_size, int error_code, object extra_data_obj, AsyncCallback callback, object object);

	// RVA: 0x1ECA300 Offset: 0x1ECA300 VA: 0x1ECA300 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
