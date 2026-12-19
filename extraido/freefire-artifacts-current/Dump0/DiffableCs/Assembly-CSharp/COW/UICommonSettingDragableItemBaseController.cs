// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UICommonSettingDragableItemBaseController : UIBaseController, ICommonSettingDragItem // TypeDefIndex: 19062
{

	// Fields
	private CommonSettingDragableItemBaseData m_Data; // 0xB0
	protected UICommonSettingDragableItemBaseView m_BaseView; // 0xB8
	private ICommonSettingDragParent m_Parent; // 0xC0
	protected uint m_ItemId; // 0xC8
	protected uint m_ItemType; // 0xCC
	protected float DarkAlpha; // 0xD0
	private bool m_NeedAdjust; // 0xD4

	// Methods

	// RVA: 0x2A077B4 Offset: 0x2A077B4 VA: 0x2A077B4 Slot: 59
	public virtual void SetBaseView(ICommonSettingDragParent settingParent) { }

	// RVA: 0x2A08054 Offset: 0x2A08054 VA: 0x2A08054 Slot: 60
	protected virtual void SetViewData(CommonSettingDragableItemBaseData data, ICommonSettingDragParent settingParent) { }

	// RVA: 0x2A082A8 Offset: 0x2A082A8 VA: 0x2A082A8 Slot: 61
	public virtual void RefreshContent() { }

	// RVA: 0x2A08304 Offset: 0x2A08304 VA: 0x2A08304
	private void OnTipBtnClick() { }

	// RVA: 0x2A084E8 Offset: 0x2A084E8 VA: 0x2A084E8 Slot: 62
	public virtual void SetItemNoninteractable() { }

	// RVA: 0x2A086B4 Offset: 0x2A086B4 VA: 0x2A086B4 Slot: 63
	public virtual void SetDraggingUI() { }

	// RVA: 0x2A087A0 Offset: 0x2A087A0 VA: 0x2A087A0 Slot: 64
	public virtual void SetDraggedUI(bool showDragged) { }

	// RVA: 0x2A088D0 Offset: 0x2A088D0 VA: 0x2A088D0 Slot: 65
	public virtual void UpdateHighLightState(uint itemId, bool up = false) { }

	// RVA: 0x2A08948 Offset: 0x2A08948 VA: 0x2A08948 Slot: 66
	public virtual void ResetHighLightState() { }

	// RVA: 0x2A08ABC Offset: 0x2A08ABC VA: 0x2A08ABC Slot: 67
	public virtual int GetWidgetWidth() { }

	// RVA: 0x2A08BA4 Offset: 0x2A08BA4 VA: 0x2A08BA4 Slot: 68
	public virtual uint GetItemId() { }

	// RVA: 0x2A08C04 Offset: 0x2A08C04 VA: 0x2A08C04 Slot: 69
	public virtual uint GetItemType() { }

	// RVA: 0x2A08C64 Offset: 0x2A08C64 VA: 0x2A08C64
	public void .ctor() { }
}
