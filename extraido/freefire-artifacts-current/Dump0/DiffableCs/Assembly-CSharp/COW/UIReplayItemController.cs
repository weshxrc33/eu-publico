// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIReplayItemController : UIEasyListItemController // TypeDefIndex: 23267
{

	// Fields
	private UIReplayListItemView m_View; // 0xC8
	private MobileReplayInfo m_RecordData; // 0xD0
	private UIModelReplay m_Model; // 0xD8
	private const string COLOR_YELLOW = "ffba00";
	private const string COLOR_WHITE = "ffffff";
	private const string COLOR_GRAY = "bababa";
	private const int YELLOW_RANK = 3;
	private const string POSITIVE_DELTA_COLOR = "4cd5ad";
	private const string NEGATIVE_DELTA_COLOR = "ff0032";
	private List<MacthAchievementItem> mlistMacthAchievementItems; // 0xE0
	private bool m_IsShowDebugToggle; // 0xE8
	private bool m_IsDebugSelected; // 0xE9

	// Methods

	// RVA: 0x3ED7D44 Offset: 0x3ED7D44 VA: 0x3ED7D44 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3ED81BC Offset: 0x3ED81BC VA: 0x3ED81BC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3ED8380 Offset: 0x3ED8380 VA: 0x3ED8380
	public static ResourceID GetResourceID() { }

	// RVA: 0x3ED842C Offset: 0x3ED842C VA: 0x3ED842C
	private void UpdateResultColumn() { }

	// RVA: 0x3ED8924 Offset: 0x3ED8924 VA: 0x3ED8924
	private void ShowMvp() { }

	// RVA: 0x3ED8C4C Offset: 0x3ED8C4C VA: 0x3ED8C4C
	private ulong GetMvpPlayerAccount(List<TeammateStats> players, uint mode) { }

	// RVA: 0x3ED901C Offset: 0x3ED901C VA: 0x3ED901C
	private void UpdateModeColumn() { }

	// RVA: 0x3ED9430 Offset: 0x3ED9430 VA: 0x3ED9430
	private void UpdateKillsColumn() { }

	// RVA: 0x3ED95C8 Offset: 0x3ED95C8 VA: 0x3ED95C8
	private void UpdateTimeColumn() { }

	// RVA: 0x3ED9718 Offset: 0x3ED9718 VA: 0x3ED9718 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3EDA464 Offset: 0x3EDA464 VA: 0x3EDA464
	private void HideGameAdminResult() { }

	// RVA: 0x3EDA770 Offset: 0x3EDA770 VA: 0x3EDA770
	private void OnPlayClick() { }

	// RVA: 0x3EDA8D8 Offset: 0x3EDA8D8 VA: 0x3EDA8D8
	private void OnDelClick() { }

	// RVA: 0x3EDAB7C Offset: 0x3EDAB7C VA: 0x3EDAB7C
	private void OnSaveClick() { }

	// RVA: 0x3EDADD8 Offset: 0x3EDADD8 VA: 0x3EDADD8 Slot: 57
	public override void OnItemBtnClick() { }

	// RVA: 0x3ED9A5C Offset: 0x3ED9A5C VA: 0x3ED9A5C
	protected void RefershMatchAchievementIcon() { }

	// RVA: 0x3EDAEF4 Offset: 0x3EDAEF4 VA: 0x3EDAEF4
	private void OnDebugUploadToggle() { }

	// RVA: 0x3EDA560 Offset: 0x3EDA560 VA: 0x3EDA560
	private void InitDebugUploadState(int index) { }

	// RVA: 0x3EDB13C Offset: 0x3EDB13C VA: 0x3EDB13C
	public void RefreshDebugUploadState() { }

	// RVA: 0x3EDB07C Offset: 0x3EDB07C VA: 0x3EDB07C
	private void RefreshDebugUploadView() { }

	// RVA: 0x3EDB34C Offset: 0x3EDB34C VA: 0x3EDB34C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3EDB3D8 Offset: 0x3EDB3D8 VA: 0x3EDB3D8
	private bool <ShowMvp>b__14_0(MatchRecordPersonal v) { }

	[CompilerGenerated]
	// RVA: 0x3EDB408 Offset: 0x3EDB408 VA: 0x3EDB408
	private void <OnDelClick>b__22_0() { }

	// RVA: 0x3EDB624 Offset: 0x3EDB624 VA: 0x3EDB624
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3EDB62C Offset: 0x3EDB62C VA: 0x3EDB62C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3EDB634 Offset: 0x3EDB634 VA: 0x3EDB634
	public void <>iFixBaseProxy_OnItemBtnClick() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23266
{

	// Fields
	public static readonly UIReplayItemController.<>c <>9; // 0x0
	public static Comparison<TeammateStats> <>9__15_0; // 0x8
	public static Comparison<TeammateStats> <>9__15_1; // 0x10
	public static Comparison<TeammateStats> <>9__15_2; // 0x18
	public static Comparison<MacthAchievementItem.ReplayFeedbackItemData> <>9__25_0; // 0x20

	// Methods

	// RVA: 0x3EDB63C Offset: 0x3EDB63C VA: 0x3EDB63C
	private static void .cctor() { }

	// RVA: 0x3EDB6A0 Offset: 0x3EDB6A0 VA: 0x3EDB6A0
	public void .ctor() { }

	// RVA: 0x3EDB6A8 Offset: 0x3EDB6A8 VA: 0x3EDB6A8
	internal int <GetMvpPlayerAccount>b__15_0(TeammateStats player1, TeammateStats player2) { }

	// RVA: 0x3EDB714 Offset: 0x3EDB714 VA: 0x3EDB714
	internal int <GetMvpPlayerAccount>b__15_1(TeammateStats player1, TeammateStats player2) { }

	// RVA: 0x3EDB75C Offset: 0x3EDB75C VA: 0x3EDB75C
	internal int <GetMvpPlayerAccount>b__15_2(TeammateStats player1, TeammateStats player2) { }

	// RVA: 0x3EDB7D4 Offset: 0x3EDB7D4 VA: 0x3EDB7D4
	internal int <RefershMatchAchievementIcon>b__25_0(MacthAchievementItem.ReplayFeedbackItemData a, MacthAchievementItem.ReplayFeedbackItemData b) { }
}
