// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UISpectatorTipsController : UIPopupWindowController // TypeDefIndex: 23492
{

	// Fields
	private const uint TTTLE_HEIGHT = 39;
	private const uint TIPS_ITEM_HEIGHT = 30;
	private const int TITLE_OFFSET = 6;
	private const int TIPS_OFFSET = 5;
	private const int BG_OFFSET = 9;
	private Vector2 ITEM_SIZE; // 0xF0
	private Vector2 TITLE_SIZE; // 0xF8
	private UISpectatorTipsView m_View; // 0x100
	private List<SpectatorInteractionInfo> m_SpectatorDataList; // 0x108
	private float m_Offset; // 0x110

	// Methods

	// RVA: 0x3FE62FC Offset: 0x3FE62FC VA: 0x3FE62FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3FE63A8 Offset: 0x3FE63A8 VA: 0x3FE63A8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3FE6658 Offset: 0x3FE6658 VA: 0x3FE6658
	private void InitTipsItemTemplate() { }

	// RVA: 0x3FE67E0 Offset: 0x3FE67E0 VA: 0x3FE67E0
	private void RefreshHeight(int spectatorItemCount, int matchResultCount) { }

	// RVA: 0x3FE6A7C Offset: 0x3FE6A7C VA: 0x3FE6A7C
	private void RefreshTableView(List<SpectatorInteractionInfo> spectatorData, List<SpectatorInteractionInfo> matchData) { }

	// RVA: 0x3FE6DE0 Offset: 0x3FE6DE0 VA: 0x3FE6DE0
	public void SetViewData(Vector3 pos, List<SpectatorInteractionInfo> data, List<SpectatorInteractionInfo> matchData) { }

	// RVA: 0x3FE6F70 Offset: 0x3FE6F70 VA: 0x3FE6F70
	private void SetPosition(Vector3 itemPos) { }

	// RVA: 0x3FE7204 Offset: 0x3FE7204 VA: 0x3FE7204
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3FE7218 Offset: 0x3FE7218 VA: 0x3FE7218
	private UITable2.IUITable2Item <InitTipsItemTemplate>b__13_0() { }

	[CompilerGenerated]
	// RVA: 0x3FE72CC Offset: 0x3FE72CC VA: 0x3FE72CC
	private UITable2.IUITable2Item <InitTipsItemTemplate>b__13_1() { }

	[CompilerGenerated]
	// RVA: 0x3FE73C8 Offset: 0x3FE73C8 VA: 0x3FE73C8
	private UITable2.IUITable2Item <InitTipsItemTemplate>b__13_2() { }

	// RVA: 0x3FE74C4 Offset: 0x3FE74C4 VA: 0x3FE74C4
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ETipsItemType // TypeDefIndex: 23491
{

	// Fields
	public int value__; // 0x0
	public const UISpectatorTipsController.ETipsItemType TipsItem = 0;
	public const UISpectatorTipsController.ETipsItemType InGameTitle = 1;
	public const UISpectatorTipsController.ETipsItemType MatchResultTitle = 2;
}
