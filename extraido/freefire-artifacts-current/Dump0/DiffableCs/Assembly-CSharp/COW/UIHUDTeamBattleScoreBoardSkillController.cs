// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDTeamBattleScoreBoardSkillController : UIBaseController // TypeDefIndex: 18997
{

	// Fields
	protected TeamScoreBoardSkillView m_View; // 0xB0
	private bool m_IsActiveSkill; // 0xB8
	private GJGHHDOCGBM m_Skill; // 0xC0
	private bool m_NeedUpdate; // 0xC8
	private Player m_Player; // 0xD0
	private bool m_IsPresetPickHide; // 0xD8
	private AvatarSkillData m_SamoActiveSkillData; // 0xE0

	// Methods

	// RVA: 0x29C6588 Offset: 0x29C6588 VA: 0x29C6588
	public static ResourceID GetResourceID() { }

	// RVA: 0x29C6634 Offset: 0x29C6634 VA: 0x29C6634
	public static bool KillCamDontDestroy() { }

	// RVA: 0x29C6680 Offset: 0x29C6680 VA: 0x29C6680 Slot: 11
	public override bool KillCamRecyleDontDestroy() { }

	// RVA: 0x29C66E0 Offset: 0x29C66E0 VA: 0x29C66E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29C685C Offset: 0x29C685C VA: 0x29C685C Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x29C6A4C Offset: 0x29C6A4C VA: 0x29C6A4C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x29C6AE8 Offset: 0x29C6AE8 VA: 0x29C6AE8
	public void SetPresetPickHideView(bool isPresetPickSkill) { }

	// RVA: 0x29C6B8C Offset: 0x29C6B8C VA: 0x29C6B8C
	public void SetViewData(GJGHHDOCGBM skill, bool needUpdate = false) { }

	// RVA: 0x29C6EA0 Offset: 0x29C6EA0 VA: 0x29C6EA0
	public void SetPlayerData(Player player) { }

	// RVA: 0x29C6F08 Offset: 0x29C6F08 VA: 0x29C6F08
	public void SetStaticData(AvatarSkillData data) { }

	// RVA: 0x29C6C7C Offset: 0x29C6C7C VA: 0x29C6C7C
	private void RefreshView() { }

	// RVA: 0x29C70C0 Offset: 0x29C70C0 VA: 0x29C70C0
	private void OnSkillBtnPress(GameObject go) { }

	// RVA: 0x29C73A8 Offset: 0x29C73A8 VA: 0x29C73A8
	private void OnEmptyBtnClick() { }

	// RVA: 0x29C759C Offset: 0x29C759C VA: 0x29C759C
	protected void Update() { }

	// RVA: 0x29C7948 Offset: 0x29C7948 VA: 0x29C7948
	private void OnUpdateSkillIcon(uint id_) { }

	// RVA: 0x29C7A68 Offset: 0x29C7A68 VA: 0x29C7A68
	public void .ctor() { }

	// RVA: 0x29C7AF0 Offset: 0x29C7AF0 VA: 0x29C7AF0
	public bool <>iFixBaseProxy_KillCamRecyleDontDestroy() { }

	// RVA: 0x29C7AF8 Offset: 0x29C7AF8 VA: 0x29C7AF8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x29C7B00 Offset: 0x29C7B00 VA: 0x29C7B00
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x29C7B08 Offset: 0x29C7B08 VA: 0x29C7B08
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
