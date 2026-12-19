// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UICommonSettingDragableItemController : UICommonSettingDragableItemBaseController // TypeDefIndex: 19064
{

	// Fields
	private UICommonSettingDragableItemView m_View; // 0xD8
	private CommonSettingDragableItemData m_Data; // 0xE0
	private List<CommonSettingToggleItem> m_Toggles; // 0xE8
	private List<UICommonSettingDragableSliderItemController> m_Sliders; // 0xF0
	private int SubitemHeight; // 0xF8

	// Methods

	// RVA: 0x2A08CF4 Offset: 0x2A08CF4 VA: 0x2A08CF4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A08DA0 Offset: 0x2A08DA0 VA: 0x2A08DA0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A09224 Offset: 0x2A09224 VA: 0x2A09224 Slot: 61
	public override void RefreshContent() { }

	// RVA: 0x2A09348 Offset: 0x2A09348 VA: 0x2A09348
	public void SetViewData(CommonSettingDragableItemData itemData, ICommonSettingDragParent settingParent) { }

	// RVA: 0x2A09A94 Offset: 0x2A09A94 VA: 0x2A09A94
	public void ShowDragDropBtn(bool show) { }

	// RVA: 0x2A09B1C Offset: 0x2A09B1C VA: 0x2A09B1C Slot: 62
	public override void SetItemNoninteractable() { }

	// RVA: 0x2A0959C Offset: 0x2A0959C VA: 0x2A0959C
	private void InitToggleBtns() { }

	// RVA: 0x2A09ED0 Offset: 0x2A09ED0 VA: 0x2A09ED0
	private int GetSelectBtn() { }

	// RVA: 0x2A09BF0 Offset: 0x2A09BF0 VA: 0x2A09BF0
	private void UpdateToggles() { }

	// RVA: 0x2A09FD8 Offset: 0x2A09FD8 VA: 0x2A09FD8
	public void CloseExpandToggle() { }

	// RVA: 0x2A0A25C Offset: 0x2A0A25C VA: 0x2A0A25C
	public void RefreshExpandToggle() { }

	// RVA: 0x2A0A404 Offset: 0x2A0A404 VA: 0x2A0A404
	private void OnExpandToggleBtnChange() { }

	// RVA: 0x2A0A5C0 Offset: 0x2A0A5C0 VA: 0x2A0A5C0
	private void OpenMenuItemControllers() { }

	// RVA: 0x2A0A07C Offset: 0x2A0A07C VA: 0x2A0A07C
	private void CloseMenuItemControllers() { }

	// RVA: 0x2A0AA10 Offset: 0x2A0AA10 VA: 0x2A0AA10 Slot: 65
	public override void UpdateHighLightState(uint itemId, bool up = false) { }

	// RVA: 0x2A0AC84 Offset: 0x2A0AC84 VA: 0x2A0AC84
	public UIWidget GetSubItemDragBounds() { }

	// RVA: 0x2A0ACEC Offset: 0x2A0ACEC VA: 0x2A0ACEC
	public bool IsSubitemExist(uint itemId) { }

	// RVA: 0x2A0AE8C Offset: 0x2A0AE8C VA: 0x2A0AE8C
	public UIBaseController GetSubitemCtrl(uint itemId) { }

	// RVA: 0x2A0B060 Offset: 0x2A0B060 VA: 0x2A0B060
	public GameObject GetDragItem() { }

	// RVA: 0x2A0B0D0 Offset: 0x2A0B0D0 VA: 0x2A0B0D0 Slot: 66
	public override void ResetHighLightState() { }

	// RVA: 0x2A0B2A4 Offset: 0x2A0B2A4 VA: 0x2A0B2A4
	public void .ctor() { }

	// RVA: 0x2A0B3DC Offset: 0x2A0B3DC VA: 0x2A0B3DC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2A0B3E4 Offset: 0x2A0B3E4 VA: 0x2A0B3E4
	public void <>iFixBaseProxy_RefreshContent() { }

	// RVA: 0x2A0B440 Offset: 0x2A0B440 VA: 0x2A0B440
	public void <>iFixBaseProxy_SetItemNoninteractable() { }

	// RVA: 0x2A0B444 Offset: 0x2A0B444 VA: 0x2A0B444
	public void <>iFixBaseProxy_UpdateHighLightState(uint P0, bool P1) { }

	// RVA: 0x2A0B4BC Offset: 0x2A0B4BC VA: 0x2A0B4BC
	public void <>iFixBaseProxy_ResetHighLightState() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 19063
{

	// Fields
	public Action click; // 0x10
	public UICommonSettingDragableItemController <>4__this; // 0x18

	// Methods

	// RVA: 0x2A09BE8 Offset: 0x2A09BE8 VA: 0x2A09BE8
	public void .ctor() { }

	// RVA: 0x2A0B4C0 Offset: 0x2A0B4C0 VA: 0x2A0B4C0
	internal void <InitToggleBtns>b__0() { }
}
