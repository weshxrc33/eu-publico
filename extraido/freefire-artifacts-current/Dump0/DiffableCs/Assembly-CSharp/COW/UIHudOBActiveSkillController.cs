// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudOBActiveSkillController : UIBaseController // TypeDefIndex: 21721
{

	// Fields
	private UIHudOBActiveSkillView m_View; // 0xB0
	private bool m_IsActiveSkill; // 0xB8
	private GJGHHDOCGBM m_Skill; // 0xC0
	private Player m_Player; // 0xC8

	// Methods

	// RVA: 0x37303A4 Offset: 0x37303A4 VA: 0x37303A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3730450 Offset: 0x3730450 VA: 0x3730450 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3730794 Offset: 0x3730794 VA: 0x3730794 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3730820 Offset: 0x3730820 VA: 0x3730820
	public void SetViewData(GJGHHDOCGBM skill) { }

	// RVA: 0x3730B88 Offset: 0x3730B88 VA: 0x3730B88
	public void SetPlayerData(Player player) { }

	// RVA: 0x3730BF8 Offset: 0x3730BF8 VA: 0x3730BF8
	public void SetStaticData(AvatarSkillData data) { }

	// RVA: 0x3730908 Offset: 0x3730908 VA: 0x3730908
	private void RefreshView() { }

	// RVA: 0x3730E10 Offset: 0x3730E10 VA: 0x3730E10
	protected void Update() { }

	// RVA: 0x3731214 Offset: 0x3731214 VA: 0x3731214
	private void OnUpdateSkillIcon(uint id_) { }

	// RVA: 0x37313AC Offset: 0x37313AC VA: 0x37313AC
	private void UpdateIcon() { }

	// RVA: 0x3731518 Offset: 0x3731518 VA: 0x3731518
	private void OnClick() { }

	// RVA: 0x37315DC Offset: 0x37315DC VA: 0x37315DC
	public void .ctor() { }

	// RVA: 0x3731664 Offset: 0x3731664 VA: 0x3731664
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x373166C Offset: 0x373166C VA: 0x373166C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
