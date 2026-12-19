// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISeasonReplayOverviewHighlightController : UIBaseController // TypeDefIndex: 23426
{

	// Fields
	private UISeasonReplayOverviewHighlightView m_View; // 0xB0
	private UIModelSeasonReplay m_ModelReplay; // 0xB8
	private uint m_SeasonID; // 0xC0
	private bool m_IsBR; // 0xC4
	private RankingSeasonReplayEvent m_Data; // 0xC8
	private const string BRPeakRankIcon = "FF_UI_SeasonReplay_Medal_7_1";
	private const string CSPeakRankIcon = "FF_UI_SeasonReplay_Medal_CS";

	// Methods

	// RVA: 0x3F7F398 Offset: 0x3F7F398 VA: 0x3F7F398
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F7F444 Offset: 0x3F7F444 VA: 0x3F7F444 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F7D9E8 Offset: 0x3F7D9E8 VA: 0x3F7D9E8
	public void ShowHighlightDetail(RankingSeasonReplayEvent data, uint seasonID, bool isBR) { }

	// RVA: 0x3F7F63C Offset: 0x3F7F63C VA: 0x3F7F63C
	public void .ctor() { }

	// RVA: 0x3F7F6C4 Offset: 0x3F7F6C4 VA: 0x3F7F6C4
	public void <>iFixBaseProxy_OnUIInit() { }
}
