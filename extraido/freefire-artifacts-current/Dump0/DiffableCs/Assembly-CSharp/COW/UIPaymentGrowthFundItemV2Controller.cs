// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentGrowthFundItemV2Controller : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 17623
{

	// Fields
	private UIPaymentGrowthFundItemV2View m_View; // 0xC8
	private PayBundleWindowDesc m_Data; // 0xD0
	private LevelUpPassDesc m_LevelUpPassDesc; // 0xD8
	private UIModelPayment m_ModelPayment; // 0xE0
	private PlayLevelInfo m_Info; // 0xE8
	private EGrowthFundV2ButtonState m_BtnState; // 0xF0
	private List<UIPaymentGrowthFundItemV2ContentItemController> m_GridItemControllers; // 0xF8
	private Transform[] m_ItemRoots; // 0x100
	private bool m_HasSetPrice; // 0x108
	private const int MAX_ITEM = 3;

	// Methods

	// RVA: 0x238F950 Offset: 0x238F950 VA: 0x238F950
	public static ResourceID GetResourceID() { }

	// RVA: 0x238F9FC Offset: 0x238F9FC VA: 0x238F9FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x238FF74 Offset: 0x238FF74 VA: 0x238FF74 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x23901C4 Offset: 0x23901C4 VA: 0x23901C4 Slot: 65
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x23902A4 Offset: 0x23902A4 VA: 0x23902A4 Slot: 64
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x238F8B8 Offset: 0x238F8B8 VA: 0x238F8B8
	public uint GetBundleId() { }

	// RVA: 0x2390C24 Offset: 0x2390C24 VA: 0x2390C24
	public void PlayUnlockVFX() { }

	// RVA: 0x2390144 Offset: 0x2390144 VA: 0x2390144
	private void UpdateContents() { }

	// RVA: 0x2390C98 Offset: 0x2390C98 VA: 0x2390C98
	private void RefreshProgressBar() { }

	// RVA: 0x2391018 Offset: 0x2391018 VA: 0x2391018
	private void RefreshGrowthFundInfo() { }

	// RVA: 0x2391224 Offset: 0x2391224 VA: 0x2391224
	private void RefreshBundle() { }

	// RVA: 0x23917B0 Offset: 0x23917B0 VA: 0x23917B0
	private void UpdateItemControllers(List<BundleShowData> bundleShowDataList) { }

	// RVA: 0x23926B4 Offset: 0x23926B4 VA: 0x23926B4
	private void ResetItemController() { }

	// RVA: 0x2390434 Offset: 0x2390434 VA: 0x2390434
	private void RefreshButtonView() { }

	// RVA: 0x23928D8 Offset: 0x23928D8 VA: 0x23928D8
	private EGrowthFundV2ButtonState GetButtonState() { }

	// RVA: 0x23908C8 Offset: 0x23908C8 VA: 0x23908C8
	private void RefreshPrice() { }

	// RVA: 0x2392768 Offset: 0x2392768 VA: 0x2392768
	private void InitView() { }

	// RVA: 0x2392F64 Offset: 0x2392F64 VA: 0x2392F64
	private void OnPurchaseBtnClick() { }

	// RVA: 0x2392FE4 Offset: 0x2392FE4 VA: 0x2392FE4
	private void OnLockBtnClick() { }

	// RVA: 0x238FE24 Offset: 0x238FE24 VA: 0x238FE24
	private void RefreshCDN() { }

	// RVA: 0x23931A8 Offset: 0x23931A8 VA: 0x23931A8
	public void .ctor() { }

	// RVA: 0x2393234 Offset: 0x2393234 VA: 0x2393234
	public void <>iFixBaseProxy_OnUIInit() { }
}
