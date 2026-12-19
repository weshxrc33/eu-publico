// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCUserCenterLevelInfoController : UIBaseController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 18961
{

	// Fields
	private UIModelSceneEdit m_Model; // 0xB0
	private UIUGCUserCenterLevelInfoView m_View; // 0xB8

	// Methods

	// RVA: 0x2977AF8 Offset: 0x2977AF8 VA: 0x2977AF8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2977BAC Offset: 0x2977BAC VA: 0x2977BAC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2978020 Offset: 0x2978020 VA: 0x2978020 Slot: 58
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x29780A0 Offset: 0x29780A0 VA: 0x29780A0 Slot: 59
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2978104 Offset: 0x2978104 VA: 0x2978104 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x29781E4 Offset: 0x29781E4 VA: 0x29781E4 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2978254 Offset: 0x2978254 VA: 0x2978254
	private void OnUpdatePersonServer() { }

	// RVA: 0x29782C8 Offset: 0x29782C8 VA: 0x29782C8
	private void OnUpdatePersonInfo() { }

	// RVA: 0x297877C Offset: 0x297877C VA: 0x297877C
	private void RefreshLevelRewardRankView() { }

	// RVA: 0x29789D8 Offset: 0x29789D8 VA: 0x29789D8
	private void OnViewLevelsRewardBtnClick() { }

	// RVA: 0x2978A60 Offset: 0x2978A60 VA: 0x2978A60
	private void OnLevelRewardMaskBtnClick() { }

	// RVA: 0x2978AC0 Offset: 0x2978AC0 VA: 0x2978AC0
	private void HideLevelRewardPanel() { }

	// RVA: 0x2978B40 Offset: 0x2978B40 VA: 0x2978B40
	private void ShowPreviewItem(UiHudSceneeditRankrewardItemClickContext ctx) { }

	// RVA: 0x2978C94 Offset: 0x2978C94 VA: 0x2978C94
	private void OnRankRewardLevelUp(UiSceneeditGetrankrewardleveluprewardContext ctx) { }

	// RVA: 0x2978E40 Offset: 0x2978E40 VA: 0x2978E40
	public void .ctor() { }

	// RVA: 0x2978EC8 Offset: 0x2978EC8 VA: 0x2978EC8
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_0 // TypeDefIndex: 18960
{

	// Fields
	public uint level; // 0x10

	// Methods

	// RVA: 0x29789D0 Offset: 0x29789D0 VA: 0x29789D0
	public void .ctor() { }

	// RVA: 0x2978ED0 Offset: 0x2978ED0 VA: 0x2978ED0
	internal bool <RefreshLevelRewardRankView>b__0(WorkShopLevelExp data) { }
}
