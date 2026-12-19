// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHistoryRecordItemController : UIEasyListItemController // TypeDefIndex: 21063
{

	// Fields
	private float StreakRatingAutoScrollTime; // 0xC8
	private UIHistoryRecordItemView m_View; // 0xD0
	private MatchRecordPersonal m_RecordData; // 0xD8
	private MobileReplayInfo m_ReplayData; // 0xE0
	private UIModelMatch m_ModelMatch; // 0xE8
	private UIModelAdminAbuse m_ModelAdminAbuse; // 0xF0
	private UICenterOnChild m_StreakRatingCenter; // 0xF8
	private UIPanel m_StreakRatingPanel; // 0x100
	private List<Transform> m_StreakRatingItems; // 0x108
	private uint m_StreakRatingAutoScrollDelayCallID; // 0x110
	private int m_LastStreakRatingIndex; // 0x114
	private const string FIRST_STRING = "TXT_OB5_HISTORY_NO1";
	private const string TOP3_STRING = "TXT_OB5_HISTORY_TOP3";
	private const string TOP5_STRING = "TXT_OB5_HISTORY_TOP5";
	private const string TOP10_STRING = "TXT_OB5_HISTORY_TOP10";
	private const string Win_String = "T_26_YP_HISTORY_WIN";
	private const string Lose_string = "T_26_YP_HISTORY_LOSE";
	private const string Draw_String = "T_32_M_WS_PEACE";
	private const uint FIRST_COLOR = 268483327;
	private const uint HIGHRANK_COLOR = 521165622;
	public const string POSITIVE_DELTA_COLOR = "[62ffe3]";
	public const string NEGATIVE_DELTA_COLOR = "[ff2a00]";
	private Color colorbg1; // 0x118
	private Color colorbg2; // 0x128

	// Methods

	// RVA: 0x33A8954 Offset: 0x33A8954 VA: 0x33A8954 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33A8E50 Offset: 0x33A8E50 VA: 0x33A8E50 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x33A8F78 Offset: 0x33A8F78 VA: 0x33A8F78
	public static ResourceID GetResourceID() { }

	// RVA: 0x33A9024 Offset: 0x33A9024 VA: 0x33A9024
	private void OnBRScoreDetailBtnClick() { }

	// RVA: 0x33A9298 Offset: 0x33A9298 VA: 0x33A9298
	private bool IsMatchInfo4v4(MatchRecordPersonal data) { }

	// RVA: 0x33A930C Offset: 0x33A930C VA: 0x33A930C
	private ulong GetMvpPlayerAccount(List<TeammateStats> players, uint mode, List<TeammateStats> opponents) { }

	// RVA: 0x33A969C Offset: 0x33A969C VA: 0x33A969C
	private void ShowMvp(bool isGiveUp) { }

	// RVA: 0x33A9A70 Offset: 0x33A9A70 VA: 0x33A9A70
	private void RefreshRating() { }

	// RVA: 0x33A9F38 Offset: 0x33A9F38 VA: 0x33A9F38
	private void RefreshStreakRatingContainer() { }

	// RVA: 0x33AA104 Offset: 0x33AA104 VA: 0x33AA104
	private void RefreshStreakRatingScroll() { }

	// RVA: 0x33AA5F0 Offset: 0x33AA5F0 VA: 0x33AA5F0
	private void OnAutoScrollStreakRatingItem() { }

	// RVA: 0x33A8EBC Offset: 0x33A8EBC VA: 0x33A8EBC
	private void CancelStreakRatingAutoScroll() { }

	// RVA: 0x33A9DBC Offset: 0x33A9DBC VA: 0x33A9DBC
	private bool TryGetRatingInfo(MatchRecordPersonal data, out float ratingNum, out ERanking.RankingMedalType medalType) { }

	// RVA: 0x33AA724 Offset: 0x33AA724 VA: 0x33AA724
	private ERanking.RankingMedalType GetRatingMedalTypeByValue(float ratingNum) { }

	// RVA: 0x33AA060 Offset: 0x33AA060 VA: 0x33AA060
	private static uint GetMedalStreakCount(MatchRecordPersonal data, ERanking.RankingMedalType medalType) { }

	// RVA: 0x33AA7C0 Offset: 0x33AA7C0 VA: 0x33AA7C0
	private void UpdateDelta(MatchRecordPersonal data) { }

	// RVA: 0x33AAD7C Offset: 0x33AAD7C VA: 0x33AAD7C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x33AD024 Offset: 0x33AD024 VA: 0x33AD024
	private void HideGameMasterOwnResult() { }

	// RVA: 0x33ACD40 Offset: 0x33ACD40 VA: 0x33ACD40
	private void RefreshStreak() { }

	// RVA: 0x33ACB20 Offset: 0x33ACB20 VA: 0x33ACB20
	private void SetGroupHeadCount(uint groupMode) { }

	// RVA: 0x33ACC60 Offset: 0x33ACC60 VA: 0x33ACC60
	private void RefreshReplayBtn() { }

	// RVA: 0x33AD158 Offset: 0x33AD158 VA: 0x33AD158
	private void OnPlayClick() { }

	// RVA: 0x33AD2F4 Offset: 0x33AD2F4 VA: 0x33AD2F4
	private void OnSaveClick() { }

	// RVA: 0x33AD484 Offset: 0x33AD484 VA: 0x33AD484 Slot: 57
	public override void OnItemBtnClick() { }

	// RVA: 0x33AD594 Offset: 0x33AD594 VA: 0x33AD594 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x33AD614 Offset: 0x33AD614 VA: 0x33AD614 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x33AD694 Offset: 0x33AD694 VA: 0x33AD694
	public void .ctor() { }

	// RVA: 0x33AD74C Offset: 0x33AD74C VA: 0x33AD74C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33AD754 Offset: 0x33AD754 VA: 0x33AD754
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x33AD75C Offset: 0x33AD75C VA: 0x33AD75C
	public void <>iFixBaseProxy_OnItemBtnClick() { }

	// RVA: 0x33AD764 Offset: 0x33AD764 VA: 0x33AD764
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x33AD76C Offset: 0x33AD76C VA: 0x33AD76C
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
