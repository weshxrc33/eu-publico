// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIActivityV2FriendReunionInviterProgressController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 16726
{

	// Fields
	private UIActivityV2FriendReunionInviterProgressView m_View; // 0xB0
	private List<UIActivityV2FriendReunionInviterProgressItemController> m_V2FriendReunionInviterProgressItemControllerList; // 0xB8
	private List<CallbackProcessDesc> m_CallbackProcessDescs; // 0xC0
	private UIModelFriendReunion m_ModelFriendReunion; // 0xC8
	private UIActivityV2FriendReunionInviterDetailAwardPopController m_GrowPathDetailAwardPopController; // 0xD0
	private int m_SelectedIndex; // 0xD8

	// Methods

	// RVA: 0x1F0F0D8 Offset: 0x1F0F0D8 VA: 0x1F0F0D8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F0F184 Offset: 0x1F0F184 VA: 0x1F0F184 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F0FA04 Offset: 0x1F0FA04 VA: 0x1F0FA04 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1F0FA68 Offset: 0x1F0FA68 VA: 0x1F0FA68 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1F0FACC Offset: 0x1F0FACC VA: 0x1F0FACC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1F0FB30 Offset: 0x1F0FB30 VA: 0x1F0FB30 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x1F0FB94 Offset: 0x1F0FB94 VA: 0x1F0FB94 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x1F0F4D8 Offset: 0x1F0F4D8 VA: 0x1F0F4D8
	private void InitData() { }

	// RVA: 0x1F0F99C Offset: 0x1F0F99C VA: 0x1F0F99C
	private void RefreshView() { }

	// RVA: 0x1F0FBF8 Offset: 0x1F0FBF8 VA: 0x1F0FBF8
	private void RefreshScoreNum() { }

	// RVA: 0x1F0FCA0 Offset: 0x1F0FCA0 VA: 0x1F0FCA0
	private void RefreshProgressVal() { }

	// RVA: 0x1F0F568 Offset: 0x1F0F568 VA: 0x1F0F568
	private void InitView() { }

	// RVA: 0x1F0FE68 Offset: 0x1F0FE68 VA: 0x1F0FE68
	public void SetDetailAward(Transform transform, List<AwardDesc> awardDescs) { }

	// RVA: 0x1F100A0 Offset: 0x1F100A0 VA: 0x1F100A0
	public int GetSelectIndex() { }

	// RVA: 0x1F0EFB8 Offset: 0x1F0EFB8 VA: 0x1F0EFB8
	public void OnDetailAwardPopClose() { }

	// RVA: 0x1F10100 Offset: 0x1F10100 VA: 0x1F10100
	private void OnBtnShareClicked() { }

	// RVA: 0x1F102CC Offset: 0x1F102CC VA: 0x1F102CC Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1F10358 Offset: 0x1F10358 VA: 0x1F10358 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1F10498 Offset: 0x1F10498 VA: 0x1F10498
	public void .ctor() { }

	// RVA: 0x1F10520 Offset: 0x1F10520 VA: 0x1F10520
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F10528 Offset: 0x1F10528 VA: 0x1F10528
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1F10530 Offset: 0x1F10530 VA: 0x1F10530
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1F10538 Offset: 0x1F10538 VA: 0x1F10538
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1F10540 Offset: 0x1F10540 VA: 0x1F10540
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x1F10548 Offset: 0x1F10548 VA: 0x1F10548
	public void <>iFixBaseProxy_AfterScreenshot() { }
}
