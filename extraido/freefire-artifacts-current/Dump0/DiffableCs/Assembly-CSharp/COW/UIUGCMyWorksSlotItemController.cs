// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCMyWorksSlotItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 23734
{

	// Fields
	public EUGCSlotDisplayType DisplayType; // 0xC8
	private UIUGCMyWorksSlotItemView m_View; // 0xD0
	private SceneEditSlotInfo m_SlotInfo; // 0xD8
	private EWorkshop.SlotType m_SlotType; // 0xE0
	private EWorkshop.SlotState m_SlotState; // 0xE4
	private UIModelSceneEdit m_Model; // 0xE8
	private UIModelUGCMyWorks m_ModelUGCMyWorks; // 0xF0
	private UIModelOptionalDownload m_ModelDownload; // 0xF8
	private float m_RedPointPadding; // 0x100
	private EUGCSlotDisplayType m_ListDisplayType; // 0x104
	private UIUGCMyWorksSlotItemController.ESpecialSlot m_SpecialSlot; // 0x108
	private uint m_CreatorLevel; // 0x10C
	private int m_CreatorLevelUnlockDelta; // 0x110

	// Methods

	// RVA: 0x40D1750 Offset: 0x40D1750 VA: 0x40D1750
	public static ResourceID GetResourceID() { }

	// RVA: 0x40D17FC Offset: 0x40D17FC VA: 0x40D17FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40D1F50 Offset: 0x40D1F50 VA: 0x40D1F50 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x40D1FE8 Offset: 0x40D1FE8 VA: 0x40D1FE8
	public void SetDisplayContext(EUGCSlotDisplayType listDisplayType, uint creatorLevel, int creatorLevelUnlockDelta) { }

	// RVA: 0x40D2074 Offset: 0x40D2074 VA: 0x40D2074
	private void OnBtnClick() { }

	// RVA: 0x40D230C Offset: 0x40D230C VA: 0x40D230C Slot: 57
	public override void OnItemBtnClick() { }

	// RVA: 0x40D29B4 Offset: 0x40D29B4 VA: 0x40D29B4 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x40D2A5C Offset: 0x40D2A5C VA: 0x40D2A5C Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x40D2ADC Offset: 0x40D2ADC VA: 0x40D2ADC Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x40D3510 Offset: 0x40D3510 VA: 0x40D3510
	private void RefreshDraftDisplay() { }

	// RVA: 0x40D3674 Offset: 0x40D3674 VA: 0x40D3674
	private void RefreshPublishedDisplay() { }

	// RVA: 0x40D25E4 Offset: 0x40D25E4 VA: 0x40D25E4
	public void RefreshRedPoint() { }

	// RVA: 0x40D443C Offset: 0x40D443C VA: 0x40D443C
	public void PlayUploadAnim() { }

	// RVA: 0x40D44B0 Offset: 0x40D44B0 VA: 0x40D44B0
	public void PlayDownloadAnim() { }

	// RVA: 0x40D3F58 Offset: 0x40D3F58 VA: 0x40D3F58
	private void ProcessUnlockContent() { }

	// RVA: 0x40D33E4 Offset: 0x40D33E4 VA: 0x40D33E4
	private void RefreshCDNMapIcon(SceneEditSlotInfo info) { }

	// RVA: 0x40D3EAC Offset: 0x40D3EAC VA: 0x40D3EAC
	private bool HasLocalCoverEdited() { }

	[IteratorStateMachine]
	// RVA: 0x40D4524 Offset: 0x40D4524 VA: 0x40D4524
	private IEnumerator WaitForShareAnim() { }

	// RVA: 0x40D4600 Offset: 0x40D4600 VA: 0x40D4600
	private void OnUGCResDownloaderClick(UGCSimpleDownloadTask resDownloadTask, bool autoDownload = false) { }

	// RVA: 0x40D4914 Offset: 0x40D4914 VA: 0x40D4914 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x40D4A8C Offset: 0x40D4A8C VA: 0x40D4A8C Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x40D4B48 Offset: 0x40D4B48 VA: 0x40D4B48
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x40D4B50 Offset: 0x40D4B50 VA: 0x40D4B50
	private void <OnUIInit>b__15_0() { }

	[CompilerGenerated]
	// RVA: 0x40D4B7C Offset: 0x40D4B7C VA: 0x40D4B7C
	private void <OnUIInit>b__15_1() { }

	[CompilerGenerated]
	// RVA: 0x40D4BA8 Offset: 0x40D4BA8 VA: 0x40D4BA8
	private void <OnItemBtnClick>b__19_0() { }

	[CompilerGenerated]
	// RVA: 0x40D4BE8 Offset: 0x40D4BE8 VA: 0x40D4BE8
	private void <ProcessUnlockContent>b__28_0() { }

	// RVA: 0x40D4C94 Offset: 0x40D4C94 VA: 0x40D4C94
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x40D4C9C Offset: 0x40D4C9C VA: 0x40D4C9C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x40D4CA4 Offset: 0x40D4CA4 VA: 0x40D4CA4
	public void <>iFixBaseProxy_OnItemBtnClick() { }

	// RVA: 0x40D4CAC Offset: 0x40D4CAC VA: 0x40D4CAC
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x40D4CB4 Offset: 0x40D4CB4 VA: 0x40D4CB4
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESpecialSlot // TypeDefIndex: 23732
{

	// Fields
	public int value__; // 0x0
	public const UIUGCMyWorksSlotItemController.ESpecialSlot None = 0;
	public const UIUGCMyWorksSlotItemController.ESpecialSlot CreatorLevel = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitForShareAnim>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23733
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIUGCMyWorksSlotItemController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x40D45D4 Offset: 0x40D45D4 VA: 0x40D45D4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x40D4CBC Offset: 0x40D4CBC VA: 0x40D4CBC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x40D4CC0 Offset: 0x40D4CC0 VA: 0x40D4CC0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x40D4DA4 Offset: 0x40D4DA4 VA: 0x40D4DA4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x40D4DAC Offset: 0x40D4DAC VA: 0x40D4DAC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x40D4DEC Offset: 0x40D4DEC VA: 0x40D4DEC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
