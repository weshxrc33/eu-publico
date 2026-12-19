// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMetropolisVehicleStoreController : UIBaseController, IEasyList // TypeDefIndex: 17998
{

	// Fields
	private UIHudMetropolisVehicleStoreView m_View; // 0xB0
	public UIHudMetropolisVehicleStoreController.ETab m_Tab; // 0xB8
	private FMetroItemData m_SelectData; // 0xC0
	private UIHudMetropolisVehicleStoreController.EActionType m_ActionType; // 0xC8
	private UITimeLabelHelper m_TimeHelper; // 0xD0

	// Methods

	// RVA: 0x2543910 Offset: 0x2543910 VA: 0x2543910
	public static ResourceID GetResourceID() { }

	// RVA: 0x25439BC Offset: 0x25439BC VA: 0x25439BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2544F28 Offset: 0x2544F28 VA: 0x2544F28
	public void Update() { }

	// RVA: 0x2544F90 Offset: 0x2544F90 VA: 0x2544F90 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x25456BC Offset: 0x25456BC VA: 0x25456BC Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x254579C Offset: 0x254579C VA: 0x254579C Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x254580C Offset: 0x254580C VA: 0x254580C
	private void OnClickVehicleTabBtn() { }

	// RVA: 0x2545C34 Offset: 0x2545C34 VA: 0x2545C34
	private void OnClickFlightTabBtn() { }

	// RVA: 0x2545D50 Offset: 0x2545D50 VA: 0x2545D50
	private void OnClickCloseBtn() { }

	// RVA: 0x2545DC4 Offset: 0x2545DC4 VA: 0x2545DC4
	private void OnClickActionBtn() { }

	// RVA: 0x254406C Offset: 0x254406C VA: 0x254406C
	private void RefreshItemList() { }

	// RVA: 0x254507C Offset: 0x254507C VA: 0x254507C
	private void RefreshCallCDTime() { }

	// RVA: 0x25468A8 Offset: 0x25468A8 VA: 0x25468A8
	private void OnShowChangeFaction(int value) { }

	// RVA: 0x2544E5C Offset: 0x2544E5C VA: 0x2544E5C
	private void OnCurCoinChanged(int data) { }

	// RVA: 0x2546910 Offset: 0x2546910 VA: 0x2546910
	private void OnUpdateStore(int itemType) { }

	// RVA: 0x25469A4 Offset: 0x25469A4 VA: 0x25469A4
	private void OnSelectVehicle(FMetroItemData ctx) { }

	// RVA: 0x25467E8 Offset: 0x25467E8 VA: 0x25467E8
	private void OnCallVehicleCDFinish() { }

	// RVA: 0x25447E4 Offset: 0x25447E4 VA: 0x25447E4
	private void RefreshActionType() { }

	// RVA: 0x2544C74 Offset: 0x2544C74 VA: 0x2544C74
	private void RefreshFactionInfo() { }

	// RVA: 0x2545920 Offset: 0x2545920 VA: 0x2545920
	private void RefeshDetailInfo() { }

	// RVA: 0x2546A50 Offset: 0x2546A50 VA: 0x2546A50
	public void SetDetailProperty(UIHudMetropolisVehicleStoreController.EDetailProperty prop, float radio, int index) { }

	// RVA: 0x2546D6C Offset: 0x2546D6C VA: 0x2546D6C
	public static Color GetDetailPropertyColor(UIHudMetropolisVehicleStoreController.EDetailProperty prop) { }

	// RVA: 0x2546BC0 Offset: 0x2546BC0 VA: 0x2546BC0
	public static string GetDetailPropertyName(UIHudMetropolisVehicleStoreController.EDetailProperty prop) { }

	// RVA: 0x2546E78 Offset: 0x2546E78 VA: 0x2546E78
	private int SortVehicleList(FMetroVehicleData vehicle1, FMetroVehicleData vehicle2) { }

	// RVA: 0x2546F9C Offset: 0x2546F9C VA: 0x2546F9C
	private int SortFlightList(FMetroFlightData flight1, FMetroFlightData flight2) { }

	// RVA: 0x25470C0 Offset: 0x25470C0 VA: 0x25470C0
	public void .ctor() { }

	// RVA: 0x2547148 Offset: 0x2547148 VA: 0x2547148
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2547150 Offset: 0x2547150 VA: 0x2547150
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ETab // TypeDefIndex: 17995
{

	// Fields
	public int value__; // 0x0
	public const UIHudMetropolisVehicleStoreController.ETab Vehicle = 0;
	public const UIHudMetropolisVehicleStoreController.ETab Flight = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EActionType // TypeDefIndex: 17996
{

	// Fields
	public int value__; // 0x0
	public const UIHudMetropolisVehicleStoreController.EActionType Select = 0;
	public const UIHudMetropolisVehicleStoreController.EActionType InCD = 1;
	public const UIHudMetropolisVehicleStoreController.EActionType NotEnough = 2;
	public const UIHudMetropolisVehicleStoreController.EActionType Unlock = 3;
	public const UIHudMetropolisVehicleStoreController.EActionType Obtain = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDetailProperty // TypeDefIndex: 17997
{

	// Fields
	public int value__; // 0x0
	public const UIHudMetropolisVehicleStoreController.EDetailProperty None = 0;
	public const UIHudMetropolisVehicleStoreController.EDetailProperty Vehicle_Speed = 1;
	public const UIHudMetropolisVehicleStoreController.EDetailProperty Vehicle_Vitality = 2;
	public const UIHudMetropolisVehicleStoreController.EDetailProperty Flight_HSpeed = 3;
	public const UIHudMetropolisVehicleStoreController.EDetailProperty Flight_VSpeed = 4;
}
