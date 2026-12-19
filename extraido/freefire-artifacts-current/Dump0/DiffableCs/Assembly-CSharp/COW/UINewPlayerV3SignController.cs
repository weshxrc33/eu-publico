// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UINewPlayerV3SignController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 18118
{

	// Fields
	private UINewPlayerV3SignView m_View; // 0xF0
	private UIModelNewPlayerV3 m_ModelNewPlayer; // 0xF8
	private readonly List<UINewPlayerV3SignItemController> m_SignRewardItemCtrlList; // 0x100
	private Action m_SignPopWndCloseAction; // 0x108
	private Action<int> m_BigRewardGotoAction; // 0x110

	// Methods

	// RVA: 0x2646A40 Offset: 0x2646A40 VA: 0x2646A40
	public static ResourceID GetResourceID() { }

	// RVA: 0x2646AEC Offset: 0x2646AEC VA: 0x2646AEC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2646E28 Offset: 0x2646E28 VA: 0x2646E28 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2646E8C Offset: 0x2646E8C VA: 0x2646E8C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2646F9C Offset: 0x2646F9C VA: 0x2646F9C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2647000 Offset: 0x2647000 VA: 0x2647000 Slot: 59
	public override int GlassDelay() { }

	// RVA: 0x2647060 Offset: 0x2647060 VA: 0x2647060
	public void ClaimSignRewards() { }

	// RVA: 0x26471F8 Offset: 0x26471F8 VA: 0x26471F8
	public void SetSignPopWndCloseAction(Action signPopWndCloseAction) { }

	// RVA: 0x2647268 Offset: 0x2647268 VA: 0x2647268
	public void SetBigRewardGotoAction(Action<int> bigRewardGotoAction) { }

	// RVA: 0x26472D8 Offset: 0x26472D8 VA: 0x26472D8
	private void LoadStaticContent() { }

	// RVA: 0x26474F8 Offset: 0x26474F8 VA: 0x26474F8
	private void RefreshSignDynamicContent() { }

	// RVA: 0x2646DC0 Offset: 0x2646DC0 VA: 0x2646DC0
	private void RefreshView() { }

	// RVA: 0x26476D8 Offset: 0x26476D8 VA: 0x26476D8
	private void OnCloseBtnClick() { }

	// RVA: 0x264775C Offset: 0x264775C VA: 0x264775C
	public void BigRewardClick(int day) { }

	// RVA: 0x26477E4 Offset: 0x26477E4 VA: 0x26477E4 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x26478B0 Offset: 0x26478B0 VA: 0x26478B0 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x264793C Offset: 0x264793C VA: 0x264793C
	public void .ctor() { }

	// RVA: 0x26479C8 Offset: 0x26479C8 VA: 0x26479C8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26479D0 Offset: 0x26479D0 VA: 0x26479D0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x26479D8 Offset: 0x26479D8 VA: 0x26479D8
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x26479E0 Offset: 0x26479E0 VA: 0x26479E0
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x26479E8 Offset: 0x26479E8 VA: 0x26479E8
	public int <>iFixBaseProxy_GlassDelay() { }
}
