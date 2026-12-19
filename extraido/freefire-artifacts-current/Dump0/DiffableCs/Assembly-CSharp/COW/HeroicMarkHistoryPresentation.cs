// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class HeroicMarkHistoryPresentation // TypeDefIndex: 21044
{

	// Fields
	private readonly UIHeroicMarkHistoryWndView m_View; // 0x10
	private readonly Func<Transform, UIHeroicMarkHistorySeasonCardController> m_CreateSeason; // 0x18
	private readonly UILabel[] m_RuleLabels; // 0x20
	private readonly UIHeroicMarkHistoryItemCtrl[] m_RuleIcons; // 0x28
	private readonly List<UIHeroicMarkHistorySeasonCardController> m_Seasons; // 0x30

	// Methods

	// RVA: 0x339EA04 Offset: 0x339EA04 VA: 0x339EA04
	public void .ctor(UIHeroicMarkHistoryWndView view, Func<Transform, UIHeroicMarkHistorySeasonCardController> createSeason) { }

	// RVA: 0x33A0328 Offset: 0x33A0328 VA: 0x33A0328
	public void Dispose() { }

	// RVA: 0x339F140 Offset: 0x339F140 VA: 0x339F140
	public void SetLoading(bool isBR) { }

	// RVA: 0x339F23C Offset: 0x339F23C VA: 0x339F23C
	public void SetData(IList<HeroicMarkHistoryEntry> seasons, bool isBR) { }

	// RVA: 0x33A0624 Offset: 0x33A0624 VA: 0x33A0624
	private UIHeroicMarkHistorySeasonCardController EnsureSeason(int index) { }
}
