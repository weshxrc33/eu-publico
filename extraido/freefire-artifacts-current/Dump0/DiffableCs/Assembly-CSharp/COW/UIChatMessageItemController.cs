// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChatMessageItemController : UIBaseChatItemController, UITable2.IUITable2Item // TypeDefIndex: 19977
{

	// Fields
	public UIChatMessageItemView m_View; // 0x250
	private UILeaderBoardTitleSingleController m_TitleSingleCtrl; // 0x258
	private UIModelLeaderBoardTitle m_ModelLeaderBoardTitle; // 0x260
	public const int POPMENU_POS_X = 800;
	public const int POPMENU_POS_Y = 190;
	private int m_DefaultCornerColor; // 0x268
	private int m_DefaultNormalBannerColor; // 0x26C
	private int m_DefaultColorBGColor; // 0x270

	// Methods

	// RVA: 0x2E89834 Offset: 0x2E89834 VA: 0x2E89834
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E898E0 Offset: 0x2E898E0 VA: 0x2E898E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E89C14 Offset: 0x2E89C14 VA: 0x2E89C14 Slot: 56
	protected override EChannel.ChannelType GetParentChannelType() { }

	// RVA: 0x2E89D9C Offset: 0x2E89D9C VA: 0x2E89D9C Slot: 57
	public override void OpenIteractionPanel(InteractionPopUtil.UIInteractionPoptype PopType, string region) { }

	// RVA: 0x2E8A0A0 Offset: 0x2E8A0A0 VA: 0x2E8A0A0 Slot: 58
	public override void SetUIData(MessageInfo info, Transform parent) { }

	// RVA: 0x2E8A9A4 Offset: 0x2E8A9A4 VA: 0x2E8A9A4
	private void CheckAndChangeColorWhenSpecialColorMessage(MessageInfo info, bool isSender) { }

	// RVA: 0x2E8A448 Offset: 0x2E8A448 VA: 0x2E8A448
	private void RefreshTitleSingleCtrl(bool isSender, LeaderBoardTitleShowingParams showParams) { }

	// RVA: 0x2E8A898 Offset: 0x2E8A898 VA: 0x2E8A898
	private void ChangeLeftLayoutBottomPosition(bool isUp) { }

	// RVA: 0x2E8A78C Offset: 0x2E8A78C VA: 0x2E8A78C
	private void ChangeRightLayoutBottomPosition(bool isUp) { }

	// RVA: 0x2E8AC68 Offset: 0x2E8AC68 VA: 0x2E8AC68 Slot: 62
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x2E8AEF0 Offset: 0x2E8AEF0 VA: 0x2E8AEF0 Slot: 63
	public void SetPosition(Vector2 position) { }

	// RVA: 0x2E8AF88 Offset: 0x2E8AF88 VA: 0x2E8AF88 Slot: 64
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x2E89F68 Offset: 0x2E89F68 VA: 0x2E89F68
	private EventLogger.BriefBoxClickData GetBriefBoxClickData(ulong accountId) { }

	// RVA: 0x2E8ADA4 Offset: 0x2E8ADA4 VA: 0x2E8ADA4
	public void CheckUGCMapExposure(int index) { }

	// RVA: 0x2E8B080 Offset: 0x2E8B080 VA: 0x2E8B080
	public void .ctor() { }

	// RVA: 0x2E8B088 Offset: 0x2E8B088 VA: 0x2E8B088
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E8B090 Offset: 0x2E8B090 VA: 0x2E8B090
	public EChannel.ChannelType <>iFixBaseProxy_GetParentChannelType() { }

	// RVA: 0x2E8B098 Offset: 0x2E8B098 VA: 0x2E8B098
	public void <>iFixBaseProxy_OpenIteractionPanel(InteractionPopUtil.UIInteractionPoptype P0, string P1) { }

	// RVA: 0x2E8B0A0 Offset: 0x2E8B0A0 VA: 0x2E8B0A0
	public void <>iFixBaseProxy_SetUIData(MessageInfo P0, Transform P1) { }
}
