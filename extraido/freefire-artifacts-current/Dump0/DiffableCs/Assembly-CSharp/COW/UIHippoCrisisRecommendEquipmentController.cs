// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisRecommendEquipmentController : UIBaseController // TypeDefIndex: 16975
{

	// Fields
	private UIHippoCrisisRecommendEquipmentView m_View; // 0xB0
	private List<HippoCrisisPreSetData> m_Datas; // 0xB8
	private uint m_PresetId; // 0xC0
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0xC8
	private UIHippoCrisisRecommendWeaponItemController m_WeaponCtrl; // 0xD0
	private UIHippoCrisisRecommendEquipmentItemController m_HelmetCtrl; // 0xD8
	private UIHippoCrisisRecommendEquipmentItemController m_VestCtrl; // 0xE0
	private UIHippoCrisisRecommendEquipmentItemController m_BagCtrl; // 0xE8
	private UIHippoCrisisRecommendEquipmentItemController m_SkillChipCtrl; // 0xF0
	private List<UIHippoCrisisInventoryItemController> m_ConsumablesCtrls; // 0xF8
	private bool m_IsFree; // 0x100
	private uint m_TotalWeight; // 0x104
	private uint m_ComsumablesTotalWeight; // 0x108
	private uint m_TotalPrice; // 0x10C
	private uint m_OriginalTotalPrice; // 0x110
	private uint m_MaxItemWeight; // 0x114
	private bool m_IsBestOwnedEquipment; // 0x118
	private IHippoCrisisBackPackItemUIData m_BestWeapon; // 0x120
	private List<IHippoCrisisBackPackItemUIData> m_NeedAddAttacgments; // 0x128

	// Methods

	// RVA: 0x2032E80 Offset: 0x2032E80 VA: 0x2032E80
	public static ResourceID GetResourceID() { }

	// RVA: 0x2032F2C Offset: 0x2032F2C VA: 0x2032F2C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2033204 Offset: 0x2033204 VA: 0x2033204 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2033268 Offset: 0x2033268 VA: 0x2033268
	public void SetViewData(List<HippoCrisisPreSetData> datas) { }

	// RVA: 0x2034D64 Offset: 0x2034D64 VA: 0x2034D64
	public void SetViewDataBestEquipment() { }

	// RVA: 0x203630C Offset: 0x203630C VA: 0x203630C
	public void StartGuide() { }

	// RVA: 0x20364F0 Offset: 0x20364F0 VA: 0x20364F0
	public void SetViewDataFree() { }

	// RVA: 0x20338B8 Offset: 0x20338B8 VA: 0x20338B8
	private void OpenEquipItems() { }

	// RVA: 0x2034A48 Offset: 0x2034A48 VA: 0x2034A48
	private void ShowConsumables(HippoCrisisPreSetData data, int index) { }

	// RVA: 0x20340E0 Offset: 0x20340E0 VA: 0x20340E0
	private void RefreshOwnedAndStoreInfo() { }

	// RVA: 0x20367B4 Offset: 0x20367B4 VA: 0x20367B4
	private void OnBuyBtnClick() { }

	// RVA: 0x2036814 Offset: 0x2036814 VA: 0x2036814
	private void RequestPurchase() { }

	// RVA: 0x2036ED8 Offset: 0x2036ED8 VA: 0x2036ED8
	public void .ctor() { }

	// RVA: 0x2036F90 Offset: 0x2036F90 VA: 0x2036F90
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2036F98 Offset: 0x2036F98 VA: 0x2036F98
	public void <>iFixBaseProxy_OnUIDestory() { }
}
