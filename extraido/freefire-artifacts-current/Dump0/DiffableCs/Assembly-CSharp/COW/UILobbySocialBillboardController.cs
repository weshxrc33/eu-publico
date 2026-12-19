// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbySocialBillboardController : UIBaseController // TypeDefIndex: 17466
{

	// Fields
	private const uint DEFAULT_TITLE_OUTLINE_COLOR = 285194767;
	private const uint PRIME_TITLE_OUTLINE_COLOR = 285158468;
	private UILobbySocialBillboardView m_View; // 0xB0
	private UIModelMatch m_ModelMatch; // 0xB8
	private UIInGameRankBillboardController.PBCNFOFJIPL m_CurRankType; // 0xC0
	private bool m_IsInitedRankType; // 0xC4
	private List<ulong> m_CurTopUserID; // 0xC8
	private List<UIPrivilegeIconController> m_UIPrivilegeIconCtrlList; // 0xD0
	private string m_CurRankTypeIconSpriteName; // 0xD8
	private List<ElitePassWaittingRoomRanking> m_TopUIList; // 0xE0
	private Texture m_OriginalBgTexture; // 0xE8
	private const int LEADERBOARD_MAX_RANK_NUM = 5;
	private List<UILobbySocialBillBoardLeaderBoardItemController> m_LeaderBoardItems; // 0xF0
	private List<UILobbySocialBillboardController.LeaderBoardEntry> m_LeaderBoardCache; // 0xF8
	private UILobbySocialBillboardController.EOtherContainerState m_OtherContainerState; // 0x100

	// Methods

	// RVA: 0x2271648 Offset: 0x2271648 VA: 0x2271648
	public static ResourceID GetResourceID() { }

	// RVA: 0x22716FC Offset: 0x22716FC VA: 0x22716FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2271D90 Offset: 0x2271D90 VA: 0x2271D90 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2271F78 Offset: 0x2271F78 VA: 0x2271F78
	private void OnPlayerNameRefresh(uint changedPlayerID) { }

	// RVA: 0x2271968 Offset: 0x2271968 VA: 0x2271968
	private void ShowOtherContainer() { }

	// RVA: 0x2272388 Offset: 0x2272388 VA: 0x2272388
	public void ShowGroupAnimContainer() { }

	// RVA: 0x22724EC Offset: 0x22724EC VA: 0x22724EC
	public void HideGroupAnimContainer() { }

	// RVA: 0x2271ACC Offset: 0x2271ACC VA: 0x2271ACC
	public void SetOtherContainerState(UILobbySocialBillboardController.EOtherContainerState state) { }

	// RVA: 0x227254C Offset: 0x227254C VA: 0x227254C
	public UILobbySocialBillboardController.EOtherContainerState GetOtherContainerState() { }

	// RVA: 0x22725AC Offset: 0x22725AC VA: 0x22725AC
	public void SetMVPRenderTexture(RenderTexture rt) { }

	// RVA: 0x22726BC Offset: 0x22726BC VA: 0x22726BC
	public void ClearMVPRenderTexture() { }

	// RVA: 0x2271CA8 Offset: 0x2271CA8 VA: 0x2271CA8
	public void RefreshLeaderBoard() { }

	// RVA: 0x2272800 Offset: 0x2272800 VA: 0x2272800
	private void CollectLeaderBoardEntries(List<UILobbySocialBillboardController.LeaderBoardEntry> outEntries) { }

	// RVA: 0x2272D9C Offset: 0x2272D9C VA: 0x2272D9C
	private void FillLeaderBoardItems(List<UILobbySocialBillboardController.LeaderBoardEntry> entries) { }

	// RVA: 0x2271DFC Offset: 0x2271DFC VA: 0x2271DFC
	private void CloseAllLeaderBoardItems() { }

	// RVA: 0x22736F4 Offset: 0x22736F4 VA: 0x22736F4
	public void .ctor() { }

	// RVA: 0x22738D0 Offset: 0x22738D0 VA: 0x22738D0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x22738D8 Offset: 0x22738D8 VA: 0x22738D8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class LeaderBoardEntry // TypeDefIndex: 17463
{

	// Fields
	public uint PlayerID; // 0x10
	public string PlayerName; // 0x18
	public uint WinStreak; // 0x20

	// Methods

	// RVA: 0x22731D8 Offset: 0x22731D8 VA: 0x22731D8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EOtherContainerState // TypeDefIndex: 17464
{

	// Fields
	public int value__; // 0x0
	public const UILobbySocialBillboardController.EOtherContainerState Empty = 0;
	public const UILobbySocialBillboardController.EOtherContainerState LeaderBoard = 1;
	public const UILobbySocialBillboardController.EOtherContainerState Provoke = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17465
{

	// Fields
	public static readonly UILobbySocialBillboardController.<>c <>9; // 0x0
	public static Comparison<UILobbySocialBillboardController.LeaderBoardEntry> <>9__29_0; // 0x8

	// Methods

	// RVA: 0x22738E0 Offset: 0x22738E0 VA: 0x22738E0
	private static void .cctor() { }

	// RVA: 0x2273944 Offset: 0x2273944 VA: 0x2273944
	public void .ctor() { }

	// RVA: 0x227394C Offset: 0x227394C VA: 0x227394C
	internal int <CollectLeaderBoardEntries>b__29_0(UILobbySocialBillboardController.LeaderBoardEntry a, UILobbySocialBillboardController.LeaderBoardEntry b) { }
}
