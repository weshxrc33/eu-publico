// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudVehicleCustomController : UIPopupWindowController // TypeDefIndex: 22252
{

	// Fields
	private UIHudVehicleCustomView m_View; // 0xF0
	private CustomHudItem m_CurrentHudItem; // 0xF8
	private HudConfigItem m_HudConfigItem; // 0x100
	private List<CustomHudItem> m_CustomHudList; // 0x108
	private Dictionary<string, HudConfigItem> m_ConfigChangeList; // 0x110
	private const string m_JoystickName = "HudVehicleMovingJoystick";
	private const int HEIGHT_BUTTONS = 86;
	private const int HEIGHT_ADJUST = 214;
	private const float PRESSED_INTERVAL = 0.5;
	private float m_DefaultDragThreshold; // 0x118
	private float m_CustomDragThreshold; // 0x11C
	private float m_DefaultMouseDragThreshold; // 0x120
	private float m_CustomMouseDragThreshold; // 0x124
	private UICamera m_UICamera; // 0x128
	private bool m_IsDefault; // 0x130
	private Dictionary<uint, UIButton> m_SizeButtons; // 0x138
	private Nullable<float> m_LastPressTime; // 0x140
	private float m_PixelSize; // 0x148
	private UIHudVehicleCustomController.TweenHeightType m_TweenHeightType; // 0x14C

	// Properties
	private float pixelSize { get; }

	// Methods

	// RVA: 0x39D6C14 Offset: 0x39D6C14 VA: 0x39D6C14
	private float get_pixelSize() { }

	// RVA: 0x39D6E5C Offset: 0x39D6E5C VA: 0x39D6E5C
	public static ResourceID GetResourceID() { }

	// RVA: 0x39D6F08 Offset: 0x39D6F08 VA: 0x39D6F08
	private void Update() { }

	// RVA: 0x39D6F68 Offset: 0x39D6F68 VA: 0x39D6F68
	private void CheckAndPressSizeButton() { }

	// RVA: 0x39D7594 Offset: 0x39D7594 VA: 0x39D7594 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39D97C8 Offset: 0x39D97C8 VA: 0x39D97C8 Slot: 73
	public override void OnPopupWindowListChange() { }

	// RVA: 0x39D9838 Offset: 0x39D9838 VA: 0x39D9838 Slot: 75
	public override void OnNavigationBack() { }

	// RVA: 0x39D98A8 Offset: 0x39D98A8 VA: 0x39D98A8 Slot: 76
	public override void OnNavigationClosed() { }

	// RVA: 0x39D995C Offset: 0x39D995C VA: 0x39D995C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x39D8C60 Offset: 0x39D8C60 VA: 0x39D8C60
	private void InitHudCustomDragThreshold() { }

	// RVA: 0x39D9684 Offset: 0x39D9684 VA: 0x39D9684
	private void InitTopPanelDropItem() { }

	// RVA: 0x39D95E4 Offset: 0x39D95E4 VA: 0x39D95E4
	private void SetHudCustomDragThreshold(bool state) { }

	// RVA: 0x39D9E50 Offset: 0x39D9E50 VA: 0x39D9E50
	private void OnArrowClicked() { }

	// RVA: 0x39DA0F0 Offset: 0x39DA0F0 VA: 0x39DA0F0
	private void OnCloseButtonClick(int from = 214, int to = 86) { }

	// RVA: 0x39D9F60 Offset: 0x39D9F60 VA: 0x39D9F60
	private void OnExpandClicked(int from = 86, int to = 214) { }

	// RVA: 0x39DA2C8 Offset: 0x39DA2C8 VA: 0x39DA2C8
	private void PlayMoveableLogoTween(int from, int to) { }

	// RVA: 0x39DA410 Offset: 0x39DA410 VA: 0x39DA410
	private void OnSizeUpButtonClick() { }

	// RVA: 0x39DA480 Offset: 0x39DA480 VA: 0x39DA480
	private void OnSizeRightButtonClick() { }

	// RVA: 0x39DA4F0 Offset: 0x39DA4F0 VA: 0x39DA4F0
	private void OnSizeDownButtonClick() { }

	// RVA: 0x39DA560 Offset: 0x39DA560 VA: 0x39DA560
	private void OnSizeLeftButtonClick() { }

	// RVA: 0x39D7260 Offset: 0x39D7260 VA: 0x39D7260
	private void OnSizeButtonClickInternal(UIHudVehicleCustomController.SizeButtonType sizeButtonType) { }

	// RVA: 0x39DA5D0 Offset: 0x39DA5D0 VA: 0x39DA5D0
	private void ExpandAdjustContainer() { }

	// RVA: 0x39DA74C Offset: 0x39DA74C VA: 0x39DA74C
	private void RefreshAdjustContainer() { }

	// RVA: 0x39D8CF0 Offset: 0x39D8CF0 VA: 0x39D8CF0
	private void OnHudPressed(CustomHudItem ctx) { }

	// RVA: 0x39DAB40 Offset: 0x39DAB40 VA: 0x39DAB40
	private void OnHudChangePosition(CustomHudItem ctx) { }

	// RVA: 0x39D7410 Offset: 0x39D7410 VA: 0x39D7410
	private void OnHudChangePositionInternal(CustomHudItem changedItem) { }

	// RVA: 0x39D81D0 Offset: 0x39D81D0 VA: 0x39D81D0
	private void InitData(bool needPlayTweenAnim = true) { }

	// RVA: 0x39DACC0 Offset: 0x39DACC0 VA: 0x39DACC0
	private void SetAnchor(Transform transform, EUIAnchor anchor) { }

	// RVA: 0x39DAEA4 Offset: 0x39DAEA4 VA: 0x39DAEA4
	private void ResetData() { }

	// RVA: 0x39DB428 Offset: 0x39DB428 VA: 0x39DB428
	private void OnResetButtonClick() { }

	// RVA: 0x39DB724 Offset: 0x39DB724 VA: 0x39DB724
	private void OnConfirmButtonClick() { }

	// RVA: 0x39DC4E8 Offset: 0x39DC4E8 VA: 0x39DC4E8
	private void OnCancelButtonClick() { }

	// RVA: 0x39DC828 Offset: 0x39DC828 VA: 0x39DC828
	private void OnSizeSliderBarChange() { }

	// RVA: 0x39DCA30 Offset: 0x39DCA30 VA: 0x39DCA30
	private void OnSizeSliderBarChangeFinished() { }

	// RVA: 0x39DCBDC Offset: 0x39DCBDC VA: 0x39DCBDC
	public void OnAlphaSliderBarChange() { }

	// RVA: 0x39DCE20 Offset: 0x39DCE20 VA: 0x39DCE20
	public void OnAlphaSliderBarChangeFinished() { }

	// RVA: 0x39DA868 Offset: 0x39DA868 VA: 0x39DA868
	private void UpdateSliderBar(UISlider sliderBar, UILabel label, float value) { }

	// RVA: 0x39DAA14 Offset: 0x39DAA14 VA: 0x39DAA14
	private HudConfigItem GetCurrentHudConfigTemporary(string hudName) { }

	// RVA: 0x39DABAC Offset: 0x39DABAC VA: 0x39DABAC
	private void ChangeHudConfigTemporary(string hudName, HudConfigItem hudConfig, bool isdefault = false) { }

	// RVA: 0x39DCFD8 Offset: 0x39DCFD8 VA: 0x39DCFD8
	private void OnHudChanged() { }

	// RVA: 0x39DC2D0 Offset: 0x39DC2D0 VA: 0x39DC2D0
	private void ShowPopupMessage(string message) { }

	// RVA: 0x39DD084 Offset: 0x39DD084 VA: 0x39DD084
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x39DD1C4 Offset: 0x39DD1C4 VA: 0x39DD1C4
	private void <OnResetButtonClick>b__52_0() { }

	[CompilerGenerated]
	// RVA: 0x39DD270 Offset: 0x39DD270 VA: 0x39DD270
	private void <OnCancelButtonClick>b__54_0() { }

	// RVA: 0x39DD278 Offset: 0x39DD278 VA: 0x39DD278
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39DD280 Offset: 0x39DD280 VA: 0x39DD280
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }

	// RVA: 0x39DD288 Offset: 0x39DD288 VA: 0x39DD288
	public void <>iFixBaseProxy_OnNavigationBack() { }

	// RVA: 0x39DD290 Offset: 0x39DD290 VA: 0x39DD290
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x39DD298 Offset: 0x39DD298 VA: 0x39DD298
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TweenHeightType // TypeDefIndex: 22248
{

	// Fields
	public int value__; // 0x0
	public const UIHudVehicleCustomController.TweenHeightType None = 0;
	public const UIHudVehicleCustomController.TweenHeightType ExpandAdjust = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum GrenadeSlot // TypeDefIndex: 22249
{

	// Fields
	public int value__; // 0x0
	public const UIHudVehicleCustomController.GrenadeSlot One = 0;
	public const UIHudVehicleCustomController.GrenadeSlot Two = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SizeButtonType // TypeDefIndex: 22250
{

	// Fields
	public int value__; // 0x0
	public const UIHudVehicleCustomController.SizeButtonType Up = 0;
	public const UIHudVehicleCustomController.SizeButtonType Right = 1;
	public const UIHudVehicleCustomController.SizeButtonType Down = 2;
	public const UIHudVehicleCustomController.SizeButtonType Left = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22251
{

	// Fields
	public static readonly UIHudVehicleCustomController.<>c <>9; // 0x0
	public static Predicate<CustomHudItem> <>9__53_0; // 0x8

	// Methods

	// RVA: 0x39DD2A0 Offset: 0x39DD2A0 VA: 0x39DD2A0
	private static void .cctor() { }

	// RVA: 0x39DD304 Offset: 0x39DD304 VA: 0x39DD304
	public void .ctor() { }

	// RVA: 0x39DD30C Offset: 0x39DD30C VA: 0x39DD30C
	internal bool <OnConfirmButtonClick>b__53_0(CustomHudItem a) { }
}
