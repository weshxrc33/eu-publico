// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChatMessageItemNewGroupInviteController : UIBaseController // TypeDefIndex: 19981
{

	// Fields
	private UIChatMessageItemNewGroupInviteView m_View; // 0xB0
	private const string BRRANK_BG = "UI_Chat_Rank_bg";
	private const string CSRANK_BG = "UI_Chat_Rank_CS_bg";
	private const string CLANWAR_BG = "UI_Chat_ClanWar_bg";
	private const string NORMAL_BG = "UI_Chat_Normal_bg";
	private const string HCRANK_BG = "UI_Chat_Rank_HC_bg";
	private const string CSPEAK_BG = "UI_Chat_CSPeakTournament_bg";
	private UIBRRankIconController m_MaxBRRankIconController; // 0xB8
	private UIBRRankIconController m_MinBRRankIconController; // 0xC0
	private UICSPeakTournamentRankIconController m_MinCSPeakRankIconController; // 0xC8
	private UICSPeakTournamentRankIconController m_MaxCSPeakRankIconController; // 0xD0

	// Methods

	// RVA: 0x2E8D418 Offset: 0x2E8D418 VA: 0x2E8D418
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E8D4C4 Offset: 0x2E8D4C4 VA: 0x2E8D4C4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E8D660 Offset: 0x2E8D660 VA: 0x2E8D660
	public void SetUIData(MessageInfo info, bool hasLuckyBuffInRecruit, bool hasMapBonusBuff = false) { }

	// RVA: 0x2E8E8A8 Offset: 0x2E8E8A8 VA: 0x2E8E8A8
	public void .ctor() { }

	// RVA: 0x2E8E930 Offset: 0x2E8E930 VA: 0x2E8E930
	public void <>iFixBaseProxy_OnUIInit() { }
}
