// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIVirtualBrandSwitchController : UIBaseController // TypeDefIndex: 24010
{

	// Fields
	private UIVirtualBrandSwitchView m_View; // 0xB0
	private UIModelVirtualBrand m_Model; // 0xB8
	private uint m_PreBrand; // 0xC0
	private uint m_NextBrand; // 0xC4
	private Action<uint> m_LeftBtnCallBack; // 0xC8
	private Action<uint> m_RightBtnCallBack; // 0xD0
	private const uint CLICK_COOLDOWN_SECONDS = 2;
	private const float m_ClickDelayCall = 0.5;
	private const string LEFT_ANIM = "UIVirtualBrandSwitch_Switch_Left";
	private const string RIGHT_ANIM = "UIVirtualBrandSwitch_Switch_Right";
	private ulong m_LastClickTimeStamp; // 0xD8
	private Animation m_Ani; // 0xE0
	private UIVirtualBrandSwitchController.LastAnim m_LastAnim; // 0xE8

	// Methods

	// RVA: 0x422EB44 Offset: 0x422EB44 VA: 0x422EB44
	public static ResourceID GetResourceID() { }

	// RVA: 0x422EBF0 Offset: 0x422EBF0 VA: 0x422EBF0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4226EB8 Offset: 0x4226EB8 VA: 0x4226EB8
	public void SetViewData(uint brandID) { }

	// RVA: 0x422F014 Offset: 0x422F014 VA: 0x422F014
	private void OnLeftBtnClick() { }

	// RVA: 0x422F234 Offset: 0x422F234 VA: 0x422F234
	private void OnRightBtnClick() { }

	// RVA: 0x4226DD8 Offset: 0x4226DD8 VA: 0x4226DD8
	public void SetLeftCallBack(Action<uint> func) { }

	// RVA: 0x4226E48 Offset: 0x4226E48 VA: 0x4226E48
	public void SetRightCallBack(Action<uint> func) { }

	// RVA: 0x422EEEC Offset: 0x422EEEC VA: 0x422EEEC
	public void ResetAnim() { }

	// RVA: 0x422F454 Offset: 0x422F454 VA: 0x422F454
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x422F4DC Offset: 0x422F4DC VA: 0x422F4DC
	private void <OnLeftBtnClick>b__17_0() { }

	[CompilerGenerated]
	// RVA: 0x422F4FC Offset: 0x422F4FC VA: 0x422F4FC
	private void <OnRightBtnClick>b__18_0() { }

	// RVA: 0x422F51C Offset: 0x422F51C VA: 0x422F51C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LastAnim // TypeDefIndex: 24009
{

	// Fields
	public int value__; // 0x0
	public const UIVirtualBrandSwitchController.LastAnim NONE = 0;
	public const UIVirtualBrandSwitchController.LastAnim LEFT = 1;
	public const UIVirtualBrandSwitchController.LastAnim RIGHT = 2;
}
