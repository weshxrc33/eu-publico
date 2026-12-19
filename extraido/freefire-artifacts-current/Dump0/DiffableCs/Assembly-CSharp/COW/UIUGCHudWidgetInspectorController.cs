// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCHudWidgetInspectorController : UIBaseController // TypeDefIndex: 19495
{

	// Fields
	private UIUGCHudWidgetInspectorView m_View; // 0xB0
	private UGCHudWidget m_CurrentWidget; // 0xB8
	private UIModelUGCHudEdit m_Model; // 0xC0
	private bool m_IsExpand; // 0xC8
	private UGCHudWidgetType m_LastWidgetType; // 0xCC
	private UIUGCHudWidgetAttributeTransformController m_TransformAttributeItem; // 0xD0
	private Dictionary<int, List<UIUGCHudWidgetAttributeBaseController>> m_AttributeItemsByType; // 0xD8
	private Dictionary<int, UIUGCHudWidgetAttributeBaseController> m_AttributeItems; // 0xE0
	private int m_AlphaMin; // 0xE8
	private int m_AlphaMax; // 0xEC
	private int m_AlphaStep; // 0xF0
	private int m_FontSizeMin; // 0xF4
	private int m_FontSizeMax; // 0xF8
	private int m_FontSizeStep; // 0xFC
	private int m_ContentCharLimit; // 0x100

	// Methods

	// RVA: 0x2BF4708 Offset: 0x2BF4708 VA: 0x2BF4708
	public static ResourceID GetResourceID() { }

	// RVA: 0x2BF47B4 Offset: 0x2BF47B4 VA: 0x2BF47B4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2BEB904 Offset: 0x2BEB904 VA: 0x2BEB904
	public void BindWidget(UGCHudWidget widget) { }

	// RVA: 0x2BF5C2C Offset: 0x2BF5C2C VA: 0x2BF5C2C Slot: 40
	public override void Hide() { }

	// RVA: 0x2BF548C Offset: 0x2BF548C VA: 0x2BF548C
	public void HideUIDropdown() { }

	// RVA: 0x2BF5564 Offset: 0x2BF5564 VA: 0x2BF5564
	public void SetExpand(bool expand) { }

	// RVA: 0x2BF60DC Offset: 0x2BF60DC VA: 0x2BF60DC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2BF601C Offset: 0x2BF601C VA: 0x2BF601C
	private void StopTutorial() { }

	// RVA: 0x2BF5C98 Offset: 0x2BF5C98 VA: 0x2BF5C98
	private void ShowPropertyGuide() { }

	// RVA: 0x2BF613C Offset: 0x2BF613C VA: 0x2BF613C
	private void OnComponentPropGuide(int value) { }

	// RVA: 0x2BF5178 Offset: 0x2BF5178 VA: 0x2BF5178
	private void RepositionTable() { }

	// RVA: 0x2BF620C Offset: 0x2BF620C VA: 0x2BF620C
	private void RepositionScrollView() { }

	// RVA: 0x2BF4DE4 Offset: 0x2BF4DE4 VA: 0x2BF4DE4
	private void HideAllAttributeItems() { }

	// RVA: 0x2BF6394 Offset: 0x2BF6394 VA: 0x2BF6394
	private void SetAttributeType(UGCHudWidgetAttributeType attributeType) { }

	// RVA: 0x2BF56D0 Offset: 0x2BF56D0 VA: 0x2BF56D0
	private void InitAttributes(UGCHudWidget widget) { }

	// RVA: 0x2BF938C Offset: 0x2BF938C VA: 0x2BF938C
	private void OnSwitchBtnClick() { }

	// RVA: 0x2BF93F8 Offset: 0x2BF93F8 VA: 0x2BF93F8
	private void OnEditBtnClick() { }

	// RVA: 0x2BF9628 Offset: 0x2BF9628 VA: 0x2BF9628
	private void OnWidgetSizeChanged() { }

	// RVA: 0x2BF9780 Offset: 0x2BF9780 VA: 0x2BF9780
	private void OnWidgetPositionChanged() { }

	// RVA: 0x2BF9AB0 Offset: 0x2BF9AB0 VA: 0x2BF9AB0
	private void OnWidgetRotationChanged() { }

	// RVA: 0x2BF5B3C Offset: 0x2BF5B3C VA: 0x2BF5B3C
	private void ShowName() { }

	// RVA: 0x2BF4CEC Offset: 0x2BF4CEC VA: 0x2BF4CEC
	private string GetString(UGCHudWidgetAttributeType attributeType, UGCHudWidgetAttributeEnum attributeEnum = 0) { }

	// RVA: 0x2BF65FC Offset: 0x2BF65FC VA: 0x2BF65FC
	private UIUGCHudWidgetAttributeBaseController GetOrCreateAttributeItem(UGCHudWidgetAttributeType attributeType, UGCHudWidgetAttributeEnum attributeEnum) { }

	// RVA: 0x2BF9CF0 Offset: 0x2BF9CF0 VA: 0x2BF9CF0
	private UIUGCHudWidgetAttributeBaseController GetAttributeItem(UGCHudWidgetAttributeEnum attributeEnum) { }

	// RVA: -1 Offset: -1
	private T GetAttributeItem<T>(UGCHudWidgetAttributeEnum attributeEnum) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E9804 Offset: 0x79E9804 VA: 0x79E9804
	|-UIUGCHudWidgetInspectorController.GetAttributeItem<object>
	*/

	// RVA: 0x2BF6B9C Offset: 0x2BF6B9C VA: 0x2BF6B9C
	private void BindAttribute(UGCHudWidgetAttributeEnum attributeEnum, UIUGCHudWidgetAttributeBaseController attributeItem, UGCHudWidget widget) { }

	// RVA: 0x2BF9DB4 Offset: 0x2BF9DB4 VA: 0x2BF9DB4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2BF9EEC Offset: 0x2BF9EEC VA: 0x2BF9EEC
	private void <OnEditBtnClick>b__31_0(string value) { }

	// RVA: 0x2BF9F08 Offset: 0x2BF9F08 VA: 0x2BF9F08
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2BF9F10 Offset: 0x2BF9F10 VA: 0x2BF9F10
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x2BF9F18 Offset: 0x2BF9F18 VA: 0x2BF9F18
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_0 // TypeDefIndex: 19480
{

	// Fields
	public UGCHudWidget widget; // 0x10
	public UIUGCHudWidgetInspectorController <>4__this; // 0x18

	// Methods

	// RVA: 0x2BF9F20 Offset: 0x2BF9F20 VA: 0x2BF9F20
	public void .ctor() { }

	// RVA: 0x2BF9F28 Offset: 0x2BF9F28 VA: 0x2BF9F28
	internal void <BindAttribute>b__0(UIUGCHudWidgetAttributeTransformController.TransformData value) { }

	// RVA: 0x2BF9FA4 Offset: 0x2BF9FA4 VA: 0x2BF9FA4
	internal void <BindAttribute>b__1(bool value) { }

	// RVA: 0x2BFA0B0 Offset: 0x2BFA0B0 VA: 0x2BFA0B0
	internal void <BindAttribute>b__2(Vector2Int value) { }

	// RVA: 0x2BFA0F4 Offset: 0x2BFA0F4 VA: 0x2BFA0F4
	internal void <BindAttribute>b__4(Color color) { }

	// RVA: 0x2BFA194 Offset: 0x2BFA194 VA: 0x2BFA194
	internal void <BindAttribute>b__5(int a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_1 // TypeDefIndex: 19481
{

	// Fields
	public UGCHudImage image; // 0x10
	public UIUGCHudWidgetInspectorController.<>c__DisplayClass40_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x2BFA218 Offset: 0x2BFA218 VA: 0x2BFA218
	public void .ctor() { }

	// RVA: 0x2BFA220 Offset: 0x2BFA220 VA: 0x2BFA220
	internal void <BindAttribute>b__3(string value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_10 // TypeDefIndex: 19482
{

	// Fields
	public UGCHudButton btn; // 0x10

	// Methods

	// RVA: 0x2BFA2F8 Offset: 0x2BFA2F8 VA: 0x2BFA2F8
	public void .ctor() { }

	// RVA: 0x2BFA300 Offset: 0x2BFA300 VA: 0x2BFA300
	internal void <BindAttribute>b__14(Color value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_11 // TypeDefIndex: 19483
{

	// Fields
	public UGCHudButton btn; // 0x10

	// Methods

	// RVA: 0x2BFA3A0 Offset: 0x2BFA3A0 VA: 0x2BFA3A0
	public void .ctor() { }

	// RVA: 0x2BFA3A8 Offset: 0x2BFA3A8 VA: 0x2BFA3A8
	internal void <BindAttribute>b__15(Color value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_12 // TypeDefIndex: 19484
{

	// Fields
	public UGCHudButton btn; // 0x10

	// Methods

	// RVA: 0x2BFA438 Offset: 0x2BFA438 VA: 0x2BFA438
	public void .ctor() { }

	// RVA: 0x2BFA440 Offset: 0x2BFA440 VA: 0x2BFA440
	internal void <BindAttribute>b__16(int a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_13 // TypeDefIndex: 19485
{

	// Fields
	public UGCHudWidget empty; // 0x10

	// Methods

	// RVA: 0x2BFA4CC Offset: 0x2BFA4CC VA: 0x2BFA4CC
	public void .ctor() { }

	// RVA: 0x2BFA4D4 Offset: 0x2BFA4D4 VA: 0x2BFA4D4
	internal void <BindAttribute>b__17(int a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_14 // TypeDefIndex: 19486
{

	// Fields
	public UIUGCHudWidgetAttributeOverflowController ctrl; // 0x10
	public UGCHudLabel label; // 0x18

	// Methods

	// RVA: 0x2BFA558 Offset: 0x2BFA558 VA: 0x2BFA558
	public void .ctor() { }

	// RVA: 0x2BFA560 Offset: 0x2BFA560 VA: 0x2BFA560
	internal void <BindAttribute>b__18(UIUGCHudWidgetAttributeOverflowController.OverflowData value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_2 // TypeDefIndex: 19487
{

	// Fields
	public UGCHudImage image; // 0x10

	// Methods

	// RVA: 0x2BFA590 Offset: 0x2BFA590 VA: 0x2BFA590
	public void .ctor() { }

	// RVA: 0x2BFA598 Offset: 0x2BFA598 VA: 0x2BFA598
	internal void <BindAttribute>b__6(UIBasicSprite.Flip flip) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_3 // TypeDefIndex: 19488
{

	// Fields
	public UGCHudLabel label; // 0x10

	// Methods

	// RVA: 0x2BFA5D4 Offset: 0x2BFA5D4 VA: 0x2BFA5D4
	public void .ctor() { }

	// RVA: 0x2BFA5DC Offset: 0x2BFA5DC VA: 0x2BFA5DC
	internal void <BindAttribute>b__7(NGUIText.Alignment value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_4 // TypeDefIndex: 19489
{

	// Fields
	public UGCHudLabel label; // 0x10

	// Methods

	// RVA: 0x2BFA618 Offset: 0x2BFA618 VA: 0x2BFA618
	public void .ctor() { }

	// RVA: 0x2BFA620 Offset: 0x2BFA620 VA: 0x2BFA620
	internal void <BindAttribute>b__8(int value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_5 // TypeDefIndex: 19490
{

	// Fields
	public UGCHudLabel label; // 0x10

	// Methods

	// RVA: 0x2BFA65C Offset: 0x2BFA65C VA: 0x2BFA65C
	public void .ctor() { }

	// RVA: 0x2BFA664 Offset: 0x2BFA664 VA: 0x2BFA664
	internal void <BindAttribute>b__9(Color value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_6 // TypeDefIndex: 19491
{

	// Fields
	public UGCHudLabel label; // 0x10

	// Methods

	// RVA: 0x2BFA704 Offset: 0x2BFA704 VA: 0x2BFA704
	public void .ctor() { }

	// RVA: 0x2BFA70C Offset: 0x2BFA70C VA: 0x2BFA70C
	internal void <BindAttribute>b__10(int a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_7 // TypeDefIndex: 19492
{

	// Fields
	public UGCHudLabel label; // 0x10

	// Methods

	// RVA: 0x2BFA790 Offset: 0x2BFA790 VA: 0x2BFA790
	public void .ctor() { }

	// RVA: 0x2BFA798 Offset: 0x2BFA798 VA: 0x2BFA798
	internal void <BindAttribute>b__11(int value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_8 // TypeDefIndex: 19493
{

	// Fields
	public UGCHudLabel label; // 0x10

	// Methods

	// RVA: 0x2BFA7F4 Offset: 0x2BFA7F4 VA: 0x2BFA7F4
	public void .ctor() { }

	// RVA: 0x2BFA7FC Offset: 0x2BFA7FC VA: 0x2BFA7FC
	internal void <BindAttribute>b__12(string value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_9 // TypeDefIndex: 19494
{

	// Fields
	public UGCHudButton btn; // 0x10
	public UIUGCHudWidgetInspectorController.<>c__DisplayClass40_0 CS$<>8__locals2; // 0x18

	// Methods

	// RVA: 0x2BFA838 Offset: 0x2BFA838 VA: 0x2BFA838
	public void .ctor() { }

	// RVA: 0x2BFA840 Offset: 0x2BFA840 VA: 0x2BFA840
	internal void <BindAttribute>b__13(string value) { }
}
