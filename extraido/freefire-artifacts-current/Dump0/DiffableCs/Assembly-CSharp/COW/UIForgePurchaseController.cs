// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIForgePurchaseController : UIMallPurchaseBaseController // TypeDefIndex: 20476
{

	// Fields
	private ChestSpecialExchangeDesc m_ExchangeDesc; // 0x150
	private Dictionary<int, UISprite> m_ExchangeMaterial; // 0x158
	private Dictionary<int, UILabel> m_ExchangeMaterialCount; // 0x160

	// Properties
	protected override int ItemCount { get; set; }

	// Methods

	// RVA: 0x30B6DC8 Offset: 0x30B6DC8 VA: 0x30B6DC8
	public static ResourceID GetResourceID() { }

	// RVA: 0x30B6E74 Offset: 0x30B6E74 VA: 0x30B6E74 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30B7188 Offset: 0x30B7188 VA: 0x30B7188 Slot: 81
	protected override int get_ItemCount() { }

	// RVA: 0x30B71E8 Offset: 0x30B71E8 VA: 0x30B71E8 Slot: 82
	protected override void set_ItemCount(int value) { }

	// RVA: 0x30B752C Offset: 0x30B752C VA: 0x30B752C
	private void OnExchangeBtnClick() { }

	// RVA: 0x30B7720 Offset: 0x30B7720 VA: 0x30B7720
	private bool IsCostEnought() { }

	// RVA: 0x30B6FD8 Offset: 0x30B6FD8 VA: 0x30B6FD8
	private void InitMaterialDict() { }

	// RVA: 0x30B79AC Offset: 0x30B79AC VA: 0x30B79AC
	public void RefreshData(ChestSpecialExchangeDesc exchangeDesc, bool showModifyCountContainer = false) { }

	// RVA: 0x30B7290 Offset: 0x30B7290 VA: 0x30B7290
	private void SetExchangItem() { }

	// RVA: 0x30B7EB8 Offset: 0x30B7EB8 VA: 0x30B7EB8
	protected void SetExchangeIcon(UISprite sprite, uint itemID) { }

	// RVA: 0x30B7FF4 Offset: 0x30B7FF4 VA: 0x30B7FF4
	public void .ctor() { }

	// RVA: 0x30B7FFC Offset: 0x30B7FFC VA: 0x30B7FFC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30B8004 Offset: 0x30B8004 VA: 0x30B8004
	public int <>iFixBaseProxy_get_ItemCount() { }

	// RVA: 0x30B800C Offset: 0x30B800C VA: 0x30B800C
	public void <>iFixBaseProxy_set_ItemCount(int P0) { }
}
