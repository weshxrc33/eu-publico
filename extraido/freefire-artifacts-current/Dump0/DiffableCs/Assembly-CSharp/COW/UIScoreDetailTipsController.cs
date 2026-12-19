// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIScoreDetailTipsController : UIPopupWindowController // TypeDefIndex: 23402
{

	// Fields
	private readonly float UpPop_Offset_Y; // 0xF0
	private const string STREAK_LABEL_GOLD = "T_52_TSY_GOLD_MEDAL_STREAK";
	private const string STREAK_LABEL_SILVER = "T_52_TSY_SILVER_MEDAL_STREAK";
	private const string STEAK_TIMES_LABEL = "T_52_TSY_MEDAL_STREAK_COUNT";
	private UIScoreDetailTipsView m_View; // 0xF8
	private uint m_ItemCount; // 0x100
	private int m_StreakContainerHeight; // 0x104

	// Methods

	// RVA: 0x3F609F8 Offset: 0x3F609F8 VA: 0x3F609F8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F60AA4 Offset: 0x3F60AA4 VA: 0x3F60AA4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F60D88 Offset: 0x3F60D88 VA: 0x3F60D88
	public void SetContentPos(Vector3 target) { }

	[IDTag(1)]
	// RVA: 0x3F60FD4 Offset: 0x3F60FD4 VA: 0x3F60FD4
	public void SetData(ModeStatsScoreUpdateNtf scoreData) { }

	// RVA: 0x3F61988 Offset: 0x3F61988 VA: 0x3F61988
	private string GetPointNameByScoreKey(EModeStats.ScoreKey scoreKey) { }

	[IDTag(0)]
	// RVA: 0x3F61D14 Offset: 0x3F61D14 VA: 0x3F61D14
	public void SetData(MatchIncome income, uint rank) { }

	// RVA: 0x3F62FA4 Offset: 0x3F62FA4 VA: 0x3F62FA4
	public void SetDataByCSPeak(MatchIncome income) { }

	// RVA: 0x3F612F4 Offset: 0x3F612F4 VA: 0x3F612F4
	private void RefreshStreakMedal(MatchIncome income) { }

	// RVA: 0x3F61B08 Offset: 0x3F61B08 VA: 0x3F61B08
	private void AddScoreItem(string name, string value) { }

	// RVA: 0x3F63424 Offset: 0x3F63424 VA: 0x3F63424
	public void .ctor() { }

	// RVA: 0x3F63434 Offset: 0x3F63434 VA: 0x3F63434
	public void <>iFixBaseProxy_OnUIInit() { }
}
