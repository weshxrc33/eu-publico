// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIAchievementCommonController : UIBaseController // TypeDefIndex: 14713
{

	// Fields
	private UIAchievementCommonView m_View; // 0xB0
	private AchievementProfileItemData m_Data; // 0xB8
	private uint m_AchievementId; // 0xC0
	private UIModelAchievement m_Model; // 0xC8
	private EAchievementBtnState m_State; // 0xD0

	// Properties
	public EAchievementBtnState State { get; set; }

	// Methods

	// RVA: 0x16E2498 Offset: 0x16E2498 VA: 0x16E2498
	public EAchievementBtnState get_State() { }

	// RVA: 0x16E24F0 Offset: 0x16E24F0 VA: 0x16E24F0
	public void set_State(EAchievementBtnState value) { }

	// RVA: 0x16E2550 Offset: 0x16E2550 VA: 0x16E2550
	public static ResourceID GetResourceID() { }

	// RVA: 0x16E25F4 Offset: 0x16E25F4 VA: 0x16E25F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x16E28BC Offset: 0x16E28BC VA: 0x16E28BC
	public void SetViewData(AchievementProfileItemData info) { }

	// RVA: 0x16E2B6C Offset: 0x16E2B6C VA: 0x16E2B6C
	public void UnSelectItem() { }

	// RVA: 0x16E2C40 Offset: 0x16E2C40 VA: 0x16E2C40
	public UIButton GetButton() { }

	// RVA: 0x16E2CA0 Offset: 0x16E2CA0 VA: 0x16E2CA0
	private void OnButtonClick() { }

	// RVA: 0x16E2D34 Offset: 0x16E2D34 VA: 0x16E2D34
	private void OnButtonHit() { }

	// RVA: 0x16E2EF8 Offset: 0x16E2EF8 VA: 0x16E2EF8
	private void OnTipClick() { }

	// RVA: 0x16E3234 Offset: 0x16E3234 VA: 0x16E3234
	public void InitViewInProfileCustom() { }

	// RVA: 0x16E3340 Offset: 0x16E3340 VA: 0x16E3340
	public void SetViewDataInProfileCustom(AchievementProfileItemData data, bool showButton) { }

	// RVA: 0x16E3514 Offset: 0x16E3514 VA: 0x16E3514
	public void .ctor() { }

	// RVA: 0x16E35AC Offset: 0x16E35AC VA: 0x16E35AC
	public void <>iFixBaseProxy_OnUIInit() { }
}
