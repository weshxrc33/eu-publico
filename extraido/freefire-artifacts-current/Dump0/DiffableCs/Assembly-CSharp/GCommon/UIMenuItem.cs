// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UIMenuItem : MonoBehaviour // TypeDefIndex: 39388
{

	// Fields
	public UILabel[] titles; // 0x20
	public GameObject select; // 0x28
	public GameObject unSelect; // 0x30
	public UIWidget size; // 0x38
	public UIButton button; // 0x40
	public GameObject[] exObjects; // 0x48
	private bool m_Selected; // 0x50
	private UIMenuItem m_ParentMenu; // 0x58
	private UIMenuItemData m_MenuData; // 0x60

	// Methods

	// RVA: 0x72EE700 Offset: 0x72EE700 VA: 0x72EE700
	private void Awake() { }

	// RVA: 0x72EE704 Offset: 0x72EE704 VA: 0x72EE704
	private void Start() { }

	// RVA: 0x72EE708 Offset: 0x72EE708 VA: 0x72EE708
	private void Update() { }

	// RVA: 0x72EE70C Offset: 0x72EE70C VA: 0x72EE70C
	public void SetMenuData(UIMenuItemData menuData) { }

	// RVA: 0x72EE698 Offset: 0x72EE698 VA: 0x72EE698
	public bool IsMenu(string id) { }

	// RVA: 0x72EE7B4 Offset: 0x72EE7B4 VA: 0x72EE7B4
	public void SetSelected(bool value) { }

	// RVA: 0x72EE840 Offset: 0x72EE840 VA: 0x72EE840
	public void DirectlyRunSelectCallback() { }

	// RVA: 0x72EE870 Offset: 0x72EE870 VA: 0x72EE870
	public void SetClickCallback(Action<UIMenuItem> onClick) { }

	// RVA: 0x72EE98C Offset: 0x72EE98C VA: 0x72EE98C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 39387
{

	// Fields
	public Action<UIMenuItem> onClick; // 0x10
	public UIMenuItem <>4__this; // 0x18

	// Methods

	// RVA: 0x72EE984 Offset: 0x72EE984 VA: 0x72EE984
	public void .ctor() { }

	// RVA: 0x72EE994 Offset: 0x72EE994 VA: 0x72EE994
	internal void <SetClickCallback>b__0() { }
}
