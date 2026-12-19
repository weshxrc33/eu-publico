// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCMapDataCacheManager // TypeDefIndex: 14241
{

	// Fields
	public const int BatchRequestMaxCodeCount = 50;
	private readonly Dictionary<string, UGCMapCacheEntry> m_ImportantDict; // 0x10
	private readonly UGCLRUDataCachePool<string, UGCMapCacheEntry> m_Pool; // 0x18
	private readonly Dictionary<string, string> m_ShortToLongCode; // 0x20
	private readonly HashSet<string> m_RequestingCodes; // 0x28
	private readonly List<string> m_PendingBatchCodes; // 0x30
	private uint m_FlushDelayCallId; // 0x38
	private uint m_ScheduledClearDelayCallId; // 0x3C
	private readonly Action<List<string>> m_NotifyCodesRefreshed; // 0x40

	// Methods

	// RVA: 0x77CDFA0 Offset: 0x77CDFA0 VA: 0x77CDFA0
	public void .ctor(Action<List<string>> notifyCodesRefreshed) { }

	// RVA: 0x77CE1BC Offset: 0x77CE1BC VA: 0x77CE1BC
	public bool TryGet(string anyCode, out SceneEditSlotInfo info, bool requestIfMiss = false) { }

	// RVA: 0x77CE2A8 Offset: 0x77CE2A8 VA: 0x77CE2A8
	public bool TryGetEntry(string anyCode, out UGCMapCacheEntry entry, bool requestIfMiss = false) { }

	[IDTag(1)]
	// RVA: 0x77CE834 Offset: 0x77CE834 VA: 0x77CE834
	public void Put(WorkshopBasicInfo info, EWorkshop.SlotState state, bool important = false) { }

	[IDTag(0)]
	// RVA: 0x77CE8DC Offset: 0x77CE8DC VA: 0x77CE8DC
	public void Put(SceneEditSlotInfo info, EWorkshop.SlotState state, bool important = false) { }

	// RVA: 0x77CEC20 Offset: 0x77CEC20 VA: 0x77CEC20
	public bool MarkImportant(string anyCode) { }

	// RVA: 0x77CEDF8 Offset: 0x77CEDF8 VA: 0x77CEDF8
	public void ScheduleClear(float delaySeconds) { }

	// RVA: 0x77CEF30 Offset: 0x77CEF30 VA: 0x77CEF30
	public void CancelScheduledClear() { }

	// RVA: 0x77CEFE4 Offset: 0x77CEFE4 VA: 0x77CEFE4
	private void OnScheduledClear() { }

	// RVA: 0x77CF17C Offset: 0x77CF17C VA: 0x77CF17C
	public void Clear() { }

	// RVA: 0x77CE408 Offset: 0x77CE408 VA: 0x77CE408
	public static string NormalizeCode(string anyCode) { }

	// RVA: 0x77CE554 Offset: 0x77CE554 VA: 0x77CE554
	private string GetLookupKey(string normalizedCode) { }

	// RVA: 0x77CE62C Offset: 0x77CE62C VA: 0x77CE62C
	private void EnqueueMissRequest(string normalizedCode) { }

	// RVA: 0x77CF308 Offset: 0x77CF308 VA: 0x77CF308
	private void FlushPendingRequests() { }

	// RVA: 0x77CF474 Offset: 0x77CF474 VA: 0x77CF474
	private void SendBatchRequest(List<string> batchCodes) { }

	// RVA: 0x77CF72C Offset: 0x77CF72C VA: 0x77CF72C
	private void NotifyRefreshed(List<string> codes) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 14240
{

	// Fields
	public UGCMapDataCacheManager <>4__this; // 0x10
	public List<string> batchCodes; // 0x18

	// Methods

	// RVA: 0x77CF724 Offset: 0x77CF724 VA: 0x77CF724
	public void .ctor() { }

	// RVA: 0x77CF7AC Offset: 0x77CF7AC VA: 0x77CF7AC
	internal void <SendBatchRequest>b__0(HttpErrorCode errorCode, object res) { }
}
