// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRoomHangupWaitingController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23310
{

	// Fields
	private UIRoomHangupWaitingView m_View; // 0xB0
	public Action OnCancel; // 0xB8
	public Action OnQuickStart; // 0xC0
	private UIModelCustomRoom m_ModelRoom; // 0xC8
	private UIModelOptionalDownload m_ModelDownload; // 0xD0
	private UIGroupWaitingDropItem m_DragItem; // 0xD8

	// Methods

	// RVA: 0x3F09CD8 Offset: 0x3F09CD8 VA: 0x3F09CD8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F09D84 Offset: 0x3F09D84 VA: 0x3F09D84 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F0A730 Offset: 0x3F0A730 VA: 0x3F0A730
	protected void OnBtnBack() { }

	// RVA: 0x3F0A83C Offset: 0x3F0A83C VA: 0x3F0A83C
	private void OnQuickStartClick() { }

	// RVA: 0x3F0A8B8 Offset: 0x3F0A8B8 VA: 0x3F0A8B8
	private void OnGetRemind(int remindType) { }

	// RVA: 0x3F0ABE8 Offset: 0x3F0ABE8 VA: 0x3F0ABE8
	private void RefreshOptionalMapResDownloader() { }

	// RVA: 0x3F0AED0 Offset: 0x3F0AED0 VA: 0x3F0AED0
	private void RefreshUGCMapResDownloader() { }

	// RVA: 0x3F0A360 Offset: 0x3F0A360 VA: 0x3F0A360
	public void RefreshUI() { }

	[IteratorStateMachine]
	// RVA: 0x3F0AAFC Offset: 0x3F0AAFC VA: 0x3F0AAFC
	private IEnumerator SetButtonShowTime(UIButton btn, float showTime) { }

	// RVA: 0x3F0B414 Offset: 0x3F0B414 VA: 0x3F0B414
	public bool IsDragging() { }

	// RVA: 0x3F0B4E4 Offset: 0x3F0B4E4 VA: 0x3F0B4E4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3F0B5D0 Offset: 0x3F0B5D0 VA: 0x3F0B5D0 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3F0B850 Offset: 0x3F0B850 VA: 0x3F0B850
	public void .ctor() { }

	// RVA: 0x3F0B8D8 Offset: 0x3F0B8D8 VA: 0x3F0B8D8
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetButtonShowTime>d__14 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23309
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float showTime; // 0x20
	public UIRoomHangupWaitingController <>4__this; // 0x28
	public UIButton btn; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3F0B3E8 Offset: 0x3F0B3E8 VA: 0x3F0B3E8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3F0B8E0 Offset: 0x3F0B8E0 VA: 0x3F0B8E0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3F0B8E4 Offset: 0x3F0B8E4 VA: 0x3F0B8E4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3F0B9CC Offset: 0x3F0B9CC VA: 0x3F0B9CC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3F0B9D4 Offset: 0x3F0B9D4 VA: 0x3F0B9D4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3F0BA14 Offset: 0x3F0BA14 VA: 0x3F0BA14 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
