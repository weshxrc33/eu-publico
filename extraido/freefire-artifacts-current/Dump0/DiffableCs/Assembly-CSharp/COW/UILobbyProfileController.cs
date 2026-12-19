// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyProfileController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22570
{

	// Fields
	private UILobbyProfileView m_View; // 0xB0
	private UIBaseProfileInfoController m_Profile; // 0xB8
	private ulong m_Account; // 0xC0
	private UICommonGuideController m_CommonGuideCtrl; // 0xC8
	private UITipsNormalController m_TipsCtrl; // 0xD0

	// Methods

	// RVA: 0x3B67F74 Offset: 0x3B67F74 VA: 0x3B67F74
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B68020 Offset: 0x3B68020 VA: 0x3B68020 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B68820 Offset: 0x3B68820 VA: 0x3B68820 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3B68A90 Offset: 0x3B68A90 VA: 0x3B68A90 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3B68B30 Offset: 0x3B68B30 VA: 0x3B68B30
	public void UpdateProfileData(ulong account = 0) { }

	// RVA: 0x3B68F94 Offset: 0x3B68F94 VA: 0x3B68F94
	private void OnBtnRenameClick() { }

	// RVA: 0x3B690D4 Offset: 0x3B690D4 VA: 0x3B690D4
	public void SetGuideVisable(bool show) { }

	// RVA: 0x3B69148 Offset: 0x3B69148 VA: 0x3B69148
	public void EnableHeadClick(bool enabled) { }

	// RVA: 0x3B691B4 Offset: 0x3B691B4 VA: 0x3B691B4
	private void OnHeadClick() { }

	// RVA: 0x3B696A4 Offset: 0x3B696A4 VA: 0x3B696A4
	private void OnRenameBtnStateChange(bool show_flag) { }

	// RVA: 0x3B6972C Offset: 0x3B6972C VA: 0x3B6972C
	private void OnShowRankChanged() { }

	// RVA: 0x3B69828 Offset: 0x3B69828 VA: 0x3B69828 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3B69974 Offset: 0x3B69974 VA: 0x3B69974 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3B69A90 Offset: 0x3B69A90 VA: 0x3B69A90
	private void OnShowProfileCustomGuide(UiShowProfileCustomGuideContext ctx) { }

	// RVA: 0x3B69DCC Offset: 0x3B69DCC VA: 0x3B69DCC
	private void OnCloseCommonGuide() { }

	// RVA: 0x3B686F0 Offset: 0x3B686F0 VA: 0x3B686F0
	public bool CheckNeedShowTakePhotoTips() { }

	// RVA: 0x3B69EB4 Offset: 0x3B69EB4 VA: 0x3B69EB4
	public void .ctor() { }

	// RVA: 0x3B69F3C Offset: 0x3B69F3C VA: 0x3B69F3C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B69F44 Offset: 0x3B69F44 VA: 0x3B69F44
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3B69F4C Offset: 0x3B69F4C VA: 0x3B69F4C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
