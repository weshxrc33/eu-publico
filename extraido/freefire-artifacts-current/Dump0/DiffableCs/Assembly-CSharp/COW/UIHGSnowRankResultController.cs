// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHGSnowRankResultController : UIBaseController // TypeDefIndex: 17056
{

	// Fields
	private int m_CurIndex; // 0xAC
	private List<PVELeaderboardPositionInfo> m_RankData; // 0xB0
	private UIHGSnowRankResultView m_View; // 0xB8
	private const int MAX_AWARD_ITEMS_COUNT = 3;
	private List<UIStandardItemMiniController> m_AwardItemCtrlList; // 0xC0

	// Methods

	// RVA: 0x206E940 Offset: 0x206E940 VA: 0x206E940
	public static ResourceID GetResourceID() { }

	// RVA: 0x206E9EC Offset: 0x206E9EC VA: 0x206E9EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2069E60 Offset: 0x2069E60 VA: 0x2069E60
	public void SetViewData(List<PVELeaderboardPositionInfo> rankInfoList) { }

	// RVA: 0x206EC20 Offset: 0x206EC20 VA: 0x206EC20
	private void ShowCurRankResult() { }

	// RVA: 0x206F318 Offset: 0x206F318 VA: 0x206F318
	private void OnBtnConfirmClick() { }

	// RVA: 0x206F384 Offset: 0x206F384 VA: 0x206F384
	public void .ctor() { }

	// RVA: 0x206F43C Offset: 0x206F43C VA: 0x206F43C
	public void <>iFixBaseProxy_OnUIInit() { }
}
