// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelConnectionReport : UIBaseModel // TypeDefIndex: 25722
{

	// Fields
	public static string[] CHECK_IP_LIST; // 0x0
	public bool IsRunningCollectionTraceReport; // 0x1C
	private uint m_LoginNetworkErrCount; // 0x20
	private uint m_ClearCountDelayCallID; // 0x24
	private int m_LastDisconnectReason; // 0x28
	public const uint PropID_TraceRouteReportSendingFlagUpdate = 2;
	[CompilerGenerated]
	private bool <IsInSendingTraceRouteReport>k__BackingField; // 0x2C
	private List<PingAddrDesc> m_PingServerIPList; // 0x30
	private List<GSNodeInfo> m_GSNodeList; // 0x38
	private int m_NextPingIndex; // 0x40
	private UIModelConnectionReport.EPingNodeState m_PingNodeState; // 0x44
	private int m_MaxDetectionCount; // 0x48
	private float m_NextDetectionTime; // 0x4C
	private Dictionary<string, Report_SelfDetection> m_DetectionResults; // 0x50

	// Properties
	public bool IsInSendingTraceRouteReport { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x47A3F78 Offset: 0x47A3F78 VA: 0x47A3F78
	public bool get_IsInSendingTraceRouteReport() { }

	[CompilerGenerated]
	// RVA: 0x47A3F80 Offset: 0x47A3F80 VA: 0x47A3F80
	private void set_IsInSendingTraceRouteReport(bool value) { }

	// RVA: 0x47A3F88 Offset: 0x47A3F88 VA: 0x47A3F88 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x47A3FE8 Offset: 0x47A3FE8 VA: 0x47A3FE8 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x47A48AC Offset: 0x47A48AC VA: 0x47A48AC
	public void SetGSNodePing(int ping, string IDCName) { }

	// RVA: 0x47A4A9C Offset: 0x47A4A9C VA: 0x47A4A9C
	public void SetFakeGSIDCPing() { }

	// RVA: 0x47A4AF0 Offset: 0x47A4AF0 VA: 0x47A4AF0
	public void OnFrontEndGameDestroy() { }

	// RVA: 0x47A4BC0 Offset: 0x47A4BC0 VA: 0x47A4BC0
	public void ConstractIDCPingResult(List<AccountIDCPingInfo> ping_list) { }

	// RVA: 0x47A4E1C Offset: 0x47A4E1C VA: 0x47A4E1C
	public void ConstractProxyIDCPingResult(List<AccountIDCPingInfo> ping_list) { }

	// RVA: 0x47A5078 Offset: 0x47A5078 VA: 0x47A5078
	private void PingGSNode(int index) { }

	// RVA: 0x47A473C Offset: 0x47A473C VA: 0x47A473C
	private void TrimPort(ref string[] strAddress) { }

	// RVA: 0x47A52C4 Offset: 0x47A52C4 VA: 0x47A52C4
	public static bool HasNeedCheckIP() { }

	// RVA: 0x47A536C Offset: 0x47A536C VA: 0x47A536C
	public bool CheckNeedShowWhenLoginFailed() { }

	// RVA: 0x47A53C8 Offset: 0x47A53C8 VA: 0x47A53C8
	public void OnServiceDisconnect(EAccount.Proto reason) { }

	// RVA: 0x47A54C0 Offset: 0x47A54C0 VA: 0x47A54C0
	public void CheckLastDisconnectReason() { }

	// RVA: 0x47A551C Offset: 0x47A551C VA: 0x47A551C
	public void CollectNetworkReportAndSend(LoadingType loadingType = 0) { }

	// RVA: 0x47A5580 Offset: 0x47A5580 VA: 0x47A5580
	public void SelfNetworkDetection(LoadingType loadingType = 0) { }

	// RVA: 0x47A5638 Offset: 0x47A5638 VA: 0x47A5638
	private void OnModuleDetectionTaskFinished(List<NetDetectionResult> results, object extra_data) { }

	// RVA: 0x47A5A84 Offset: 0x47A5A84 VA: 0x47A5A84
	private void OnDectectionTaskFinished() { }

	// RVA: 0x47A64EC Offset: 0x47A64EC VA: 0x47A64EC
	public static void CollectCDNDownloadReportAndSend(string url) { }

	// RVA: 0x47A6424 Offset: 0x47A6424 VA: 0x47A6424
	private void OnSendedReport() { }

	// RVA: 0x47A6648 Offset: 0x47A6648 VA: 0x47A6648
	private void SendPingReport(Report_Ping report_Ping) { }

	// RVA: 0x47A6874 Offset: 0x47A6874 VA: 0x47A6874
	private void SendTraceReport(Report_TraceRoute report_TraceRoute) { }

	// RVA: 0x47A6A84 Offset: 0x47A6A84 VA: 0x47A6A84
	private void SendUDPPingReport(Report_UDP_Ping report_udp_ping) { }

	// RVA: 0x47A6C90 Offset: 0x47A6C90 VA: 0x47A6C90
	private static void SendCDNTestReport(Report_CDNDownload report) { }

	// RVA: 0x47A6E98 Offset: 0x47A6E98 VA: 0x47A6E98
	public void .ctor() { }

	// RVA: 0x47A6FD4 Offset: 0x47A6FD4 VA: 0x47A6FD4
	public void <>iFixBaseProxy_Login(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EPingNodeState // TypeDefIndex: 25718
{

	// Fields
	public int value__; // 0x0
	public const UIModelConnectionReport.EPingNodeState Waiting = 0;
	public const UIModelConnectionReport.EPingNodeState Running = 1;
	public const UIModelConnectionReport.EPingNodeState Paused = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class OnCollectComplete : MulticastDelegate // TypeDefIndex: 25719
{

	// Methods

	// RVA: 0x47A7034 Offset: 0x47A7034 VA: 0x47A7034
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x47A70D4 Offset: 0x47A70D4 VA: 0x47A70D4 Slot: 13
	public virtual void Invoke();

	// RVA: 0x47A70E8 Offset: 0x47A70E8 VA: 0x47A70E8 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x47A7140 Offset: 0x47A7140 VA: 0x47A7140 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25720
{

	// Fields
	public static readonly UIModelConnectionReport.<>c <>9; // 0x0
	public static NetworkDetection.MultiTaskComplete <>9__36_0; // 0x8

	// Methods

	// RVA: 0x47A714C Offset: 0x47A714C VA: 0x47A714C
	private static void .cctor() { }

	// RVA: 0x47A71B0 Offset: 0x47A71B0 VA: 0x47A71B0
	public void .ctor() { }

	// RVA: 0x47A71B8 Offset: 0x47A71B8 VA: 0x47A71B8
	internal void <CollectCDNDownloadReportAndSend>b__36_0(List<NetDetectionResult> results, object extra_data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 25721
{

	// Fields
	public UIModelConnectionReport <>4__this; // 0x10
	public int index; // 0x18

	// Methods

	// RVA: 0x47A52BC Offset: 0x47A52BC VA: 0x47A52BC
	public void .ctor() { }

	// RVA: 0x47A754C Offset: 0x47A754C VA: 0x47A754C
	internal void <PingGSNode>b__0(List<NetDetectionResult> result, object extra_data) { }
}
