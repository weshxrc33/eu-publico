// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHeroicMarkItemCtrl : MonoBehaviour // TypeDefIndex: 21045
{

	// Fields
	public UILabel IconLabel; // 0x20
	public UISprite IconBg; // 0x28
	public UISprite SIcon; // 0x30
	public UILabel Desc; // 0x38
	public GameObject DefaultLabel; // 0x40
	public GameObject VfxContainer; // 0x48
	private GameObject m_CacheEffGo; // 0x50
	public GameObject HeroicMarkIconContainer; // 0x58
	public GameObject PeakTournamentContainer; // 0x60
	public UICSPeakTournamentRankIconController CSPeakTournamentRankIconCtrl; // 0x68

	// Methods

	// RVA: 0x33A0888 Offset: 0x33A0888 VA: 0x33A0888
	public void SetData(uint season, ResourceID iconBgRes, ResourceID vfxRes, ResourceID sIconRes, bool isDefault, EHeroicMarkRankType rankType, HeroicMarkData conf, bool isBR = true) { }

	// RVA: 0x33A0CE8 Offset: 0x33A0CE8 VA: 0x33A0CE8
	public void ClearEffect() { }

	// RVA: 0x33A0DF0 Offset: 0x33A0DF0 VA: 0x33A0DF0
	public void SetCSPeakTournamentData(PlayerCSPeakStatsHistory historyInfo, bool isDefault) { }

	// RVA: 0x33A0F98 Offset: 0x33A0F98 VA: 0x33A0F98
	public void .ctor() { }
}
