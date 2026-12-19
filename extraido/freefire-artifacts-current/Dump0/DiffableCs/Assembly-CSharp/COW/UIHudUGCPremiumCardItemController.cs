// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudUGCPremiumCardItemController : UIBaseController // TypeDefIndex: 22193
{

	// Fields
	private UIHudUGCPremiumCardItemView m_View; // 0xB0
	private StoreDesc m_StoreDesc; // 0xB8
	private CSSharedItemData m_ItemData; // 0xC0
	private Action<UIHudUGCPremiumCardItemController> m_SelectedCallback; // 0xC8
	private bool m_Selected; // 0xD0
	private bool m_Subscribe; // 0xD1

	// Properties
	public bool Subscribe { get; set; }
	public bool Selected { get; set; }

	// Methods

	// RVA: 0x39A9200 Offset: 0x39A9200 VA: 0x39A9200
	public bool get_Subscribe() { }

	// RVA: 0x39A9260 Offset: 0x39A9260 VA: 0x39A9260
	public void set_Subscribe(bool value) { }

	// RVA: 0x39A92C8 Offset: 0x39A92C8 VA: 0x39A92C8
	public bool get_Selected() { }

	// RVA: 0x39A9328 Offset: 0x39A9328 VA: 0x39A9328
	public void set_Selected(bool value) { }

	// RVA: 0x39A93E4 Offset: 0x39A93E4 VA: 0x39A93E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x39A9490 Offset: 0x39A9490 VA: 0x39A9490 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39A9710 Offset: 0x39A9710 VA: 0x39A9710
	public void SetData(StoreDesc storeDesc, Action<UIHudUGCPremiumCardItemController> selectedCallback) { }

	// RVA: 0x39A994C Offset: 0x39A994C VA: 0x39A994C
	public void RefreshVipControlDesc() { }

	// RVA: 0x39A9C68 Offset: 0x39A9C68 VA: 0x39A9C68
	public StoreDesc GetStoreDesc() { }

	// RVA: 0x39A9CC8 Offset: 0x39A9CC8 VA: 0x39A9CC8
	public CSSharedItemData GetItemData() { }

	// RVA: 0x39A9D28 Offset: 0x39A9D28 VA: 0x39A9D28
	public uint GetItemID() { }

	// RVA: 0x39A9D90 Offset: 0x39A9D90 VA: 0x39A9D90
	public ResourceID GetBigIcon() { }

	// RVA: 0x39A9B84 Offset: 0x39A9B84 VA: 0x39A9B84
	public string GetName() { }

	// RVA: 0x39A9E70 Offset: 0x39A9E70 VA: 0x39A9E70
	public CSSharedItemDataManager.ItemSubType GetCardType() { }

	// RVA: 0x39A9894 Offset: 0x39A9894 VA: 0x39A9894
	public uint GetRealPrice() { }

	// RVA: 0x39A9EDC Offset: 0x39A9EDC VA: 0x39A9EDC
	private void OnClickItem() { }

	// RVA: 0x39A9F80 Offset: 0x39A9F80 VA: 0x39A9F80
	public void .ctor() { }

	// RVA: 0x39AA008 Offset: 0x39AA008 VA: 0x39AA008
	public void <>iFixBaseProxy_OnUIInit() { }
}
