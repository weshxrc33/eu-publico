// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRoomCardListController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23297
{

	// Fields
	public Action onReposition; // 0xB0
	private UIRoomCardListView m_View; // 0xB8
	private Dictionary<uint, UIRoomCardView> m_CardViewDic; // 0xC0
	private const string GUIDE_KEY = "KEY_CUSTOMROOM_ADCS_CARD";
	private UIUGCPremiumCardController m_PremiumCard; // 0xC8
	private UIModelUGCPremium m_UGCPremium; // 0xD0

	// Properties
	public UIUGCPremiumCardController UGCPremiumCard { get; }
	public UITable RoomCardTable { get; }

	// Methods

	// RVA: 0x3EFFF9C Offset: 0x3EFFF9C VA: 0x3EFFF9C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F00048 Offset: 0x3F00048 VA: 0x3F00048 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F002A4 Offset: 0x3F002A4 VA: 0x3F002A4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3F0031C Offset: 0x3F0031C VA: 0x3F0031C
	public UIUGCPremiumCardController get_UGCPremiumCard() { }

	// RVA: 0x3F0037C Offset: 0x3F0037C VA: 0x3F0037C
	public UITable get_RoomCardTable() { }

	// RVA: 0x3F003E4 Offset: 0x3F003E4 VA: 0x3F003E4
	public void RefreshCard(object[] data) { }

	// RVA: 0x3F00A1C Offset: 0x3F00A1C VA: 0x3F00A1C
	public void ShowPremiumCard(Action clickCallback) { }

	// RVA: 0x3F00BF8 Offset: 0x3F00BF8 VA: 0x3F00BF8
	public UIRoomCardView GetCardViewByType(EInventory.ItemSubType type) { }

	// RVA: 0x3F00CBC Offset: 0x3F00CBC VA: 0x3F00CBC Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3F00E24 Offset: 0x3F00E24 VA: 0x3F00E24 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3F00EB0 Offset: 0x3F00EB0 VA: 0x3F00EB0
	public void .ctor() { }

	// RVA: 0x3F00F68 Offset: 0x3F00F68 VA: 0x3F00F68
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F00F70 Offset: 0x3F00F70 VA: 0x3F00F70
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
