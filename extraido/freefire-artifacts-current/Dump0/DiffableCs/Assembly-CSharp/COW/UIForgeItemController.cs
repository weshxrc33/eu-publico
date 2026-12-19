// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIForgeItemController : UIEasyListItemController // TypeDefIndex: 20475
{

	// Fields
	private ChestSpecialExchangeDesc m_Info; // 0xC8
	private UIForgeItemView m_View; // 0xD0
	private CSSharedItemData m_ItemData; // 0xD8
	private uint m_Id; // 0xE0
	private UIModelMall m_ModelMall; // 0xE8
	private ShowBoostAvatarParams m_ShowBoostAvatarParams; // 0xF0
	private List<UISprite> m_Materials; // 0xF8
	private List<UILabel> m_MaterialsCnt; // 0x100
	private bool m_ShowAvatar; // 0x108
	private int PriceBGExtraWidth; // 0x10C
	private int PriceBGMinWidth; // 0x110
	private UIForgeController m_ForgeController; // 0x118

	// Methods

	// RVA: 0x30B5178 Offset: 0x30B5178 VA: 0x30B5178
	public static ResourceID GetResourceID() { }

	// RVA: 0x30B5224 Offset: 0x30B5224 VA: 0x30B5224 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30B5760 Offset: 0x30B5760 VA: 0x30B5760 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x30B59EC Offset: 0x30B59EC VA: 0x30B59EC Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x30B5A6C Offset: 0x30B5A6C VA: 0x30B5A6C
	private void HideGameObject() { }

	// RVA: 0x30B5C58 Offset: 0x30B5C58 VA: 0x30B5C58 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x30B5F9C Offset: 0x30B5F9C VA: 0x30B5F9C
	private void RefreshView() { }

	// RVA: 0x30B6038 Offset: 0x30B6038 VA: 0x30B6038
	private void RefreshCDNImage() { }

	// RVA: 0x30B61D8 Offset: 0x30B61D8 VA: 0x30B61D8
	private void RefreshVFX() { }

	// RVA: 0x30B63EC Offset: 0x30B63EC VA: 0x30B63EC
	private void RefreshOwnedTitle() { }

	// RVA: 0x30B64C8 Offset: 0x30B64C8 VA: 0x30B64C8
	private void RefreshPriceContainer() { }

	// RVA: 0x30B6C60 Offset: 0x30B6C60 VA: 0x30B6C60
	private void OnEnable() { }

	// RVA: 0x30B6B3C Offset: 0x30B6B3C VA: 0x30B6B3C
	private void RefreshPriceTable() { }

	// RVA: 0x30B6890 Offset: 0x30B6890 VA: 0x30B6890
	private void RefreshBigAwardIcon() { }

	// RVA: 0x30B6A48 Offset: 0x30B6A48 VA: 0x30B6A48
	private void RefreshDuration() { }

	// RVA: 0x30B54B8 Offset: 0x30B54B8 VA: 0x30B54B8
	private void InitMaterial() { }

	// RVA: 0x30B5ED0 Offset: 0x30B5ED0 VA: 0x30B5ED0
	private void InitItemData(uint itemID, uint id) { }

	// RVA: 0x30B6CC0 Offset: 0x30B6CC0 VA: 0x30B6CC0
	public void .ctor() { }

	// RVA: 0x30B6DB0 Offset: 0x30B6DB0 VA: 0x30B6DB0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30B6DB8 Offset: 0x30B6DB8 VA: 0x30B6DB8
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x30B6DC0 Offset: 0x30B6DC0 VA: 0x30B6DC0
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
