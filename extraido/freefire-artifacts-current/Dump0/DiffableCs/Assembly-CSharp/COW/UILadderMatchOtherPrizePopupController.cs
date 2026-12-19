// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILadderMatchOtherPrizePopupController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 17311
{

	// Fields
	private static readonly Vector3 RewardItemScale; // 0x0
	private UIRankYearOtherPrizePopup_2027View m_View; // 0xF0
	private UIModelRankYearReward m_ModelRankYearReward; // 0xF8
	private bool m_MergeAllPrize; // 0x100

	// Methods

	// RVA: 0x21C8DB4 Offset: 0x21C8DB4 VA: 0x21C8DB4 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x21C91E0 Offset: 0x21C91E0 VA: 0x21C91E0 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x21C926C Offset: 0x21C926C VA: 0x21C926C
	public static ResourceID GetResourceID() { }

	// RVA: 0x21C9320 Offset: 0x21C9320 VA: 0x21C9320
	public void SetOtherPrizeViewData() { }

	// RVA: 0x21C93CC Offset: 0x21C93CC VA: 0x21C93CC
	public void SetAllPrizeViewData() { }

	// RVA: 0x21C947C Offset: 0x21C947C VA: 0x21C947C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x21C96BC Offset: 0x21C96BC VA: 0x21C96BC
	private void InitUITable2Template() { }

	// RVA: 0x21C8E80 Offset: 0x21C8E80 VA: 0x21C8E80
	private void RefreshPrizeList() { }

	// RVA: 0x21C99C0 Offset: 0x21C99C0 VA: 0x21C99C0
	private List<BaseItemInfo> GetMergedRewardList() { }

	// RVA: 0x21C9C6C Offset: 0x21C9C6C VA: 0x21C9C6C
	private void AddPrizeGroup(string titleLocKey, string iconName, List<BaseItemInfo> rewards) { }

	// RVA: 0x21C9898 Offset: 0x21C9898 VA: 0x21C9898
	private void AddTitleItem(string locKey, string iconName, bool showBg) { }

	// RVA: 0x21C9B1C Offset: 0x21C9B1C VA: 0x21C9B1C
	private void AddRewardItems(List<BaseItemInfo> rewards) { }

	// RVA: 0x21C9D08 Offset: 0x21C9D08 VA: 0x21C9D08
	public void .ctor() { }

	// RVA: 0x21C9D10 Offset: 0x21C9D10 VA: 0x21C9D10
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x21C9D70 Offset: 0x21C9D70 VA: 0x21C9D70
	private UITable2.IUITable2Item <InitUITable2Template>b__11_0() { }

	[CompilerGenerated]
	// RVA: 0x21C9E24 Offset: 0x21C9E24 VA: 0x21C9E24
	private UITable2.IUITable2Item <InitUITable2Template>b__11_1() { }

	[CompilerGenerated]
	// RVA: 0x21C9EEC Offset: 0x21C9EEC VA: 0x21C9EEC
	private UITable2.IUITable2Item <InitUITable2Template>b__11_2() { }

	[CompilerGenerated]
	// RVA: 0x21C9FB4 Offset: 0x21C9FB4 VA: 0x21C9FB4
	private UITable2.IUITable2Item <InitUITable2Template>b__11_3() { }

	// RVA: 0x21CA0CC Offset: 0x21CA0CC VA: 0x21CA0CC
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EPrizeItemType // TypeDefIndex: 17310
{

	// Fields
	public int value__; // 0x0
	public const UILadderMatchOtherPrizePopupController.EPrizeItemType Title = 0;
	public const UILadderMatchOtherPrizePopupController.EPrizeItemType Blank = 1;
	public const UILadderMatchOtherPrizePopupController.EPrizeItemType Blank01 = 2;
	public const UILadderMatchOtherPrizePopupController.EPrizeItemType Reward = 3;
}
