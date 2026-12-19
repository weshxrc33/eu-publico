// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILobbyV2LeaderBoardController : UIBaseController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 17531
{

	// Fields
	private UILobbyV2LeaderBoardView m_View; // 0xB0
	private UIModelLeaderBoard m_ModelBRMatch; // 0xB8
	private UIModelCSLadderMatch m_ModelCSMatch; // 0xC0
	private UIModelMapOpeningInfo m_ModelMapInfo; // 0xC8
	private UILobbyV2LeaderBoardItemController m_SelfItem; // 0xD0
	[CompilerGenerated]
	private UILobbyV2LeaderBoardController.ELeaderBoardType <LeaderBoardType>k__BackingField; // 0xD8

	// Properties
	public UILobbyV2LeaderBoardController.ELeaderBoardType LeaderBoardType { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x22FA638 Offset: 0x22FA638 VA: 0x22FA638
	public UILobbyV2LeaderBoardController.ELeaderBoardType get_LeaderBoardType() { }

	[CompilerGenerated]
	// RVA: 0x22FA640 Offset: 0x22FA640 VA: 0x22FA640
	private void set_LeaderBoardType(UILobbyV2LeaderBoardController.ELeaderBoardType value) { }

	// RVA: 0x22FA648 Offset: 0x22FA648 VA: 0x22FA648
	public static ResourceID GetResourceID() { }

	// RVA: 0x22FA6F4 Offset: 0x22FA6F4 VA: 0x22FA6F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x22FAB08 Offset: 0x22FAB08 VA: 0x22FAB08 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x22FADB4 Offset: 0x22FADB4 VA: 0x22FADB4
	private void HideAndShowInviteBox() { }

	// RVA: 0x22FACC0 Offset: 0x22FACC0 VA: 0x22FACC0
	private void InitLeaderBoard() { }

	// RVA: 0x22FAF0C Offset: 0x22FAF0C VA: 0x22FAF0C
	private void RefreshBRLeaderBoard() { }

	// RVA: 0x22FB500 Offset: 0x22FB500 VA: 0x22FB500
	private void RefreshCSleaderBoard() { }

	// RVA: 0x22FB2B4 Offset: 0x22FB2B4 VA: 0x22FB2B4
	private void RefreshSelfRank(bool showClosedUI = false) { }

	// RVA: 0x22FB8A0 Offset: 0x22FB8A0 VA: 0x22FB8A0
	private void RefreshSelfCSRank(bool showClosedUI = false) { }

	// RVA: 0x22FBD44 Offset: 0x22FBD44 VA: 0x22FBD44 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x22FBE24 Offset: 0x22FBE24 VA: 0x22FBE24 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x22FBE94 Offset: 0x22FBE94 VA: 0x22FBE94 Slot: 59
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x22FBF50 Offset: 0x22FBF50 VA: 0x22FBF50 Slot: 58
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x22FC0AC Offset: 0x22FC0AC VA: 0x22FC0AC
	public Vector3 GetBriefBoxPos() { }

	// RVA: 0x22FC11C Offset: 0x22FC11C VA: 0x22FC11C
	public void .ctor() { }

	// RVA: 0x22FC1A4 Offset: 0x22FC1A4 VA: 0x22FC1A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x22FC1AC Offset: 0x22FC1AC VA: 0x22FC1AC
	public void <>iFixBaseProxy_OnUIOpen() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ELeaderBoardType // TypeDefIndex: 17530
{

	// Fields
	public int value__; // 0x0
	public const UILobbyV2LeaderBoardController.ELeaderBoardType BR = 0;
	public const UILobbyV2LeaderBoardController.ELeaderBoardType CS = 1;
}
