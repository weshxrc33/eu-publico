// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileNormalMatchResultItemController : UIHudMatchResultItemBaseController // TypeDefIndex: 23124
{

	// Fields
	protected UIProfileNormalMatchResultItemView m_View; // 0x2A0
	private ulong m_PlayerId; // 0x2A8
	private string m_Region; // 0x2B0
	private TeammateStats m_PlayerStats; // 0x2B8
	private Color BarlColor; // 0x2C0
	private Color Bar2Color; // 0x2D0
	private Color Bar3Color; // 0x2E0
	private Color Bar4Color; // 0x2F0
	private Color Bar5Color; // 0x300

	// Methods

	// RVA: 0x3E22CF0 Offset: 0x3E22CF0 VA: 0x3E22CF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E22D9C Offset: 0x3E22D9C VA: 0x3E22D9C
	public void SetMatchInfo(MatchStats mMatchStats) { }

	// RVA: 0x3E22F94 Offset: 0x3E22F94 VA: 0x3E22F94 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E23388 Offset: 0x3E23388 VA: 0x3E23388 Slot: 86
	protected override void OnClickAddFriendBtn() { }

	// RVA: 0x3E234A4 Offset: 0x3E234A4 VA: 0x3E234A4 Slot: 78
	protected override void OnSetPlayerData(TeammateStats data, bool single) { }

	// RVA: 0x3E23994 Offset: 0x3E23994 VA: 0x3E23994 Slot: 81
	public override void OnChangePageType(EMatchResultPageType pageType) { }

	// RVA: 0x3E23BA0 Offset: 0x3E23BA0 VA: 0x3E23BA0 Slot: 76
	protected override void OnClickShowAvatarAttribute() { }

	// RVA: 0x3E23650 Offset: 0x3E23650 VA: 0x3E23650
	private void UpdatePlayerData(TeammateStats player) { }

	// RVA: 0x3E23D24 Offset: 0x3E23D24 VA: 0x3E23D24
	private void OnBtnHeadClick() { }

	// RVA: 0x3E23EEC Offset: 0x3E23EEC VA: 0x3E23EEC
	private void OnPlatformHeadpicGetted() { }

	// RVA: 0x3E2406C Offset: 0x3E2406C VA: 0x3E2406C
	public void .ctor() { }

	// RVA: 0x3E2410C Offset: 0x3E2410C VA: 0x3E2410C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E24114 Offset: 0x3E24114 VA: 0x3E24114
	public void <>iFixBaseProxy_OnSetPlayerData(TeammateStats P0, bool P1) { }

	// RVA: 0x3E2411C Offset: 0x3E2411C VA: 0x3E2411C
	public void <>iFixBaseProxy_OnClickAddFriendBtn() { }

	// RVA: 0x3E24124 Offset: 0x3E24124 VA: 0x3E24124
	public void <>iFixBaseProxy_OnChangePageType(EMatchResultPageType P0) { }

	// RVA: 0x3E2412C Offset: 0x3E2412C VA: 0x3E2412C
	public void <>iFixBaseProxy_OnClickShowAvatarAttribute() { }
}
