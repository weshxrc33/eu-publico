// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBlackListController : UIPopupWindowController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 19866
{

	// Fields
	private UIBlackListView m_View; // 0xF0
	private EBlackListTabType m_CurBlackListTabType; // 0xF8
	private UIModelChat m_ChatModel; // 0x100
	private UIModelFriends m_FriendModel; // 0x108
	private UIModelMatch m_MatchModel; // 0x110

	// Properties
	public EBlackListTabType CurBlackListTabType { get; set; }

	// Methods

	// RVA: 0x2DDDB60 Offset: 0x2DDDB60 VA: 0x2DDDB60
	public EBlackListTabType get_CurBlackListTabType() { }

	// RVA: 0x2DDDBC0 Offset: 0x2DDDBC0 VA: 0x2DDDBC0
	public void set_CurBlackListTabType(EBlackListTabType value) { }

	// RVA: 0x2DDDEEC Offset: 0x2DDDEEC VA: 0x2DDDEEC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2DDDF98 Offset: 0x2DDDF98 VA: 0x2DDDF98 Slot: 56
	public override string Rule() { }

	// RVA: 0x2DDE020 Offset: 0x2DDE020 VA: 0x2DDE020 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2DDE61C Offset: 0x2DDE61C VA: 0x2DDE61C
	private void OnSelectMatchMaking() { }

	// RVA: 0x2DDE7CC Offset: 0x2DDE7CC VA: 0x2DDE7CC
	private void OnSelectApplication() { }

	// RVA: 0x2DDE978 Offset: 0x2DDE978 VA: 0x2DDE978
	private void OnSelectChat() { }

	// RVA: 0x2DDDC2C Offset: 0x2DDDC2C VA: 0x2DDDC2C
	private void ShowSelectView() { }

	// RVA: 0x2DDEB18 Offset: 0x2DDEB18 VA: 0x2DDEB18
	private void RefreshEasyListView() { }

	// RVA: 0x2DDF0F0 Offset: 0x2DDF0F0 VA: 0x2DDF0F0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2DDF14C Offset: 0x2DDF14C VA: 0x2DDF14C Slot: 80
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2DDF22C Offset: 0x2DDF22C VA: 0x2DDF22C Slot: 81
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2DDF29C Offset: 0x2DDF29C VA: 0x2DDF29C Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2DDF34C Offset: 0x2DDF34C VA: 0x2DDF34C Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2DDF438 Offset: 0x2DDF438 VA: 0x2DDF438
	public void .ctor() { }

	// RVA: 0x2DDF440 Offset: 0x2DDF440 VA: 0x2DDF440
	public string <>iFixBaseProxy_Rule() { }

	// RVA: 0x2DDF48C Offset: 0x2DDF48C VA: 0x2DDF48C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2DDF494 Offset: 0x2DDF494 VA: 0x2DDF494
	public void <>iFixBaseProxy_OnUIDestory() { }
}
