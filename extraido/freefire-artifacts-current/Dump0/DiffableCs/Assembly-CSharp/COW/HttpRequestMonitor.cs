// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class HttpRequestMonitor : IHttpManagerMonitor // TypeDefIndex: 14401
{

	// Fields
	public ulong LoginTime; // 0x10
	private bool forceBlockUI; // 0x18
	private int m_HasSendCountSinceLoginDesc; // 0x1C
	private static HttpRequestMonitor instance; // 0x0

	// Properties
	public static HttpRequestMonitor Instance { get; }

	// Methods

	// RVA: 0x1621EF8 Offset: 0x1621EF8 VA: 0x1621EF8
	public static HttpRequestMonitor get_Instance() { }

	// RVA: 0x1621FC8 Offset: 0x1621FC8 VA: 0x1621FC8
	public void SetForceBlockUI(bool block) { }

	// RVA: 0x1622120 Offset: 0x1622120 VA: 0x1622120 Slot: 4
	public void OnStartRequest(HttpManager.EHttpChannel channel, HttpRequest curHttpReq) { }

	// RVA: 0x16223B4 Offset: 0x16223B4 VA: 0x16223B4 Slot: 5
	public void OnEndRequest(HttpManager.EHttpChannel channel, string cmd, bool hasNext, IHttpRequest curReq) { }

	// RVA: 0x16224D0 Offset: 0x16224D0 VA: 0x16224D0 Slot: 6
	public void OnUnauthorized(HttpManager.EHttpChannel channel) { }

	// RVA: 0x16228E4 Offset: 0x16228E4 VA: 0x16228E4 Slot: 7
	public void OnRetryFailed(HttpManager.EHttpChannel channel, HttpRequest curHttpReq) { }

	[IDTag(1)]
	// RVA: 0x1622CC0 Offset: 0x1622CC0 VA: 0x1622CC0
	public bool IsQueueningHttpMessageType(ServiceMessageTypeHTTP httpMessgeType, ref IHttpRequest httpReq) { }

	[IDTag(0)]
	// RVA: 0x1622DB8 Offset: 0x1622DB8 VA: 0x1622DB8
	public bool IsQueueningHttpMessageType(ServiceMessageTypeHTTP httpMessgeType) { }

	// RVA: 0x1622EA4 Offset: 0x1622EA4 VA: 0x1622EA4
	public void OnApplicationResume() { }

	// RVA: 0x162333C Offset: 0x162333C VA: 0x162333C
	public void ResetSendCountSinceLoginDesc() { }

	// RVA: 0x1623394 Offset: 0x1623394 VA: 0x1623394
	public int SendCountSinceLoginDesc() { }

	// RVA: 0x1621FC0 Offset: 0x1621FC0 VA: 0x1621FC0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14400
{

	// Fields
	public static readonly HttpRequestMonitor.<>c <>9; // 0x0
	public static Action <>9__9_0; // 0x8
	public static Action <>9__10_0; // 0x10
	public static Action <>9__13_0; // 0x18

	// Methods

	// RVA: 0x16233EC Offset: 0x16233EC VA: 0x16233EC
	private static void .cctor() { }

	// RVA: 0x1623450 Offset: 0x1623450 VA: 0x1623450
	public void .ctor() { }

	// RVA: 0x1623458 Offset: 0x1623458 VA: 0x1623458
	internal void <OnUnauthorized>b__9_0() { }

	// RVA: 0x16235D4 Offset: 0x16235D4 VA: 0x16235D4
	internal void <OnRetryFailed>b__10_0() { }

	// RVA: 0x1623728 Offset: 0x1623728 VA: 0x1623728
	internal void <OnApplicationResume>b__13_0() { }
}
