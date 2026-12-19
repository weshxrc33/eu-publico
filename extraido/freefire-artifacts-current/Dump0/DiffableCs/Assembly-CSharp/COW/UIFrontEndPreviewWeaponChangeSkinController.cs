// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIFrontEndPreviewWeaponChangeSkinController : UIFrontEndPreviewUIComponentTemplateBaseController<UIFrontEndPreviewWeaponChangeSkinBaseView> // TypeDefIndex: 24304
{

	// Fields
	protected List<UIToggleButton> m_ChangeSkinBtns; // 0xD8
	private uint m_OriginId; // 0xE0
	private uint m_FirstId; // 0xE4
	private uint m_SecondId; // 0xE8
	private uint m_ThirdId; // 0xEC
	private UIChangeWeaponSkinStatsController m_SkinStatsController; // 0xF0
	private bool m_AutoChange; // 0xF8
	private bool m_IsShow; // 0xF9
	private UIFrontEndPreviewWeaponChangeSkinView m_UIView; // 0x100

	// Methods

	// RVA: 0x43356D8 Offset: 0x43356D8 VA: 0x43356D8
	public static ResourceID GetResourceID() { }

	// RVA: 0x4335784 Offset: 0x4335784 VA: 0x4335784 Slot: 57
	protected override void InitView() { }

	// RVA: 0x43357E4 Offset: 0x43357E4 VA: 0x43357E4 Slot: 56
	protected override void InitBaseUIView() { }

	// RVA: 0x43359B4 Offset: 0x43359B4 VA: 0x43359B4 Slot: 61
	protected override UIFrontEndPreviewWeaponChangeSkinBaseView InitBaseView() { }

	// RVA: 0x4335A1C Offset: 0x4335A1C VA: 0x4335A1C
	private void RefreshSwitchCon() { }

	// RVA: 0x4335C90 Offset: 0x4335C90 VA: 0x4335C90
	private void RefreshCollectionItemByWeaponSkinAppear(int index) { }

	// RVA: 0x4335D30 Offset: 0x4335D30 VA: 0x4335D30
	private void ShowWeaponSkin(uint weaponSkinID, bool needWeaponAutoChange = true) { }

	// RVA: 0x4335F6C Offset: 0x4335F6C VA: 0x4335F6C
	public void ClickPreviewWeaponChangeSkin() { }

	// RVA: 0x4336030 Offset: 0x4336030 VA: 0x4336030
	public void RefreshCon() { }

	// RVA: 0x4336194 Offset: 0x4336194 VA: 0x4336194
	public bool IsAutoChange() { }

	// RVA: 0x43361F4 Offset: 0x43361F4 VA: 0x43361F4 Slot: 39
	public override void Show() { }

	// RVA: 0x4336264 Offset: 0x4336264 VA: 0x4336264 Slot: 40
	public override void Hide() { }

	// RVA: 0x43362D0 Offset: 0x43362D0 VA: 0x43362D0
	public bool IsShowWeaponChangeSkin() { }

	// RVA: 0x4336328 Offset: 0x4336328 VA: 0x4336328
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4336380 Offset: 0x4336380 VA: 0x4336380
	private void <RefreshSwitchCon>b__13_0() { }

	[CompilerGenerated]
	// RVA: 0x43363F4 Offset: 0x43363F4 VA: 0x43363F4
	private void <RefreshSwitchCon>b__13_1() { }

	[CompilerGenerated]
	// RVA: 0x4336468 Offset: 0x4336468 VA: 0x4336468
	private void <RefreshSwitchCon>b__13_2() { }

	// RVA: 0x43364DC Offset: 0x43364DC VA: 0x43364DC
	public void <>iFixBaseProxy_InitView() { }

	// RVA: 0x43364E0 Offset: 0x43364E0 VA: 0x43364E0
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x43364E8 Offset: 0x43364E8 VA: 0x43364E8
	public void <>iFixBaseProxy_Hide() { }
}
