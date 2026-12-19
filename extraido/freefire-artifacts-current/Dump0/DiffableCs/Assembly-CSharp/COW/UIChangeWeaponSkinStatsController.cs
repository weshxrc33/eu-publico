// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIChangeWeaponSkinStatsController : UIBaseController // TypeDefIndex: 19964
{

	// Fields
	private UIChangeWeaponSkinStatsView m_View; // 0xB0
	private uint m_ItemID; // 0xB8
	public LLLCJOGLEBG Config; // 0xC0
	public LLLCJOGLEBG NextSkinData; // 0xC8
	public LLLCJOGLEBG ThirdSkinData; // 0xD0
	private EWeaponSkinAppearance m_CurrentState; // 0xD8
	private Action m_FirstBtnClickCallback; // 0xE0
	private Action m_SecondBtnClickCallback; // 0xE8
	private Action m_ThirdBtnClickCallback; // 0xF0
	private uint m_OriginID; // 0xF8
	private const float UNSELECT_ICON_DEFAULT_ALPHA = 0.59;

	// Properties
	private bool HasSecondSkin { get; }
	private bool HasThirdSkin { get; }

	// Methods

	// RVA: 0x2E79D70 Offset: 0x2E79D70 VA: 0x2E79D70
	private bool get_HasSecondSkin() { }

	// RVA: 0x2E79DF8 Offset: 0x2E79DF8 VA: 0x2E79DF8
	private bool get_HasThirdSkin() { }

	// RVA: 0x2E79E80 Offset: 0x2E79E80 VA: 0x2E79E80
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E79F2C Offset: 0x2E79F2C VA: 0x2E79F2C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E7A2D0 Offset: 0x2E7A2D0 VA: 0x2E7A2D0
	private void OnFirstBtnClick() { }

	// RVA: 0x2E7A360 Offset: 0x2E7A360 VA: 0x2E7A360
	private void OnSecondBtnClick() { }

	// RVA: 0x2E7A3F0 Offset: 0x2E7A3F0 VA: 0x2E7A3F0
	private void OnThirdBtnClick() { }

	[IDTag(0)]
	// RVA: 0x2E76364 Offset: 0x2E76364 VA: 0x2E76364
	public void SetViewData(uint itemID, Action first, Action second, Action third) { }

	[IDTag(1)]
	// RVA: 0x2E7A5F8 Offset: 0x2E7A5F8 VA: 0x2E7A5F8
	public void SetViewData(LLLCJOGLEBG cData, Action first, Action second, Action third) { }

	// RVA: 0x2E7B08C Offset: 0x2E7B08C VA: 0x2E7B08C
	public EWeaponSkinAppearance GetCurrentSelectedAppearance() { }

	// RVA: 0x2E7B0EC Offset: 0x2E7B0EC VA: 0x2E7B0EC
	public uint GetCurrentSelectedSkinID() { }

	// RVA: 0x2E76E08 Offset: 0x2E76E08 VA: 0x2E76E08
	public void SetFirstSelected() { }

	// RVA: 0x2E76F54 Offset: 0x2E76F54 VA: 0x2E76F54
	public void SetSecondSelected() { }

	// RVA: 0x2E770A0 Offset: 0x2E770A0 VA: 0x2E770A0
	public void SetThirdSelected() { }

	// RVA: 0x2E7A480 Offset: 0x2E7A480 VA: 0x2E7A480
	private void RefreshBG() { }

	// RVA: 0x2E7B198 Offset: 0x2E7B198 VA: 0x2E7B198
	public void .ctor() { }

	// RVA: 0x2E7B220 Offset: 0x2E7B220 VA: 0x2E7B220
	public void <>iFixBaseProxy_OnUIInit() { }
}
