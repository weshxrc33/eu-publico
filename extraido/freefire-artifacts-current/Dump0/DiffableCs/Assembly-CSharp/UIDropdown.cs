// Dll : Assembly-CSharp.dll
// Namespace: 
public class UIDropdown : MonoBehaviour // TypeDefIndex: 873
{

	// Fields
	public Action<int> onValueChanged; // 0x20
	[SerializeField]
	private UILabel m_CaptionLabel; // 0x28
	[SerializeField]
	private UIButton m_Button; // 0x30
	[SerializeField]
	private GameObject m_ListRoot; // 0x38
	[SerializeField]
	private UIButton m_Block; // 0x40
	[SerializeField]
	private Transform m_ItemContent; // 0x48
	[SerializeField]
	private GameObject m_ItemTemplate; // 0x50
	[SerializeField]
	private UILabel m_ItemLabel; // 0x58
	[SerializeField]
	private int m_Value; // 0x60
	[SerializeField]
	private UISprite m_Arrow; // 0x68
	[SerializeField]
	private Transform m_ListBottom; // 0x70
	[SerializeField]
	private Transform m_ListTop; // 0x78
	[SerializeField]
	private UISprite m_ItemSprite; // 0x80
	private bool m_ValidTemplate; // 0x88
	private bool m_InitFinished; // 0x89
	private bool m_IsExpand; // 0x8A
	private Quaternion m_ArrowInitRot; // 0x8C
	private List<string> m_Options; // 0xA0
	private List<UIDropdown.UIDropdownItem> m_Items; // 0xA8
	[CompilerGenerated]
	private bool <NeedAdjustPosition>k__BackingField; // 0xB0

	// Properties
	public int Value { get; set; }
	public bool NeedAdjustPosition { get; set; }

	// Methods

	// RVA: 0x157BF3C Offset: 0x157BF3C VA: 0x157BF3C
	public int get_Value() { }

	// RVA: 0x157BF44 Offset: 0x157BF44 VA: 0x157BF44
	public void set_Value(int value) { }

	[CompilerGenerated]
	// RVA: 0x157C0DC Offset: 0x157C0DC VA: 0x157C0DC
	public bool get_NeedAdjustPosition() { }

	[CompilerGenerated]
	// RVA: 0x157C0E4 Offset: 0x157C0E4 VA: 0x157C0E4
	public void set_NeedAdjustPosition(bool value) { }

	// RVA: 0x157C0EC Offset: 0x157C0EC VA: 0x157C0EC
	public void SetOpentions(List<string> options) { }

	// RVA: 0x157C5C4 Offset: 0x157C5C4 VA: 0x157C5C4
	public void Show() { }

	// RVA: 0x157CC08 Offset: 0x157CC08 VA: 0x157CC08
	public void Hide() { }

	// RVA: 0x157CC44 Offset: 0x157CC44 VA: 0x157CC44
	private void Awake() { }

	// RVA: 0x157CEF4 Offset: 0x157CEF4 VA: 0x157CEF4
	private void OnClickButton() { }

	// RVA: 0x157BFF4 Offset: 0x157BFF4 VA: 0x157BFF4
	private void RefreshShowValue() { }

	// RVA: 0x157CC48 Offset: 0x157CC48 VA: 0x157CC48
	private void Init() { }

	// RVA: 0x157CA9C Offset: 0x157CA9C VA: 0x157CA9C
	private void RotateArrow() { }

	// RVA: 0x157CF48 Offset: 0x157CF48 VA: 0x157CF48
	private void SetupTemplate() { }

	// RVA: 0x157C198 Offset: 0x157C198 VA: 0x157C198
	private void InitDropdownItems() { }

	// RVA: 0x157D270 Offset: 0x157D270 VA: 0x157D270
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected internal class UIDropdownItem : MonoBehaviour // TypeDefIndex: 871
{

	// Fields
	[HideInInspector]
	public UILabel Label; // 0x20
	[HideInInspector]
	public UIToggle Toggle; // 0x28
	[HideInInspector]
	public Color SelectColor; // 0x30
	[HideInInspector]
	public UISprite SelectSprite; // 0x40

	// Methods

	// RVA: 0x157D350 Offset: 0x157D350 VA: 0x157D350
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 872
{

	// Fields
	public UIDropdown.UIDropdownItem item; // 0x10
	public int index; // 0x18
	public UIDropdown <>4__this; // 0x20

	// Methods

	// RVA: 0x157CC00 Offset: 0x157CC00 VA: 0x157CC00
	public void .ctor() { }

	// RVA: 0x157D358 Offset: 0x157D358 VA: 0x157D358
	internal void <Show>b__0() { }
}
