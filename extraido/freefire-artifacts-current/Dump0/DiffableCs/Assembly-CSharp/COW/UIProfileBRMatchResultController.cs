// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIProfileBRMatchResultController : UIProfileBaseMatchResultController // TypeDefIndex: 23074
{

	// Fields
	protected UIProfileBRMatchResultView m_View; // 0x108
	private List<UIProfileNormalMatchResultItemController> m_ItemCtrlList; // 0x110
	private Dictionary<ulong, ExtraPlayerDataForMatchResult> m_PlayerMatchResultDataMap; // 0x118
	private MatchStats m_MatchStats; // 0x120
	protected ulong m_MatchID; // 0x128
	private bool m_SHowFastGift; // 0x130
	private CandidateReporteeData m_DefaultReportee; // 0x138
	private List<CandidateReporteeData> m_ReporteeList; // 0x140
	private UIHudAvatarAttributeBoxController m_AttributeBox; // 0x148

	// Properties
	protected List<UIProfileNormalMatchResultItemController> ItemCtrlList { get; }
	protected Dictionary<ulong, ExtraPlayerDataForMatchResult> PlayerMatchResultDataMap { get; }

	// Methods

	// RVA: 0x3DF4748 Offset: 0x3DF4748 VA: 0x3DF4748
	protected List<UIProfileNormalMatchResultItemController> get_ItemCtrlList() { }

	// RVA: 0x3DF481C Offset: 0x3DF481C VA: 0x3DF481C
	protected Dictionary<ulong, ExtraPlayerDataForMatchResult> get_PlayerMatchResultDataMap() { }

	// RVA: 0x3DF48F0 Offset: 0x3DF48F0 VA: 0x3DF48F0 Slot: 82
	protected virtual int[] GetInfoTypes(int type) { }

	// RVA: 0x3DF49E8 Offset: 0x3DF49E8 VA: 0x3DF49E8 Slot: 79
	protected override int[] GetInfoTypesData() { }

	// RVA: 0x3DF4AA0 Offset: 0x3DF4AA0 VA: 0x3DF4AA0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3DF4B4C Offset: 0x3DF4B4C VA: 0x3DF4B4C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3DF4FC4 Offset: 0x3DF4FC4 VA: 0x3DF4FC4
	private void InitTypeList(MatchStats stats) { }

	// RVA: 0x3DF5148 Offset: 0x3DF5148 VA: 0x3DF5148 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x3DF5308 Offset: 0x3DF5308 VA: 0x3DF5308
	private void OnClickDataBtn() { }

	// RVA: 0x3DF539C Offset: 0x3DF539C VA: 0x3DF539C
	private void OnClickReportBtn() { }

	// RVA: 0x3DF5578 Offset: 0x3DF5578 VA: 0x3DF5578 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x3DF589C Offset: 0x3DF589C VA: 0x3DF589C
	private void OnShareBtnClick() { }

	// RVA: 0x3DF5B34 Offset: 0x3DF5B34 VA: 0x3DF5B34
	private void OnNextBtnClick() { }

	// RVA: 0x3DF5B98 Offset: 0x3DF5B98 VA: 0x3DF5B98
	private void OnFastGiftClick() { }

	// RVA: 0x3DF5810 Offset: 0x3DF5810 VA: 0x3DF5810
	private bool GetDataBtnVisibility() { }

	// RVA: 0x3DF5ED0 Offset: 0x3DF5ED0 VA: 0x3DF5ED0 Slot: 80
	protected override void OnChangePageType() { }

	// RVA: 0x3DF615C Offset: 0x3DF615C VA: 0x3DF615C
	protected void UpdateDataBtnStatus() { }

	// RVA: 0x3DF62C8 Offset: 0x3DF62C8 VA: 0x3DF62C8 Slot: 81
	protected override void UpdateInfoTitles() { }

	// RVA: 0x3DF668C Offset: 0x3DF668C VA: 0x3DF668C
	private Transform GetItemTransform(int index) { }

	// RVA: 0x3DF676C Offset: 0x3DF676C VA: 0x3DF676C Slot: 83
	protected virtual int SortTeammateData(TeammateStats player1, TeammateStats player2) { }

	// RVA: 0x3DF68B4 Offset: 0x3DF68B4 VA: 0x3DF68B4 Slot: 84
	protected virtual UIProfileNormalMatchResultItemController BuildChildController(Transform parent) { }

	// RVA: 0x3DF6994 Offset: 0x3DF6994 VA: 0x3DF6994
	private void UpdatePlayerListInfo(List<TeammateStats> players) { }

	// RVA: 0x3DF59EC Offset: 0x3DF59EC VA: 0x3DF59EC
	private void SendShareBtnClickLog() { }

	// RVA: 0x3DF6DDC Offset: 0x3DF6DDC VA: 0x3DF6DDC
	private TeammateStats ConstructSelfTeammateData(MatchStats stats) { }

	// RVA: 0x3DF7260 Offset: 0x3DF7260 VA: 0x3DF7260
	protected ExtraPlayerDataForMatchResult GetPlayerMatchResultData(ulong accountID) { }

	// RVA: 0x3DF7330 Offset: 0x3DF7330 VA: 0x3DF7330
	private void OnReportCheatSent(UiReportCheatSentContext ctx) { }

	// RVA: 0x3DF7550 Offset: 0x3DF7550 VA: 0x3DF7550
	private void ShowAvatarAttributeBox(List<uint> showAttributes) { }

	// RVA: 0x3DF77B4 Offset: 0x3DF77B4 VA: 0x3DF77B4
	public void .ctor() { }

	// RVA: 0x3DF7848 Offset: 0x3DF7848 VA: 0x3DF7848
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3DF784C Offset: 0x3DF784C VA: 0x3DF784C
	public int[] <>iFixBaseProxy_GetInfoTypesData() { }

	// RVA: 0x3DF7850 Offset: 0x3DF7850 VA: 0x3DF7850
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x3DF7858 Offset: 0x3DF7858 VA: 0x3DF7858
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x3DF7860 Offset: 0x3DF7860 VA: 0x3DF7860
	public void <>iFixBaseProxy_OnChangePageType() { }

	// RVA: 0x3DF78BC Offset: 0x3DF78BC VA: 0x3DF78BC
	public void <>iFixBaseProxy_UpdateInfoTitles() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23072
{

	// Fields
	public static readonly UIProfileBRMatchResultController.<>c <>9; // 0x0
	public static Converter<TeammateStats, FriendInfo> <>9__23_0; // 0x8

	// Methods

	// RVA: 0x3DF7918 Offset: 0x3DF7918 VA: 0x3DF7918
	private static void .cctor() { }

	// RVA: 0x3DF797C Offset: 0x3DF797C VA: 0x3DF797C
	public void .ctor() { }

	// RVA: 0x3DF7984 Offset: 0x3DF7984 VA: 0x3DF7984
	internal FriendInfo <OnFastGiftClick>b__23_0(TeammateStats teamMate) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 23073
{

	// Fields
	public ulong accountID; // 0x10

	// Methods

	// RVA: 0x3DF7548 Offset: 0x3DF7548 VA: 0x3DF7548
	public void .ctor() { }

	// RVA: 0x3DF7990 Offset: 0x3DF7990 VA: 0x3DF7990
	internal bool <OnReportCheatSent>b__0(CandidateReporteeData e) { }
}
