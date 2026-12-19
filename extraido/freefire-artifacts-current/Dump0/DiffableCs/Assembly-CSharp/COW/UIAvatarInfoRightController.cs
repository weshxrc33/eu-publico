// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIAvatarInfoRightController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 19761
{

	// Fields
	private Color32 Blue; // 0xAC
	private Color32 Green; // 0xB0
	private List<UIColor> m_TagList; // 0xB8
	private List<UILabel> m_TagLabelList; // 0xC0
	private bool m_BuyAvatarWaitStoreRes; // 0xC8
	private bool m_ShowDetailSkillDesc; // 0xC9
	private string m_AvatarUGCTutorialUrl; // 0xD0
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0xD8
	private UIModelNewPlayerUpGrades m_ModelNewPlayerUpGrades; // 0xE0
	private UIModelEvoPass m_ModelEvoPass; // 0xE8
	private AvatarProfile m_AvatarProfile; // 0xF0
	private UIAvatarSkillSlotController m_SkillSlotCtrl; // 0xF8
	private UIAvatarProfileLoveController m_LoveCtrl; // 0x100
	private UIAvatarInfoRightView m_View; // 0x108
	private UICommonGuideController m_GuideCtrl; // 0x110

	// Properties
	public uint CurrentShowAvatarId { get; }
	public uint NowEquippedAvatarId { get; }

	// Methods

	// RVA: 0x2D38DC4 Offset: 0x2D38DC4 VA: 0x2D38DC4
	public uint get_CurrentShowAvatarId() { }

	// RVA: 0x2D38E8C Offset: 0x2D38E8C VA: 0x2D38E8C
	public uint get_NowEquippedAvatarId() { }

	// RVA: 0x2D38F80 Offset: 0x2D38F80 VA: 0x2D38F80
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D3902C Offset: 0x2D3902C VA: 0x2D3902C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D39DD0 Offset: 0x2D39DD0 VA: 0x2D39DD0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2D37450 Offset: 0x2D37450 VA: 0x2D37450
	public void RefreshData() { }

	// RVA: 0x2D39ECC Offset: 0x2D39ECC VA: 0x2D39ECC
	private void RefreshNameContainer() { }

	// RVA: 0x2D3BA44 Offset: 0x2D3BA44 VA: 0x2D3BA44
	private void SetEmptySkillAvatar() { }

	// RVA: 0x2D3A188 Offset: 0x2D3A188 VA: 0x2D3A188
	private void RefreshSkillContainer() { }

	// RVA: 0x2D3AE48 Offset: 0x2D3AE48 VA: 0x2D3AE48
	private void RefreshAwakenInfoContainer() { }

	// RVA: 0x2D3B250 Offset: 0x2D3B250 VA: 0x2D3B250
	private void RefreshAvatarStrategyBtn() { }

	// RVA: 0x2D37538 Offset: 0x2D37538 VA: 0x2D37538
	public void RefreshBottomBtn() { }

	// RVA: 0x2D3BCEC Offset: 0x2D3BCEC VA: 0x2D3BCEC
	public void InitAvatarBuyBtn(AvatarProfile avatarProfileInfo) { }

	// RVA: 0x2D3B38C Offset: 0x2D3B38C VA: 0x2D3B38C
	public void RefreshProficiencyBtn() { }

	// RVA: 0x2D3B958 Offset: 0x2D3B958 VA: 0x2D3B958
	private void RefreshUGCTutorialBtn() { }

	// RVA: 0x2D3B58C Offset: 0x2D3B58C VA: 0x2D3B58C
	private void RefreshSkinColorBar() { }

	// RVA: 0x2D39D38 Offset: 0x2D39D38 VA: 0x2D39D38
	private void RefreshSkillDescState(bool showDetailSkillDesc) { }

	// RVA: 0x2D3C1A4 Offset: 0x2D3C1A4 VA: 0x2D3C1A4
	private void OnProficiencyBtnClick() { }

	// RVA: 0x2D3C458 Offset: 0x2D3C458 VA: 0x2D3C458
	private void OnAwakenAvatarSwitchBtnClick() { }

	// RVA: 0x2D3C674 Offset: 0x2D3C674 VA: 0x2D3C674
	private void OnOriAvatarSwitchBtnClick() { }

	// RVA: 0x2D3C890 Offset: 0x2D3C890 VA: 0x2D3C890
	private void OnStrategyBtnClick() { }

	// RVA: 0x2D3CA84 Offset: 0x2D3CA84 VA: 0x2D3CA84
	private void OnReplaceBtnClick() { }

	// RVA: 0x2D3B708 Offset: 0x2D3B708 VA: 0x2D3B708
	private void RefreshAvatarEquipIcon() { }

	// RVA: 0x2D3CCD0 Offset: 0x2D3CCD0 VA: 0x2D3CCD0
	private void OnBuyAvatarClick() { }

	// RVA: 0x2D3CEFC Offset: 0x2D3CEFC VA: 0x2D3CEFC
	private void BuyAvatar() { }

	// RVA: 0x2D3D260 Offset: 0x2D3D260 VA: 0x2D3D260
	private void OnFreeBtnClick() { }

	// RVA: 0x2D3D320 Offset: 0x2D3D320 VA: 0x2D3D320
	private void OnEvoPassGotoBtnClick() { }

	// RVA: 0x2D3D3E0 Offset: 0x2D3D3E0 VA: 0x2D3D3E0
	private void OnBriefSwitchBtnClick() { }

	// RVA: 0x2D3D4EC Offset: 0x2D3D4EC VA: 0x2D3D4EC
	private void OnDetailSwitchBtnClick() { }

	// RVA: 0x2D3D5F4 Offset: 0x2D3D5F4 VA: 0x2D3D5F4
	private void OnAvatarUGCTutorialBtnClick() { }

	// RVA: 0x2D3BF84 Offset: 0x2D3BF84 VA: 0x2D3BF84
	private void ChangeSkinSlider() { }

	// RVA: 0x2D3D6F8 Offset: 0x2D3D6F8 VA: 0x2D3D6F8
	private void OnSkinSliderChange() { }

	// RVA: 0x2D3D918 Offset: 0x2D3D918 VA: 0x2D3D918 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2D3D9E0 Offset: 0x2D3D9E0 VA: 0x2D3D9E0 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2D3DA6C Offset: 0x2D3DA6C VA: 0x2D3DA6C
	public void .ctor() { }

	// RVA: 0x2D3DB20 Offset: 0x2D3DB20 VA: 0x2D3DB20
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D3DB28 Offset: 0x2D3DB28 VA: 0x2D3DB28
	public void <>iFixBaseProxy_OnUIDestory() { }
}
