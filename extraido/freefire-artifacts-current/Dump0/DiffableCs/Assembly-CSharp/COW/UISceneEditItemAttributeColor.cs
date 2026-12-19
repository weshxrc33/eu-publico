// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISceneEditItemAttributeColor : UISceneEditItemAttributeControllerBase, IUISceneEditItemAttributeRefreshView // TypeDefIndex: 18525
{

	// Fields
	private UISceneEditItemAttributeColorView m_View; // 0xC8
	private UIHudBlockEditColorSetterWndController m_ColorWnd; // 0xD0
	private int m_CurValue; // 0xD8

	// Properties
	private int CurValue { get; set; }
	private Color CurColor { get; set; }

	// Methods

	// RVA: 0x27DC924 Offset: 0x27DC924 VA: 0x27DC924
	public static ResourceID GetResourceID() { }

	// RVA: 0x27DC9D0 Offset: 0x27DC9D0 VA: 0x27DC9D0
	private void set_CurValue(int value) { }

	// RVA: 0x27DCBE4 Offset: 0x27DCBE4 VA: 0x27DCBE4
	private int get_CurValue() { }

	// RVA: 0x27DCC44 Offset: 0x27DCC44 VA: 0x27DCC44
	private Color get_CurColor() { }

	// RVA: 0x27DCCA8 Offset: 0x27DCCA8 VA: 0x27DCCA8
	private void set_CurColor(Color value) { }

	// RVA: 0x27DCDCC Offset: 0x27DCDCC VA: 0x27DCDCC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27DD000 Offset: 0x27DD000 VA: 0x27DD000 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x27DD104 Offset: 0x27DD104 VA: 0x27DD104 Slot: 56
	public override void InitShowData(ItemEditAttributeUIData_V2 data) { }

	// RVA: 0x27DD230 Offset: 0x27DD230 VA: 0x27DD230
	public void OnColorBtnClick() { }

	// RVA: 0x27DD7E4 Offset: 0x27DD7E4 VA: 0x27DD7E4 Slot: 57
	public void RefreshView(ItemEditAttributeUIData_V2 data) { }

	// RVA: 0x27DD8D0 Offset: 0x27DD8D0 VA: 0x27DD8D0
	public UIWidget GetTutorialColorButtonWidget() { }

	// RVA: 0x27DD9B4 Offset: 0x27DD9B4 VA: 0x27DD9B4 Slot: 58
	public void SetEditMode(UISceneEditItemAttributeEditMode mode) { }

	// RVA: 0x27DDB50 Offset: 0x27DDB50 VA: 0x27DDB50
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x27DDBD8 Offset: 0x27DDBD8 VA: 0x27DDBD8
	private void <OnColorBtnClick>b__13_0(Color value) { }

	// RVA: 0x27DDC44 Offset: 0x27DDC44 VA: 0x27DDC44
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27DDC4C Offset: 0x27DDC4C VA: 0x27DDC4C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x27DDC54 Offset: 0x27DDC54 VA: 0x27DDC54
	public void <>iFixBaseProxy_InitShowData(ItemEditAttributeUIData_V2 P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18524
{

	// Fields
	public static readonly UISceneEditItemAttributeColor.<>c <>9; // 0x0
	public static Action <>9__13_1; // 0x8

	// Methods

	// RVA: 0x27DDCC0 Offset: 0x27DDCC0 VA: 0x27DDCC0
	private static void .cctor() { }

	// RVA: 0x27DDD24 Offset: 0x27DDD24 VA: 0x27DDD24
	public void .ctor() { }

	// RVA: 0x27DDD2C Offset: 0x27DDD2C VA: 0x27DDD2C
	internal void <OnColorBtnClick>b__13_1() { }
}
