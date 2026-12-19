// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIStandardItemMAXCController : UIEasyListItemController // TypeDefIndex: 19225
{

	// Fields
	public UIStandardItemMAXCView m_View; // 0xC8
	protected BaseItemInfo m_BaseItemInfo; // 0xD0
	private bool m_CanNotEquipTitleForAvartar; // 0xD8
	public bool ForceFullScreenPreview; // 0xD9
	private bool m_CanNotEquipTitleCustomize; // 0xDA
	private bool m_IsNoBGItem; // 0xDB
	private static string CanNotEquipTitle_NOT_HEADADDITIVE; // 0x0
	private static string CanNotEquipTitle_UNABLE_EQUIP; // 0x8

	// Methods

	// RVA: 0x2AF80EC Offset: 0x2AF80EC VA: 0x2AF80EC Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x2AF818C Offset: 0x2AF818C VA: 0x2AF818C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2AF8238 Offset: 0x2AF8238 VA: 0x2AF8238 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2AEB458 Offset: 0x2AEB458 VA: 0x2AEB458
	public void SetData(BaseItemInfo newItemInfo) { }

	// RVA: 0x2AF8878 Offset: 0x2AF8878 VA: 0x2AF8878
	public void SetBtnClickEvent(EventDelegate.Callback callback) { }

	// RVA: 0x2AEB1EC Offset: 0x2AEB1EC VA: 0x2AEB1EC
	public void SetNoBGItem(bool isNoBGItem) { }

	// RVA: 0x2AF897C Offset: 0x2AF897C VA: 0x2AF897C Slot: 64
	public virtual void SetQualityBG() { }

	// RVA: 0x2AF8AB0 Offset: 0x2AF8AB0 VA: 0x2AF8AB0
	public void SetBtnState(bool enable) { }

	// RVA: 0x2AF867C Offset: 0x2AF867C VA: 0x2AF867C
	public void SetClaimedState(bool show) { }

	// RVA: 0x2AF8B2C Offset: 0x2AF8B2C VA: 0x2AF8B2C
	public void SetOwnedState(bool show) { }

	// RVA: 0x2AF8774 Offset: 0x2AF8774 VA: 0x2AF8774
	public void SetHighLightState(bool show) { }

	// RVA: 0x2AF8BA8 Offset: 0x2AF8BA8 VA: 0x2AF8BA8
	public GameObject GetHighLight() { }

	// RVA: 0x2AF86F8 Offset: 0x2AF86F8 VA: 0x2AF86F8
	public void SetGreyBGState(bool show) { }

	// RVA: 0x2AF87F0 Offset: 0x2AF87F0 VA: 0x2AF87F0
	public void SetBundleTag() { }

	// RVA: 0x2AF8C10 Offset: 0x2AF8C10 VA: 0x2AF8C10 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2AF8D64 Offset: 0x2AF8D64 VA: 0x2AF8D64
	public BaseItemView2 GetBaseInfoView() { }

	// RVA: 0x2AF8DCC Offset: 0x2AF8DCC VA: 0x2AF8DCC
	public void .ctor() { }

	// RVA: 0x2AF8DD4 Offset: 0x2AF8DD4 VA: 0x2AF8DD4
	private static void .cctor() { }

	// RVA: 0x2AF8E64 Offset: 0x2AF8E64 VA: 0x2AF8E64
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x2AF8EE0 Offset: 0x2AF8EE0 VA: 0x2AF8EE0
	public void <>iFixBaseProxy_OnUIInit() { }
}
