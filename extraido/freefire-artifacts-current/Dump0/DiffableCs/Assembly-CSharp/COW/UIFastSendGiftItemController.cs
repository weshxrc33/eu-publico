// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFastSendGiftItemController : UIMallItemBaseController // TypeDefIndex: 20462
{

	// Fields
	private UIFastSendGiftItemView m_View; // 0x288
	private UIStandardItemMAXBController m_MAXBController; // 0x290
	private UIStandardItemMAXCPriceController m_ItemPriceController; // 0x298
	private GiftItem m_GiftItem; // 0x2A0
	private float m_ItemSize; // 0x2A8
	private bool m_IsInGame; // 0x2AC
	private EGiftItemType m_GiftItemType; // 0x2B0
	private bool m_IsPlayPriceAnim; // 0x2B4
	private uint m_Quality; // 0x2B8

	// Methods

	// RVA: 0x30A9658 Offset: 0x30A9658 VA: 0x30A9658
	public static ResourceID GetResourceID() { }

	// RVA: 0x30A9704 Offset: 0x30A9704 VA: 0x30A9704 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30A9F5C Offset: 0x30A9F5C VA: 0x30A9F5C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x30AA07C Offset: 0x30AA07C VA: 0x30AA07C Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x30AA184 Offset: 0x30AA184 VA: 0x30AA184 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x30A88C8 Offset: 0x30A88C8 VA: 0x30A88C8
	public void IsIngame(bool isIngame = false) { }

	// RVA: 0x30AA25C Offset: 0x30AA25C VA: 0x30AA25C
	public void RefreshData() { }

	// RVA: 0x30AAC40 Offset: 0x30AAC40 VA: 0x30AAC40
	public void AdjustScale(float size) { }

	// RVA: 0x30AACB4 Offset: 0x30AACB4 VA: 0x30AACB4 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x30AAF60 Offset: 0x30AAF60 VA: 0x30AAF60
	private void RefreshPrimeItemBG() { }

	// RVA: 0x30A9A24 Offset: 0x30A9A24 VA: 0x30A9A24
	private void InitCommonWidget() { }

	// RVA: 0x30AAEF8 Offset: 0x30AAEF8 VA: 0x30AAEF8
	public void SetGiftItemType(EGiftItemType type) { }

	// RVA: 0x30AB13C Offset: 0x30AB13C VA: 0x30AB13C
	private void OnFastSendGiftItemClick(uint id, int value1) { }

	// RVA: 0x30AB1EC Offset: 0x30AB1EC VA: 0x30AB1EC Slot: 67
	public override void SetHighLightBGState(bool show) { }

	// RVA: 0x30AB260 Offset: 0x30AB260 VA: 0x30AB260 Slot: 68
	protected override bool CanShowDiscountTag() { }

	// RVA: 0x30AA710 Offset: 0x30AA710 VA: 0x30AA710
	private void SetPriceLabel(uint gemsPrice, uint coinsPrice, uint discountGemsPrice) { }

	// RVA: 0x30A9C84 Offset: 0x30A9C84 VA: 0x30A9C84
	private void SetParentWidget() { }

	// RVA: 0x30AB308 Offset: 0x30AB308 VA: 0x30AB308
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x30AB318 Offset: 0x30AB318 VA: 0x30AB318
	private void <SetViewData>b__17_0() { }

	// RVA: 0x30AB4D8 Offset: 0x30AB4D8 VA: 0x30AB4D8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30AB4E0 Offset: 0x30AB4E0 VA: 0x30AB4E0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x30AB4E8 Offset: 0x30AB4E8 VA: 0x30AB4E8
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x30AB4F0 Offset: 0x30AB4F0 VA: 0x30AB4F0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x30AB4F8 Offset: 0x30AB4F8 VA: 0x30AB4F8
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }

	// RVA: 0x30AB500 Offset: 0x30AB500 VA: 0x30AB500
	public void <>iFixBaseProxy_SetHighLightBGState(bool P0) { }

	// RVA: 0x30AB508 Offset: 0x30AB508 VA: 0x30AB508
	public bool <>iFixBaseProxy_CanShowDiscountTag() { }
}
