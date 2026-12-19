// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIInGameSliderSettingItemController : UICommonSettingSliderItemController // TypeDefIndex: 22393
{

	// Fields
	protected InGameSettingItemDataSlider m_SliderData; // 0xC0
	private uint m_MainType; // 0xC8
	private uint m_SubType; // 0xCC

	// Properties
	public uint MainType { get; }
	public uint SubType { get; }
	public uint TypeID { get; }

	// Methods

	// RVA: 0x3A9E1F8 Offset: 0x3A9E1F8 VA: 0x3A9E1F8
	public uint get_MainType() { }

	// RVA: 0x3A9E258 Offset: 0x3A9E258 VA: 0x3A9E258
	public uint get_SubType() { }

	// RVA: 0x3A9E2B8 Offset: 0x3A9E2B8 VA: 0x3A9E2B8
	public uint get_TypeID() { }

	// RVA: 0x3A9E3BC Offset: 0x3A9E3BC VA: 0x3A9E3BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3A9E468 Offset: 0x3A9E468 VA: 0x3A9E468 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3A9E544 Offset: 0x3A9E544 VA: 0x3A9E544 Slot: 56
	public override void SetViewData(CommonSettingItemDataBase baseData, int type) { }

	// RVA: 0x3A9E9E4 Offset: 0x3A9E9E4 VA: 0x3A9E9E4 Slot: 60
	protected override void UpdateWidgetBounds() { }

	// RVA: 0x3A9EAD8 Offset: 0x3A9EAD8 VA: 0x3A9EAD8
	private void OnSliderClick() { }

	// RVA: 0x3A9EBA8 Offset: 0x3A9EBA8 VA: 0x3A9EBA8
	private void OnInGameSettingItemClicked(uint id, uint state) { }

	// RVA: 0x3A9ECD0 Offset: 0x3A9ECD0 VA: 0x3A9ECD0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3A9ECD8 Offset: 0x3A9ECD8 VA: 0x3A9ECD8
	private void <SetViewData>b__11_0() { }

	[CompilerGenerated]
	// RVA: 0x3A9ECDC Offset: 0x3A9ECDC VA: 0x3A9ECDC
	private void <SetViewData>b__11_1() { }

	// RVA: 0x3A9ECE0 Offset: 0x3A9ECE0 VA: 0x3A9ECE0
	public void <>iFixBaseProxy_SetViewData(CommonSettingItemDataBase P0, int P1) { }

	// RVA: 0x3A9ECE8 Offset: 0x3A9ECE8 VA: 0x3A9ECE8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3A9ECF0 Offset: 0x3A9ECF0 VA: 0x3A9ECF0
	public void <>iFixBaseProxy_UpdateWidgetBounds() { }
}
