// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2ShoppingMallItemController : UIMallV2ItemBaseController, UITable2.IUITable2Item // TypeDefIndex: 17735
{

	// Fields
	protected CSSharedItemData m_ItemData; // 0x290
	protected UIModelShoppingMall m_ModelShoppingMall; // 0x298
	private UIModelVeteran m_ModelVeteran; // 0x2A0
	private ShoppingMallScreenDesc m_ShoppingMallItemData; // 0x2A8
	private Nullable<uint> m_IsSelectIndex; // 0x2B0
	private UIMallV2ShoppingMallItemView m_View; // 0x2B8

	// Methods

	// RVA: 0x241254C Offset: 0x241254C VA: 0x241254C
	public static ResourceID GetResourceID() { }

	// RVA: 0x24125F8 Offset: 0x24125F8 VA: 0x24125F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2412840 Offset: 0x2412840 VA: 0x2412840 Slot: 64
	protected override void SendItemClickEvent() { }

	// RVA: 0x2412BEC Offset: 0x2412BEC VA: 0x2412BEC Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x241023C Offset: 0x241023C VA: 0x241023C
	public void SelectItemByContainerSelect() { }

	// RVA: 0x2412EF4 Offset: 0x2412EF4 VA: 0x2412EF4 Slot: 79
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x2412F9C Offset: 0x2412F9C VA: 0x2412F9C Slot: 80
	public void SetPosition(Vector2 position) { }

	// RVA: 0x2413034 Offset: 0x2413034 VA: 0x2413034 Slot: 81
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x2412DEC Offset: 0x2412DEC VA: 0x2412DEC
	private void ShowCDNBG(string URL) { }

	// RVA: 0x241088C Offset: 0x241088C VA: 0x241088C
	public void SetHighLightState(bool state) { }

	// RVA: 0x2410908 Offset: 0x2410908 VA: 0x2410908
	public void SetSelectState(Nullable<uint> state) { }

	// RVA: 0x2410970 Offset: 0x2410970 VA: 0x2410970
	public Nullable<uint> GetItemSelectState() { }

	// RVA: 0x24130CC Offset: 0x24130CC VA: 0x24130CC
	public void .ctor() { }

	// RVA: 0x24130D4 Offset: 0x24130D4 VA: 0x24130D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x24130DC Offset: 0x24130DC VA: 0x24130DC
	public void <>iFixBaseProxy_SendItemClickEvent() { }

	// RVA: 0x24130E4 Offset: 0x24130E4 VA: 0x24130E4
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }
}
