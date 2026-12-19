// Dll : Assembly-CSharp.dll
// Namespace: COW
[Obsolete("Not use Again,Use PopMenuSmall/PopMenuBig Instead")]
[AddComponentMenu("")]
public class UIMultiPopMenuController : UIPopupWindowController // TypeDefIndex: 22773
{

	// Fields
	private const float MAX_ITEM_COUNT = 4.5;
	public const string DEFAULT_LABELSTRING = "TXT_BANNER_NAME_DEFAULT";
	private UIWidget m_Widget; // 0xF0
	private List<UIPopMenuController> m_SubMenus; // 0xF8
	private List<string> m_DecisionContents; // 0x100
	private List<string> m_TempSelection; // 0x108
	private Func<Transform, Vector3, UIPopMenuController> m_OnOpenMenu; // 0x110
	private List<MultiPopMenuData> m_Contents; // 0x118
	private Vector3 m_StartOffset; // 0x120
	private Action<List<string>> m_OnChoose; // 0x130
	private UIMultiPopMenuView m_View; // 0x138

	// Methods

	// RVA: 0x3C50AFC Offset: 0x3C50AFC VA: 0x3C50AFC Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x3C50B5C Offset: 0x3C50B5C VA: 0x3C50B5C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C50C08 Offset: 0x3C50C08 VA: 0x3C50C08 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C50E3C Offset: 0x3C50E3C VA: 0x3C50E3C
	private void OnClickeMask() { }

	// RVA: 0x3C51004 Offset: 0x3C51004 VA: 0x3C51004
	private void OnChoose() { }

	// RVA: 0x3C50EA8 Offset: 0x3C50EA8 VA: 0x3C50EA8
	private void Clear() { }

	[IDTag(1)]
	// RVA: 0x3C51300 Offset: 0x3C51300 VA: 0x3C51300
	public void SetData(UIWidget widget, Action<List<string>> onChoose, List<MultiPopMenuListData> contents, Vector3 startOffset, bool needDefault = true, string[] defaultIDs) { }

	[IDTag(0)]
	// RVA: 0x3C51978 Offset: 0x3C51978 VA: 0x3C51978
	public void SetData(UIWidget widget, Action<List<string>> onChoose, List<MultiPopMenuData> contents, Vector3 startOffset, bool needDefault = true, string[] defaultIDs) { }

	// RVA: 0x3C51D64 Offset: 0x3C51D64 VA: 0x3C51D64
	private void ModifyStartPosition(Vector3 offset) { }

	// RVA: 0x3C51DFC Offset: 0x3C51DFC VA: 0x3C51DFC
	private void OnChange() { }

	// RVA: 0x3C52458 Offset: 0x3C52458 VA: 0x3C52458
	private void OnClickMenuItem(int parentIndex, object data) { }

	// RVA: 0x3C52ED4 Offset: 0x3C52ED4 VA: 0x3C52ED4
	private bool IsInUse(string value) { }

	// RVA: 0x3C52CDC Offset: 0x3C52CDC VA: 0x3C52CDC
	private List<MultiPopMenuData> GetContent() { }

	// RVA: 0x3C5109C Offset: 0x3C5109C VA: 0x3C5109C
	private List<string> GetDestString() { }

	// RVA: 0x3C5305C Offset: 0x3C5305C VA: 0x3C5305C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3C53160 Offset: 0x3C53160 VA: 0x3C53160
	private UIPopMenuController <SetData>b__18_0(Transform parent, Vector3 offset) { }

	// RVA: 0x3C532C8 Offset: 0x3C532C8 VA: 0x3C532C8
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x3C532D0 Offset: 0x3C532D0 VA: 0x3C532D0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22769
{

	// Fields
	public static readonly UIMultiPopMenuController.<>c <>9; // 0x0
	public static PopMenuDelegate <>9__20_0; // 0x8
	public static PopMenuDelegate <>9__21_0; // 0x10

	// Methods

	// RVA: 0x3C532D8 Offset: 0x3C532D8 VA: 0x3C532D8
	private static void .cctor() { }

	// RVA: 0x3C5333C Offset: 0x3C5333C VA: 0x3C5333C
	public void .ctor() { }

	// RVA: 0x3C53344 Offset: 0x3C53344 VA: 0x3C53344
	internal void <OnChange>b__20_0() { }

	// RVA: 0x3C53348 Offset: 0x3C53348 VA: 0x3C53348
	internal void <OnClickMenuItem>b__21_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 22770
{

	// Fields
	public int curLayer; // 0x10
	public Predicate<MultiPopMenuListData> <>9__0; // 0x18

	// Methods

	// RVA: 0x3C5334C Offset: 0x3C5334C VA: 0x3C5334C
	public void .ctor() { }

	// RVA: 0x3C53354 Offset: 0x3C53354 VA: 0x3C53354
	internal bool <SetData>b__0(MultiPopMenuListData temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 22771
{

	// Fields
	public UIMultiPopMenuController <>4__this; // 0x10
	public int currentSelectCount; // 0x18
	public Action<object> <>9__1; // 0x20

	// Methods

	// RVA: 0x3C53390 Offset: 0x3C53390 VA: 0x3C53390
	public void .ctor() { }

	// RVA: 0x3C53398 Offset: 0x3C53398 VA: 0x3C53398
	internal void <OnChange>b__1(object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 22772
{

	// Fields
	public UIMultiPopMenuController <>4__this; // 0x10
	public int currentSelectCount; // 0x18
	public Action<object> <>9__1; // 0x20

	// Methods

	// RVA: 0x3C533C0 Offset: 0x3C533C0 VA: 0x3C533C0
	public void .ctor() { }

	// RVA: 0x3C533C8 Offset: 0x3C533C8 VA: 0x3C533C8
	internal void <OnClickMenuItem>b__1(object obj) { }
}
