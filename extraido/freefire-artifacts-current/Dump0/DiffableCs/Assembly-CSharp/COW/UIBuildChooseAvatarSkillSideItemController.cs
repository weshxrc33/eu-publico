// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBuildChooseAvatarSkillSideItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 19929
{

	// Fields
	private bool m_isActiveSkill; // 0xAA
	private int m_Index; // 0xAC
	private SkillInfo m_Data; // 0xB0
	private UIBuildChooseAvatarSkillSideItemView m_View; // 0xB8
	private UIAvatarSkillSlotController m_AvatarSkillSlotCtrl; // 0xC0
	private UIChangeStatusController m_ChangeStatusCtrl; // 0xC8
	private AvatarSkillData m_SkillData; // 0xD0
	private AvatarProfile m_Profile; // 0xD8
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0xE0
	private UIModelLoadout m_ModelLoadout; // 0xE8
	private bool m_IsCSBPMode; // 0xF0

	// Properties
	public bool IsCSBPMode { get; set; }
	public bool CanGuide { get; }
	public bool IsSelected { get; }
	public bool IsEquiped { get; }
	public UIWidget AvatarSkillItemGuideWidget { get; }
	public UIButton AvatarSkillItemGuideButton { get; }
	public UIWidget AvatarSkillItemBuyGuideWidget { get; }
	public UIButton AvatarSkillItemBuyGuideButton { get; }

	// Methods

	// RVA: 0x2E4AA4C Offset: 0x2E4AA4C VA: 0x2E4AA4C
	public bool get_IsCSBPMode() { }

	// RVA: 0x2E4AAAC Offset: 0x2E4AAAC VA: 0x2E4AAAC
	public void set_IsCSBPMode(bool value) { }

	// RVA: 0x2E4AB14 Offset: 0x2E4AB14 VA: 0x2E4AB14
	private void OnTagTableReposition() { }

	// RVA: 0x2E4AC60 Offset: 0x2E4AC60 VA: 0x2E4AC60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E4B3D4 Offset: 0x2E4B3D4 VA: 0x2E4B3D4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2E4B590 Offset: 0x2E4B590 VA: 0x2E4B590
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E4B63C Offset: 0x2E4B63C VA: 0x2E4B63C
	private void OnTipsClick() { }

	// RVA: 0x2E4B9F4 Offset: 0x2E4B9F4 VA: 0x2E4B9F4
	private void OnBuyClick() { }

	// RVA: 0x2E4C148 Offset: 0x2E4C148 VA: 0x2E4C148
	private void OnGoposClick() { }

	// RVA: 0x2E4C288 Offset: 0x2E4C288 VA: 0x2E4C288
	private void OnItemBtnSelect() { }

	// RVA: 0x2E4CBFC Offset: 0x2E4CBFC VA: 0x2E4CBFC
	private void ShowCloseFriendName() { }

	// RVA: 0x2E4CDD4 Offset: 0x2E4CDD4 VA: 0x2E4CDD4
	private object GetAvatarId() { }

	// RVA: 0x2E4BDC4 Offset: 0x2E4BDC4 VA: 0x2E4BDC4
	private void GainAvatar(uint avatarId) { }

	// RVA: 0x2E4CF74 Offset: 0x2E4CF74 VA: 0x2E4CF74
	private void SetViewData(object data, int data_index) { }

	// RVA: 0x2E4E1DC Offset: 0x2E4E1DC VA: 0x2E4E1DC
	private void CloseCountDownLabel() { }

	// RVA: 0x2E4C8F0 Offset: 0x2E4C8F0 VA: 0x2E4C8F0
	private void OnSpringClickback() { }

	// RVA: 0x2E4CA40 Offset: 0x2E4CA40 VA: 0x2E4CA40
	private void RefreshChooseSkillWnd() { }

	// RVA: 0x2E4CEBC Offset: 0x2E4CEBC VA: 0x2E4CEBC
	private uint GetAvatarIdBySkillId(uint _skillid) { }

	// RVA: 0x2E49EF8 Offset: 0x2E49EF8 VA: 0x2E49EF8
	public void SetBaseDepth(int depth) { }

	// RVA: 0x2E4E33C Offset: 0x2E4E33C VA: 0x2E4E33C Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x2E4E3D0 Offset: 0x2E4E3D0 VA: 0x2E4E3D0 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x2E4E4E8 Offset: 0x2E4E4E8 VA: 0x2E4E4E8 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x2E469D0 Offset: 0x2E469D0 VA: 0x2E469D0
	public void SetSelect(bool state) { }

	// RVA: 0x2E46A9C Offset: 0x2E46A9C VA: 0x2E46A9C
	public void SetEquip(bool state) { }

	// RVA: 0x2E46970 Offset: 0x2E46970 VA: 0x2E46970
	public SkillInfo GetSkillInfo() { }

	// RVA: 0x2E4923C Offset: 0x2E4923C VA: 0x2E4923C
	public bool get_CanGuide() { }

	// RVA: 0x2E493C4 Offset: 0x2E493C4 VA: 0x2E493C4
	public bool get_IsSelected() { }

	// RVA: 0x2E491D0 Offset: 0x2E491D0 VA: 0x2E491D0
	public bool get_IsEquiped() { }

	// RVA: 0x2E492C4 Offset: 0x2E492C4 VA: 0x2E492C4
	public UIWidget get_AvatarSkillItemGuideWidget() { }

	// RVA: 0x2E4935C Offset: 0x2E4935C VA: 0x2E4935C
	public UIButton get_AvatarSkillItemGuideButton() { }

	// RVA: 0x2E4E5E0 Offset: 0x2E4E5E0 VA: 0x2E4E5E0
	public UIWidget get_AvatarSkillItemBuyGuideWidget() { }

	// RVA: 0x2E4E678 Offset: 0x2E4E678 VA: 0x2E4E678
	public UIButton get_AvatarSkillItemBuyGuideButton() { }

	// RVA: 0x2E4E6E0 Offset: 0x2E4E6E0 VA: 0x2E4E6E0
	public bool IsGuideAvatar(uint avatarId) { }

	// RVA: 0x2E4E76C Offset: 0x2E4E76C VA: 0x2E4E76C
	private void OnPinHoverIn() { }

	// RVA: 0x2E4E7F0 Offset: 0x2E4E7F0 VA: 0x2E4E7F0
	private void OnPinHoverOut() { }

	// RVA: 0x2E4E874 Offset: 0x2E4E874 VA: 0x2E4E874
	private void OnNewCharacterGuide(uint data) { }

	// RVA: 0x2E4E134 Offset: 0x2E4E134 VA: 0x2E4E134
	private void CheckNewCharacterGuide() { }

	// RVA: 0x2E4E930 Offset: 0x2E4E930 VA: 0x2E4E930
	private void ShowNewCharacterVFX() { }

	// RVA: 0x2E4EAEC Offset: 0x2E4EAEC VA: 0x2E4EAEC
	private void SetNewCharacterIcon(bool isFemale) { }

	// RVA: 0x2E4EBB8 Offset: 0x2E4EBB8 VA: 0x2E4EBB8
	public void .ctor() { }

	// RVA: 0x2E4EC40 Offset: 0x2E4EC40 VA: 0x2E4EC40
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E4EC48 Offset: 0x2E4EC48 VA: 0x2E4EC48
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
