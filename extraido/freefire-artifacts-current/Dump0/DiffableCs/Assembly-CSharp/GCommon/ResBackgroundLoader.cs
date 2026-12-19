// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ResBackgroundLoader : ResMultiDownloadLoader // TypeDefIndex: 39175
{

	// Fields
	private List<ResBackgroundLoader.RequestState> m_RunningReq; // 0x110
	private List<ResBackgroundLoader.RequestState> m_FinishedReq; // 0x118

	// Methods

	// RVA: 0x7217C68 Offset: 0x7217C68 VA: 0x7217C68
	public void .ctor(int mex_req_count, bool should_reuse_mem = false, bool should_override_with_full = false, int gc_index = 0, bool reuse_map = true) { }

	// RVA: 0x7217EC0 Offset: 0x7217EC0 VA: 0x7217EC0
	public bool MyRemoteCertificateValidationCallback(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { }

	// RVA: 0x7217EC8 Offset: 0x7217EC8 VA: 0x7217EC8 Slot: 7
	protected override void OnStart(float time) { }

	// RVA: 0x7217F84 Offset: 0x7217F84 VA: 0x7217F84 Slot: 18
	protected override void GetFileWithIndex(float time, uint cell_index) { }

	// RVA: 0x72182C4 Offset: 0x72182C4 VA: 0x72182C4 Slot: 20
	protected override void ClearFileStream() { }

	// RVA: 0x7218424 Offset: 0x7218424 VA: 0x7218424 Slot: 8
	protected override void OnDispose() { }

	// RVA: 0x7218828 Offset: 0x7218828 VA: 0x7218828 Slot: 6
	public override bool IsFinished() { }

	// RVA: 0x721889C Offset: 0x721889C VA: 0x721889C Slot: 9
	protected override void OnNotify() { }

	// RVA: 0x7218D6C Offset: 0x7218D6C VA: 0x7218D6C Slot: 11
	protected override void OnUpdate(float time) { }

	// RVA: 0x7218DAC Offset: 0x7218DAC VA: 0x7218DAC
	private void OnResponseAsync(byte[] tmp_buffer, int data_offset, int data_size, int error_code, object extra_data_obj) { }

	// RVA: 0x7219538 Offset: 0x7219538 VA: 0x7219538 Slot: 19
	protected override void OnRequestComplete(byte[] buffer, uint index, int download_size) { }

	// RVA: 0x72196C8 Offset: 0x72196C8 VA: 0x72196C8 Slot: 12
	protected override void OnUpdateInThread(float time) { }

	// RVA: 0x7219D98 Offset: 0x7219D98 VA: 0x7219D98 Slot: 15
	public override bool IsSupportBackground() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum WebReqState // TypeDefIndex: 39173
{

	// Fields
	public int value__; // 0x0
	public const ResBackgroundLoader.WebReqState Running = 0;
	public const ResBackgroundLoader.WebReqState Finished = 1;
	public const ResBackgroundLoader.WebReqState Error = 2;
	public const ResBackgroundLoader.WebReqState Cancled = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RequestState // TypeDefIndex: 39174
{

	// Fields
	public FFWebRequest CurReq; // 0x10
	public uint DataIndex; // 0x18
	public ResBackgroundLoader.WebReqState State; // 0x1C
	public HttpStatusCode StateCode; // 0x20
	public string StateDescription; // 0x28

	// Methods

	// RVA: 0x72182BC Offset: 0x72182BC VA: 0x72182BC
	public void .ctor() { }
}
