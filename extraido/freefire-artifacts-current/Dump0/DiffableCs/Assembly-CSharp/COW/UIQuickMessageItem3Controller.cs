// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIQuickMessageItem3Controller : UIBaseController, IQuickMsgContainerData, IQuickMsgItemData, IUIModelDataChangeObserver // TypeDefIndex: 23192
{

	// Fields
	private UIQuickMessageSettingItem3View m_View; // 0xB0
	private UIQuickMessageSettingController m_Parent; // 0xB8
	private GameObject m_Glow; // 0xC0
	private GameObject m_GlowVoice; // 0xC8
	private GameObject m_Icon; // 0xD0
	private Nullable<uint> m_GlowingMsgId; // 0xD8
	private uint m_MsgId; // 0xE0
	private bool m_NeedDownload; // 0xE4
	private UIModelQuickMessage m_ModelQuickMessage; // 0xE8
	private UINewDownloadInfoController m_DownloadCtrl; // 0xF0
	[CompilerGenerated]
	private int <ContainerIdx>k__BackingField; // 0xF8
	private Coroutine m_ReplaceIconCo; // 0x100

	// Properties
	public int ContainerIdx { get; set; }
	public uint MsgId { get; }
	public uint Type { get; }

	// Methods

	// RVA: 0x3E815A4 Offset: 0x3E815A4 VA: 0x3E815A4
	public static ResourceID GetResourceID() { }

	[CompilerGenerated]
	// RVA: 0x3E81650 Offset: 0x3E81650 VA: 0x3E81650 Slot: 56
	public int get_ContainerIdx() { }

	[CompilerGenerated]
	// RVA: 0x3E81658 Offset: 0x3E81658 VA: 0x3E81658
	private void set_ContainerIdx(int value) { }

	// RVA: 0x3E81660 Offset: 0x3E81660 VA: 0x3E81660 Slot: 57
	public uint get_MsgId() { }

	// RVA: 0x3E816C0 Offset: 0x3E816C0 VA: 0x3E816C0 Slot: 58
	public uint get_Type() { }

	// RVA: 0x3E81720 Offset: 0x3E81720 VA: 0x3E81720 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E819E8 Offset: 0x3E819E8 VA: 0x3E819E8
	public void RefreshAfterCreate(int containerIdx) { }

	// RVA: 0x3E81C38 Offset: 0x3E81C38 VA: 0x3E81C38
	private void OnBtnClick() { }

	// RVA: 0x3E8231C Offset: 0x3E8231C VA: 0x3E8231C
	public void RefreshUI(CSVBaseData data) { }

	[IteratorStateMachine]
	// RVA: 0x3E83278 Offset: 0x3E83278 VA: 0x3E83278
	private IEnumerator DelayHideReplaceIcon() { }

	// RVA: 0x3E82FA0 Offset: 0x3E82FA0 VA: 0x3E82FA0
	private void ShowGlow(bool value) { }

	// RVA: 0x3E82B48 Offset: 0x3E82B48 VA: 0x3E82B48
	private void ShowVoicePlayingVfx(bool value) { }

	// RVA: 0x3E83328 Offset: 0x3E83328 VA: 0x3E83328
	private void RefreshDownloadView() { }

	// RVA: 0x3E81DD0 Offset: 0x3E81DD0 VA: 0x3E81DD0
	private void DownloadSecondConfirmWnd() { }

	// RVA: 0x3E83898 Offset: 0x3E83898 VA: 0x3E83898
	private void DownloadRes() { }

	// RVA: 0x3E83780 Offset: 0x3E83780 VA: 0x3E83780
	private void ClearDownloadView() { }

	// RVA: 0x3E83AB0 Offset: 0x3E83AB0 VA: 0x3E83AB0 Slot: 59
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E83B88 Offset: 0x3E83B88 VA: 0x3E83B88 Slot: 60
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3E83C14 Offset: 0x3E83C14 VA: 0x3E83C14
	public void .ctor() { }

	// RVA: 0x3E83C9C Offset: 0x3E83C9C VA: 0x3E83C9C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayHideReplaceIcon>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23191
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIQuickMessageItem3Controller <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3E83754 Offset: 0x3E83754 VA: 0x3E83754
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3E83CA4 Offset: 0x3E83CA4 VA: 0x3E83CA4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3E83CA8 Offset: 0x3E83CA8 VA: 0x3E83CA8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3E83E14 Offset: 0x3E83E14 VA: 0x3E83E14 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3E83E1C Offset: 0x3E83E1C VA: 0x3E83E1C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3E83E5C Offset: 0x3E83E5C VA: 0x3E83E5C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
