// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWeaponProficiencyPickItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 23825
{

	// Fields
	private UIWeaponProficiencyPickItemView m_View; // 0xC8
	private uint m_WeaponId; // 0xD0
	private UIModelWeaponProficiency m_ModelWeaponProficiency; // 0xD8
	private int m_SpriteWeaponWidth; // 0xE0
	private int m_SpriteWeaponHeight; // 0xE4

	// Methods

	// RVA: 0x412C094 Offset: 0x412C094 VA: 0x412C094
	public static ResourceID GetResourceID() { }

	// RVA: 0x412C140 Offset: 0x412C140 VA: 0x412C140 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x412C19C Offset: 0x412C19C VA: 0x412C19C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x412C4A8 Offset: 0x412C4A8 VA: 0x412C4A8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x412C50C Offset: 0x412C50C VA: 0x412C50C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x412C5F0 Offset: 0x412C5F0 VA: 0x412C5F0
	private void RefreshView() { }

	// RVA: 0x412CC5C Offset: 0x412CC5C VA: 0x412CC5C
	private void OnChangeToV2Bar(uint changeWeaponId) { }

	// RVA: 0x412CCF8 Offset: 0x412CCF8 VA: 0x412CCF8 Slot: 64
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x412CE54 Offset: 0x412CE54 VA: 0x412CE54 Slot: 65
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x412CB70 Offset: 0x412CB70 VA: 0x412CB70
	private void RefreshRedDot() { }

	// RVA: 0x412CA68 Offset: 0x412CA68 VA: 0x412CA68
	private void RefreshPin() { }

	// RVA: 0x412CEE0 Offset: 0x412CEE0 VA: 0x412CEE0 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x412D008 Offset: 0x412D008 VA: 0x412D008 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x412D0E8 Offset: 0x412D0E8 VA: 0x412D0E8
	public void .ctor() { }

	// RVA: 0x412D0F0 Offset: 0x412D0F0 VA: 0x412D0F0
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x412D16C Offset: 0x412D16C VA: 0x412D16C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x412D174 Offset: 0x412D174 VA: 0x412D174
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x412D17C Offset: 0x412D17C VA: 0x412D17C
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x412D184 Offset: 0x412D184 VA: 0x412D184
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
