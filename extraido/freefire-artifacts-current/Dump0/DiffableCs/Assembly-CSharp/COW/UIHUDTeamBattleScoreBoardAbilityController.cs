// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDTeamBattleScoreBoardAbilityController : UIBaseController // TypeDefIndex: 18991
{

	// Fields
	protected TeamScoreBoardAbilityView m_View; // 0xB0
	private CHJDJHMPOJG m_AbilityItem; // 0xB8
	private bool m_NeedUpdate; // 0xC0
	private Player m_Player; // 0xC8
	private string m_ActiveBGStr; // 0xD0
	private string m_DeactiveBGStr; // 0xD8
	private string m_DefaultDesc; // 0xE0

	// Methods

	// RVA: 0x29B9FEC Offset: 0x29B9FEC VA: 0x29B9FEC
	public static ResourceID GetResourceID() { }

	// RVA: 0x29BA098 Offset: 0x29BA098 VA: 0x29BA098
	public static bool KillCamDontDestroy() { }

	// RVA: 0x29BA0E4 Offset: 0x29BA0E4 VA: 0x29BA0E4 Slot: 11
	public override bool KillCamRecyleDontDestroy() { }

	// RVA: 0x29BA144 Offset: 0x29BA144 VA: 0x29BA144 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29BA350 Offset: 0x29BA350 VA: 0x29BA350 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x29BA640 Offset: 0x29BA640 VA: 0x29BA640 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x29BA2F4 Offset: 0x29BA2F4 VA: 0x29BA2F4
	private void RecordDefaultSkinInfo() { }

	// RVA: 0x29BA4C8 Offset: 0x29BA4C8 VA: 0x29BA4C8
	private void SetSkin(bool resetToDefault = false) { }

	// RVA: 0x29BA6D4 Offset: 0x29BA6D4 VA: 0x29BA6D4
	public void RefreshSkin() { }

	// RVA: 0x29BA8C8 Offset: 0x29BA8C8 VA: 0x29BA8C8
	public void SetViewData(CHJDJHMPOJG item, bool needUpdate = false) { }

	// RVA: 0x29BA950 Offset: 0x29BA950 VA: 0x29BA950
	public void SetPlayerData(Player player) { }

	// RVA: 0x29BA794 Offset: 0x29BA794 VA: 0x29BA794
	private void RefreshView() { }

	// RVA: 0x29BA9B8 Offset: 0x29BA9B8 VA: 0x29BA9B8
	public void SetDefaultState(ResourceID resId, string desc) { }

	// RVA: 0x29BAAD8 Offset: 0x29BAAD8 VA: 0x29BAAD8
	private void OnSkillBtnPress(GameObject go) { }

	// RVA: 0x29BADF8 Offset: 0x29BADF8 VA: 0x29BADF8
	private AvatarSkillData GetPowerUpSkillData(CHJDJHMPOJG itemData) { }

	// RVA: 0x29BAEF0 Offset: 0x29BAEF0 VA: 0x29BAEF0
	protected void Update() { }

	// RVA: 0x29BAF4C Offset: 0x29BAF4C VA: 0x29BAF4C
	public void .ctor() { }

	// RVA: 0x29BB02C Offset: 0x29BB02C VA: 0x29BB02C
	public bool <>iFixBaseProxy_KillCamRecyleDontDestroy() { }

	// RVA: 0x29BB034 Offset: 0x29BB034 VA: 0x29BB034
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x29BB03C Offset: 0x29BB03C VA: 0x29BB03C
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x29BB044 Offset: 0x29BB044 VA: 0x29BB044
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
