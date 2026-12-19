// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UICommonSettingDragableSliderItemController : UICommonSettingDragableItemBaseController // TypeDefIndex: 20236
{

	// Fields
	private UICommonSettingDragableSliderItemView m_View; // 0xD8
	private CommonSettingDragableSliderItemData m_Data; // 0xE0

	// Methods

	// RVA: 0x2FC1B44 Offset: 0x2FC1B44 VA: 0x2FC1B44
	public static ResourceID GetResourceID() { }

	// RVA: 0x2FC1BF0 Offset: 0x2FC1BF0 VA: 0x2FC1BF0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2FC2000 Offset: 0x2FC2000 VA: 0x2FC2000 Slot: 61
	public override void RefreshContent() { }

	// RVA: 0x2FC2064 Offset: 0x2FC2064 VA: 0x2FC2064
	public void SetViewData(CommonSettingDragableSliderItemData data, ICommonSettingDragParent settingParent) { }

	// RVA: 0x2FC2220 Offset: 0x2FC2220 VA: 0x2FC2220
	private void OnSliderChange() { }

	// RVA: 0x2FC253C Offset: 0x2FC253C VA: 0x2FC253C
	private void OnSliderIncrease() { }

	// RVA: 0x2FC263C Offset: 0x2FC263C VA: 0x2FC263C
	private void OnSliderDecrease() { }

	// RVA: 0x2FC2170 Offset: 0x2FC2170 VA: 0x2FC2170
	private float GetSliderValueFromSetting() { }

	// RVA: 0x2FC23B0 Offset: 0x2FC23B0 VA: 0x2FC23B0
	private float GetSettingValueFromSlider(float sliderValue) { }

	// RVA: 0x2FC273C Offset: 0x2FC273C VA: 0x2FC273C Slot: 65
	public override void UpdateHighLightState(uint itemId, bool up = false) { }

	// RVA: 0x2FC2854 Offset: 0x2FC2854 VA: 0x2FC2854 Slot: 66
	public override void ResetHighLightState() { }

	// RVA: 0x2FC28F0 Offset: 0x2FC28F0 VA: 0x2FC28F0
	public void .ctor() { }

	// RVA: 0x2FC28F8 Offset: 0x2FC28F8 VA: 0x2FC28F8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2FC2900 Offset: 0x2FC2900 VA: 0x2FC2900
	public void <>iFixBaseProxy_RefreshContent() { }

	// RVA: 0x2FC2908 Offset: 0x2FC2908 VA: 0x2FC2908
	public void <>iFixBaseProxy_UpdateHighLightState(uint P0, bool P1) { }

	// RVA: 0x2FC2910 Offset: 0x2FC2910 VA: 0x2FC2910
	public void <>iFixBaseProxy_ResetHighLightState() { }
}
