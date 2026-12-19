// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UIMenu : MonoBehaviour // TypeDefIndex: 39385
{

	// Fields
	public UIMenuItem menuTemplate; // 0x20
	public UIMenu.Pivot pivot; // 0x28
	public float space; // 0x2C
	public bool exActiveAsClick; // 0x30
	private List<UIMenuItem> m_Menus; // 0x38
	private UIMenuItem m_SelectedMenu; // 0x40

	// Methods

	// RVA: 0x72EDE90 Offset: 0x72EDE90 VA: 0x72EDE90
	private void Awake() { }

	// RVA: 0x72EDF20 Offset: 0x72EDF20 VA: 0x72EDF20
	private void Start() { }

	// RVA: 0x72EDF24 Offset: 0x72EDF24 VA: 0x72EDF24
	private void Update() { }

	// RVA: 0x72EDF28 Offset: 0x72EDF28 VA: 0x72EDF28
	private void OnEnable() { }

	// RVA: 0x72EDFD0 Offset: 0x72EDFD0 VA: 0x72EDFD0
	public void TrySelectByID(string id) { }

	// RVA: 0x72EE224 Offset: 0x72EE224 VA: 0x72EE224
	public void Reposion() { }

	// RVA: 0x72EE14C Offset: 0x72EE14C VA: 0x72EE14C
	private void OnMenuSelected(UIMenuItem selectMenu) { }

	// RVA: 0x72EE4D8 Offset: 0x72EE4D8 VA: 0x72EE4D8
	public static Vector3 LocalPositionSetY(Transform target, float y) { }

	// RVA: 0x72EE488 Offset: 0x72EE488 VA: 0x72EE488
	public static Vector3 LocalPositionSetX(Transform target, float x) { }

	// RVA: 0x72EE528 Offset: 0x72EE528 VA: 0x72EE528
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Pivot // TypeDefIndex: 39383
{

	// Fields
	public int value__; // 0x0
	public const UIMenu.Pivot HorizontalCenter = 0;
	public const UIMenu.Pivot RightToLeft = 1;
	public const UIMenu.Pivot LeftToRight = 2;
	public const UIMenu.Pivot TopToBottom = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 39384
{

	// Fields
	public string id; // 0x10

	// Methods

	// RVA: 0x72EE62C Offset: 0x72EE62C VA: 0x72EE62C
	public void .ctor() { }

	// RVA: 0x72EE634 Offset: 0x72EE634 VA: 0x72EE634
	internal bool <TrySelectByID>b__0(UIMenuItem e) { }
}
