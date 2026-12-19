// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UICustomRoomRankTeamBoardController : UIBaseController // TypeDefIndex: 20337
{

	// Fields
	private UICustomRoomRankTeamBoardView m_View; // 0xB0
	private UIModelCustomRoom m_ModelRoom; // 0xB8
	private UICustomRoomRankTeamBoardController.TeamBoardState m_State; // 0xC0

	// Methods

	// RVA: 0x303D028 Offset: 0x303D028 VA: 0x303D028
	public static ResourceID GetResourceID() { }

	// RVA: 0x303D0D4 Offset: 0x303D0D4 VA: 0x303D0D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x303D560 Offset: 0x303D560 VA: 0x303D560
	private void OnGotoSettingClicked() { }

	// RVA: 0x303D6A0 Offset: 0x303D6A0 VA: 0x303D6A0
	public void RefreshViewData() { }

	// RVA: 0x303E234 Offset: 0x303E234 VA: 0x303E234
	public void UpdatePanelDepth(int depth) { }

	// RVA: 0x303D8A0 Offset: 0x303D8A0 VA: 0x303D8A0
	private void RefreshTable2() { }

	// RVA: 0x303E354 Offset: 0x303E354 VA: 0x303E354
	public int SortTeamMates(RoomPlayerMatchStatsInfo player1, RoomPlayerMatchStatsInfo player2) { }

	// RVA: 0x303DF68 Offset: 0x303DF68 VA: 0x303DF68
	public void GotoSelfTeamPos() { }

	// RVA: 0x303D3D8 Offset: 0x303D3D8 VA: 0x303D3D8
	private void InitTable2Template() { }

	// RVA: 0x303E4D8 Offset: 0x303E4D8 VA: 0x303E4D8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x303E560 Offset: 0x303E560 VA: 0x303E560
	private UITable2.IUITable2Item <InitTable2Template>b__13_0() { }

	[CompilerGenerated]
	// RVA: 0x303E614 Offset: 0x303E614 VA: 0x303E614
	private UITable2.IUITable2Item <InitTable2Template>b__13_1() { }

	[CompilerGenerated]
	// RVA: 0x303E6C8 Offset: 0x303E6C8 VA: 0x303E6C8
	private UITable2.IUITable2Item <InitTable2Template>b__13_2() { }

	// RVA: 0x303E7C4 Offset: 0x303E7C4 VA: 0x303E7C4
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum TeamBoardState // TypeDefIndex: 20334
{

	// Fields
	public int value__; // 0x0
	public const UICustomRoomRankTeamBoardController.TeamBoardState None = 0;
	public const UICustomRoomRankTeamBoardController.TeamBoardState Empty = 1;
	public const UICustomRoomRankTeamBoardController.TeamBoardState NotAvaliable = 2;
	public const UICustomRoomRankTeamBoardController.TeamBoardState HasInfo = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum RankTemplateType // TypeDefIndex: 20335
{

	// Fields
	public int value__; // 0x0
	public const UICustomRoomRankTeamBoardController.RankTemplateType RankTitle = 0;
	public const UICustomRoomRankTeamBoardController.RankTemplateType TeammateInfo = 1;
	public const UICustomRoomRankTeamBoardController.RankTemplateType TeamSplit = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20336
{

	// Fields
	public static readonly UICustomRoomRankTeamBoardController.<>c <>9; // 0x0
	public static Comparison<RoomGroupMatchStatsInfo> <>9__10_0; // 0x8

	// Methods

	// RVA: 0x303E7CC Offset: 0x303E7CC VA: 0x303E7CC
	private static void .cctor() { }

	// RVA: 0x303E830 Offset: 0x303E830 VA: 0x303E830
	public void .ctor() { }

	// RVA: 0x303E838 Offset: 0x303E838 VA: 0x303E838
	internal int <RefreshTable2>b__10_0(RoomGroupMatchStatsInfo a, RoomGroupMatchStatsInfo b) { }
}
