// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIStandardItemWeaponController : UIEasyListItemController // TypeDefIndex: 19233
{

	// Fields
	public UIStandardItemWeaponView m_View; // 0xC8
	protected BaseItemInfo m_BaseItemInfo; // 0xD0
	private bool m_CanNotEquipTitleForAvartar; // 0xD8
	public bool ForceFullScreenPreview; // 0xD9
	private bool m_CanNotEquipTitleCustomize; // 0xDA
	private static string CanNotEquipTitle_NOT_HEADADDITIVE; // 0x0
	private static string CanNotEquipTitle_UNABLE_EQUIP; // 0x8
	private List<UIMallWeaponPropertyItemController> m_WeaponPropertyItemsList; // 0xE0
	private List<WeaponScoreName> m_WeaponPropertyDetailList; // 0xE8

	// Methods

	// RVA: 0x2AFDBF0 Offset: 0x2AFDBF0 VA: 0x2AFDBF0 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x2AFDC90 Offset: 0x2AFDC90 VA: 0x2AFDC90
	public static ResourceID GetResourceID() { }

	// RVA: 0x2AFDD3C Offset: 0x2AFDD3C VA: 0x2AFDD3C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2AFE2F4 Offset: 0x2AFE2F4 VA: 0x2AFE2F4
	public void SetData(BaseItemInfo newItemInfo) { }

	// RVA: 0x2AFE474 Offset: 0x2AFE474 VA: 0x2AFE474
	public void RefreshWeaponPropertyScore(uint itemid) { }

	// RVA: 0x2AFECB0 Offset: 0x2AFECB0 VA: 0x2AFECB0
	private static int CompareWeaponScores(SortableWeaponScoreName a, SortableWeaponScoreName b) { }

	// RVA: 0x2AFED28 Offset: 0x2AFED28 VA: 0x2AFED28
	public void SetBtnClickEvent(EventDelegate.Callback callback) { }

	// RVA: 0x2AFEE2C Offset: 0x2AFEE2C VA: 0x2AFEE2C
	public void ShowItemName(bool show) { }

	// RVA: 0x2AFEEA8 Offset: 0x2AFEEA8 VA: 0x2AFEEA8
	public void SetBtnState(bool enable) { }

	// RVA: 0x2AFEF24 Offset: 0x2AFEF24 VA: 0x2AFEF24 Slot: 64
	public virtual void SetQualityBG() { }

	// RVA: 0x2AFE180 Offset: 0x2AFE180 VA: 0x2AFE180
	public void SetClaimedState(bool show) { }

	// RVA: 0x2AFF01C Offset: 0x2AFF01C VA: 0x2AFF01C
	public void SetOwnedState(bool show) { }

	// RVA: 0x2AFE278 Offset: 0x2AFE278 VA: 0x2AFE278
	public void SetHighLightState(bool show) { }

	// RVA: 0x2AFF098 Offset: 0x2AFF098 VA: 0x2AFF098
	public GameObject GetHighLight() { }

	// RVA: 0x2AFE1FC Offset: 0x2AFE1FC VA: 0x2AFE1FC
	public void SetGreyBGState(bool show) { }

	// RVA: 0x2AFE3E4 Offset: 0x2AFE3E4 VA: 0x2AFE3E4
	public void SetBundleTag() { }

	// RVA: 0x2AFF100 Offset: 0x2AFF100 VA: 0x2AFF100 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2AFF254 Offset: 0x2AFF254 VA: 0x2AFF254
	public MallWeaponItemView GetBaseInfoView() { }

	// RVA: 0x2AFF2BC Offset: 0x2AFF2BC VA: 0x2AFF2BC
	public UISprite GetDescargar() { }

	// RVA: 0x2AFF324 Offset: 0x2AFF324 VA: 0x2AFF324
	public void .ctor() { }

	// RVA: 0x2AFF404 Offset: 0x2AFF404 VA: 0x2AFF404
	private static void .cctor() { }

	// RVA: 0x2AFF494 Offset: 0x2AFF494 VA: 0x2AFF494
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x2AFF510 Offset: 0x2AFF510 VA: 0x2AFF510
	public void <>iFixBaseProxy_OnUIInit() { }
}
