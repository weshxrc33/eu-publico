// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILobbyV2TeamInfoIconController : UIBaseController // TypeDefIndex: 17588
{

	// Fields
	private const string BRTeamMapBouns = "T_40_R_MAP_BONUS_BR";
	private const string CSTeamMapBouns = "T_40_R_MAP_BONUS_CS";
	private const string TeamMapLack = "T_40_R_MAP_BONUS_TEAM_UNACTIVATED";
	private const string MemberMapLack = "T_40_R_MAP_BONUS_UNACTIVATED";
	private const string RankLimited = "T_43_TSY_RANK_LIMIT_ICON_TIPS";
	private const string TeamSocialBuf = "T_36_YY_SOCIALBUFF_DES";
	private const string MemberSocialBuf = "T_40_R_SOCIAL_BUFF";
	private const string SlayDragonBuff = "T_44_ZD_SYS_HALL_POP";
	private UILobbyV2TeamInfoIconView m_View; // 0xB0
	private ELobbyV2TeamInfoIconType m_Type; // 0xB8
	private bool m_IsTeam; // 0xBC
	private Action m_OnClick; // 0xC0
	private string m_TipsKey; // 0xC8
	private string m_DestIcon; // 0xD0

	// Methods

	// RVA: 0x2368910 Offset: 0x2368910 VA: 0x2368910
	public static ResourceID GetResourceID() { }

	// RVA: 0x23689BC Offset: 0x23689BC VA: 0x23689BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2368BF0 Offset: 0x2368BF0 VA: 0x2368BF0
	public void SetViewData(ELobbyV2TeamInfoIconType iconType, bool isTeam) { }

	// RVA: 0x2369098 Offset: 0x2369098 VA: 0x2369098
	private void OnButtonClick() { }

	// RVA: 0x2369224 Offset: 0x2369224 VA: 0x2369224
	private void OnStandardClick() { }

	// RVA: 0x2369368 Offset: 0x2369368 VA: 0x2369368
	private void OnTeamGameBufClick() { }

	// RVA: 0x23695CC Offset: 0x23695CC VA: 0x23695CC
	private void OnMapLackClick() { }

	// RVA: 0x23697C8 Offset: 0x23697C8 VA: 0x23697C8
	public void .ctor() { }

	// RVA: 0x2369870 Offset: 0x2369870 VA: 0x2369870
	public void <>iFixBaseProxy_OnUIInit() { }
}
