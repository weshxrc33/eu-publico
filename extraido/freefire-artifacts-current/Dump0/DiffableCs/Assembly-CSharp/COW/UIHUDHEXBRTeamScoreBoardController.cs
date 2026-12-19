// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDHEXBRTeamScoreBoardController : UIBaseController // TypeDefIndex: 16912
{

	// Fields
	private HexBrTeamScoreBoardView m_View; // 0xB0
	private readonly Dictionary<HMGPJFPFGNN, UIHUDHEXBRTeamScoreBoardItemController> m_ItemCtrlDic; // 0xB8
	private readonly List<UIHUDHEXBRTeamScoreBoardItemController> m_ItemList; // 0xC0
	private readonly List<int> m_InfoTypeList; // 0xC8
	private bool m_IsAddFriendBtn; // 0xD0
	private ulong m_StartShowTime; // 0xD8

	// Methods

	// RVA: 0x1FA977C Offset: 0x1FA977C VA: 0x1FA977C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1FA9828 Offset: 0x1FA9828 VA: 0x1FA9828 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1FA9BF4 Offset: 0x1FA9BF4 VA: 0x1FA9BF4
	private void RegisterUIEvent() { }

	// RVA: 0x1FAA624 Offset: 0x1FAA624 VA: 0x1FAA624 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1FA9EF8 Offset: 0x1FA9EF8 VA: 0x1FA9EF8
	private void SetInfoType() { }

	// RVA: 0x1FAA0DC Offset: 0x1FAA0DC VA: 0x1FAA0DC
	private void InitData() { }

	// RVA: 0x1FAB358 Offset: 0x1FAB358 VA: 0x1FAB358
	public bool ReInitData() { }

	// RVA: 0x1FAAC9C Offset: 0x1FAAC9C VA: 0x1FAAC9C
	private UIHUDHEXBRTeamScoreBoardItemController TakeFreeItem() { }

	// RVA: 0x1FABD34 Offset: 0x1FABD34 VA: 0x1FABD34
	private UIHUDHEXBRTeamScoreBoardItemController CreateItem() { }

	// RVA: 0x1FABF2C Offset: 0x1FABF2C VA: 0x1FABF2C
	private bool IsSelfTeam(HMGPJFPFGNN pId) { }

	// RVA: 0x1FAC0F0 Offset: 0x1FAC0F0 VA: 0x1FAC0F0
	private void RefreshItemDataByPlayerID(HMGPJFPFGNN playerId, int infoType) { }

	// RVA: 0x1FAA7A8 Offset: 0x1FAA7A8 VA: 0x1FAA7A8
	private void RefreshAllBuilds() { }

	// RVA: 0x1FAA9AC Offset: 0x1FAA9AC VA: 0x1FAA9AC
	public void RefreshGrid() { }

	// RVA: 0x1FAAF7C Offset: 0x1FAAF7C VA: 0x1FAAF7C
	private void CheckAndSetInteractionBtn() { }

	// RVA: 0x1FAC688 Offset: 0x1FAC688 VA: 0x1FAC688
	private void SetInteractionBtn(bool isAddFriend = true) { }

	// RVA: 0x1FACA28 Offset: 0x1FACA28 VA: 0x1FACA28
	private void ClosePage() { }

	// RVA: 0x1FAAB4C Offset: 0x1FAAB4C VA: 0x1FAAB4C
	private void CloseAllBuildTips() { }

	// RVA: 0x1FACB8C Offset: 0x1FACB8C VA: 0x1FACB8C
	private void OnClickReportBtnPage() { }

	// RVA: 0x1FACBF0 Offset: 0x1FACBF0 VA: 0x1FACBF0
	private void OnClickAddFriendBtnPage() { }

	// RVA: 0x1FACC54 Offset: 0x1FACC54 VA: 0x1FACC54
	private void OnPlayerBeHit(LocalplayerBehitContext ctx) { }

	// RVA: 0x1FACE10 Offset: 0x1FACE10 VA: 0x1FACE10
	private void OnAddPlayer(GEvent param) { }

	// RVA: 0x1FAD09C Offset: 0x1FAD09C VA: 0x1FAD09C
	private void OnKillCountChanged(uint playerID, int value) { }

	// RVA: 0x1FAD188 Offset: 0x1FAD188 VA: 0x1FAD188
	private void OnAssistCountChanged(uint playerID, int value) { }

	// RVA: 0x1FAD274 Offset: 0x1FAD274 VA: 0x1FAD274
	private void OnTotalDamageChanged(uint playerID, int value) { }

	// RVA: 0x1FAD360 Offset: 0x1FAD360 VA: 0x1FAD360
	private void OnBuildSelectedChanged() { }

	// RVA: 0x1FAD3C0 Offset: 0x1FAD3C0 VA: 0x1FAD3C0
	private void OnIngameAddFriendConfirmed(ulong accountId) { }

	// RVA: 0x1FAD428 Offset: 0x1FAD428 VA: 0x1FAD428
	public void .ctor() { }

	// RVA: 0x1FAD594 Offset: 0x1FAD594 VA: 0x1FAD594
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1FAD59C Offset: 0x1FAD59C VA: 0x1FAD59C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16911
{

	// Fields
	public static readonly UIHUDHEXBRTeamScoreBoardController.<>c <>9; // 0x0
	public static Comparison<Transform> <>9__18_0; // 0x8

	// Methods

	// RVA: 0x1FAD5A4 Offset: 0x1FAD5A4 VA: 0x1FAD5A4
	private static void .cctor() { }

	// RVA: 0x1FAD608 Offset: 0x1FAD608 VA: 0x1FAD608
	public void .ctor() { }

	// RVA: 0x1FAD610 Offset: 0x1FAD610 VA: 0x1FAD610
	internal int <RefreshGrid>b__18_0(Transform item1, Transform item2) { }
}
