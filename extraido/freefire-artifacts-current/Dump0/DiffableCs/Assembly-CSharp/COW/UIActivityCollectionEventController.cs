// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityCollectionEventController : UIActivityContentController, IUIModelDataChangeObserver // TypeDefIndex: 15307
{

	// Fields
	private List<UIActivityCollectionSigninItemController> m_ItemList; // 0xB0
	private UIActivityCollectionEventView m_View; // 0xB8
	private ActivityGroupDesc m_GroupDesc; // 0xC0
	private UIModelActivity m_ModelActivity; // 0xC8
	private UIModelInventory m_ModelInventory; // 0xD0
	private List<UIActivityExchangeItemController> m_ExchangeDescUIs; // 0xD8
	private int m_ADWidth; // 0xE0

	// Methods

	// RVA: 0x192D218 Offset: 0x192D218 VA: 0x192D218
	public static ResourceID GetResourceID() { }

	// RVA: 0x192D2BC Offset: 0x192D2BC VA: 0x192D2BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x192D6D8 Offset: 0x192D6D8 VA: 0x192D6D8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x192D75C Offset: 0x192D75C VA: 0x192D75C Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x192D8C4 Offset: 0x192D8C4 VA: 0x192D8C4
	private void UpdateIntroData() { }

	// RVA: 0x192DC5C Offset: 0x192DC5C VA: 0x192DC5C
	private void UpdateActivityInfo() { }

	// RVA: 0x192DF2C Offset: 0x192DF2C VA: 0x192DF2C
	private void OnClickToken0() { }

	// RVA: 0x192E09C Offset: 0x192E09C VA: 0x192E09C
	private void OnClickToken1() { }

	// RVA: 0x192E20C Offset: 0x192E20C VA: 0x192E20C
	private void OnClickCountDown() { }

	// RVA: 0x192E33C Offset: 0x192E33C VA: 0x192E33C
	private void OnClickStore() { }

	// RVA: 0x192E3F4 Offset: 0x192E3F4 VA: 0x192E3F4 Slot: 65
	public override void Reload() { }

	// RVA: 0x192E5B8 Offset: 0x192E5B8 VA: 0x192E5B8 Slot: 70
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x192F6BC Offset: 0x192F6BC VA: 0x192F6BC
	private void ScrollToFirstNotClaimedItem() { }

	[IteratorStateMachine]
	// RVA: 0x192FC78 Offset: 0x192FC78 VA: 0x192FC78
	private IEnumerator OnEnableRoutine() { }

	// RVA: 0x192FD4C Offset: 0x192FD4C VA: 0x192FD4C
	private void OnEnable() { }

	// RVA: 0x192FDB4 Offset: 0x192FDB4 VA: 0x192FDB4 Slot: 71
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x192ED9C Offset: 0x192ED9C VA: 0x192ED9C
	private void RefreshList() { }

	// RVA: 0x19302A8 Offset: 0x19302A8 VA: 0x19302A8
	public void SetAD(string url) { }

	// RVA: 0x19303E8 Offset: 0x19303E8 VA: 0x19303E8
	private void OnDownloadFinish() { }

	// RVA: 0x192F110 Offset: 0x192F110 VA: 0x192F110
	private void UpdateInfos() { }

	// RVA: 0x192E7C4 Offset: 0x192E7C4 VA: 0x192E7C4
	private void CreateEventDescList() { }

	// RVA: 0x1930474 Offset: 0x1930474 VA: 0x1930474
	private UIActivityExchangeItemController CreateEventDesc(ClientActivityDesc desc) { }

	// RVA: 0x1930584 Offset: 0x1930584 VA: 0x1930584
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1930664 Offset: 0x1930664 VA: 0x1930664
	private void <UpdateInfos>b__26_0() { }

	// RVA: 0x193069C Offset: 0x193069C VA: 0x193069C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19306A4 Offset: 0x19306A4 VA: 0x19306A4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x19306AC Offset: 0x19306AC VA: 0x19306AC
	public void <>iFixBaseProxy_SetData(object P0) { }

	// RVA: 0x19306B4 Offset: 0x19306B4 VA: 0x19306B4
	public void <>iFixBaseProxy_Reload() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15305
{

	// Fields
	public static readonly UIActivityCollectionEventController.<>c <>9; // 0x0
	public static Predicate<UIActivityCollectionSigninItemController> <>9__19_0; // 0x8

	// Methods

	// RVA: 0x19306BC Offset: 0x19306BC VA: 0x19306BC
	private static void .cctor() { }

	// RVA: 0x1930720 Offset: 0x1930720 VA: 0x1930720
	public void .ctor() { }

	// RVA: 0x1930728 Offset: 0x1930728 VA: 0x1930728
	internal bool <ScrollToFirstNotClaimedItem>b__19_0(UIActivityCollectionSigninItemController temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnEnableRoutine>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15306
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIActivityCollectionEventController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x192FD20 Offset: 0x192FD20 VA: 0x192FD20
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x19307F4 Offset: 0x19307F4 VA: 0x19307F4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x19307F8 Offset: 0x19307F8 VA: 0x19307F8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x19308AC Offset: 0x19308AC VA: 0x19308AC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x19308B4 Offset: 0x19308B4 VA: 0x19308B4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x19308F4 Offset: 0x19308F4 VA: 0x19308F4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
