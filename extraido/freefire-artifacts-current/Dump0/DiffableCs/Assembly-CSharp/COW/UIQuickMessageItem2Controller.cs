// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIQuickMessageItem2Controller : UIEasyListItemController, IQuickMsgContainerData, IQuickMsgItemData, IUIModelDataChangeObserver // TypeDefIndex: 23190
{

	// Fields
	private UIQuickMessageSettingController m_Parent; // 0xC8
	private UIQuickMessageSettingItem2View m_View; // 0xD0
	private GameObject m_Glow; // 0xD8
	private GameObject m_GlowVoice; // 0xE0
	private GameObject m_Icon; // 0xE8
	private Nullable<uint> m_GlowingMsgId; // 0xF0
	private uint m_MsgId; // 0xF8
	private bool m_NeedDownload; // 0xFC
	private UIModelQuickMessage m_ModelQuickMessage; // 0x100
	private UINewDownloadInfoController m_DownloadCtrl; // 0x108
	private const int DragDropBtnDepth = 12;
	private Coroutine m_ReplaceIconCo; // 0x110

	// Properties
	public int ContainerIdx { get; }
	public uint MsgId { get; }
	public uint Type { get; }

	// Methods

	// RVA: 0x3E7E824 Offset: 0x3E7E824 VA: 0x3E7E824
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E7E8D0 Offset: 0x3E7E8D0 VA: 0x3E7E8D0 Slot: 64
	public int get_ContainerIdx() { }

	// RVA: 0x3E7E930 Offset: 0x3E7E930 VA: 0x3E7E930 Slot: 65
	public uint get_MsgId() { }

	// RVA: 0x3E7E990 Offset: 0x3E7E990 VA: 0x3E7E990 Slot: 66
	public uint get_Type() { }

	// RVA: 0x3E7E9F0 Offset: 0x3E7E9F0 VA: 0x3E7E9F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E7ECB4 Offset: 0x3E7ECB4 VA: 0x3E7ECB4
	public void RefreshAfterCreate() { }

	// RVA: 0x3E7EEFC Offset: 0x3E7EEFC VA: 0x3E7EEFC Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3E7FA70 Offset: 0x3E7FA70 VA: 0x3E7FA70
	private void OnBtnClick() { }

	// RVA: 0x3E7EFE8 Offset: 0x3E7EFE8 VA: 0x3E7EFE8
	private void RefreshUI(CSVBaseData data) { }

	[IteratorStateMachine]
	// RVA: 0x3E80A4C Offset: 0x3E80A4C VA: 0x3E80A4C
	private IEnumerator DelayHideReplaceIcon() { }

	// RVA: 0x3E80778 Offset: 0x3E80778 VA: 0x3E80778
	private void ShowGlow(bool value) { }

	// RVA: 0x3E80364 Offset: 0x3E80364 VA: 0x3E80364
	private void ShowVoicePlayingVfx(bool value) { }

	// RVA: 0x3E80AFC Offset: 0x3E80AFC VA: 0x3E80AFC
	private void RefreshDownloadView() { }

	// RVA: 0x3E7FC50 Offset: 0x3E7FC50 VA: 0x3E7FC50
	private void DownloadSecondConfirmWnd() { }

	// RVA: 0x3E81058 Offset: 0x3E81058 VA: 0x3E81058
	private void DownloadRes() { }

	// RVA: 0x3E80F40 Offset: 0x3E80F40 VA: 0x3E80F40
	private void ClearDownloadView() { }

	// RVA: 0x3E81270 Offset: 0x3E81270 VA: 0x3E81270 Slot: 67
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E81348 Offset: 0x3E81348 VA: 0x3E81348 Slot: 68
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3E813D4 Offset: 0x3E813D4 VA: 0x3E813D4
	public void .ctor() { }

	// RVA: 0x3E813DC Offset: 0x3E813DC VA: 0x3E813DC
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayHideReplaceIcon>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23189
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIQuickMessageItem2Controller <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3E80F14 Offset: 0x3E80F14 VA: 0x3E80F14
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3E813E4 Offset: 0x3E813E4 VA: 0x3E813E4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3E813E8 Offset: 0x3E813E8 VA: 0x3E813E8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3E81554 Offset: 0x3E81554 VA: 0x3E81554 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3E8155C Offset: 0x3E8155C VA: 0x3E8155C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3E8159C Offset: 0x3E8159C VA: 0x3E8159C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
