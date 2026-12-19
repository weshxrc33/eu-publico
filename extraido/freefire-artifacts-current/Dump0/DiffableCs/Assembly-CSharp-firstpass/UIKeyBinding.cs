// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Interaction/Key Binding")]
public class UIKeyBinding : MonoBehaviour // TypeDefIndex: 41554
{

	// Fields
	private static List<UIKeyBinding> mList; // 0x0
	public KeyCode keyCode; // 0x20
	public UIKeyBinding.Modifier modifier; // 0x24
	public UIKeyBinding.Action action; // 0x28
	private bool mIgnoreUp; // 0x2C
	private bool mIsInput; // 0x2D
	private bool mPress; // 0x2E

	// Properties
	public string captionText { get; }

	// Methods

	// RVA: 0x13E9DA0 Offset: 0x13E9DA0 VA: 0x13E9DA0
	public string get_captionText() { }

	// RVA: 0x13E9E6C Offset: 0x13E9E6C VA: 0x13E9E6C
	public static bool IsBound(KeyCode key) { }

	// RVA: 0x13E9FF0 Offset: 0x13E9FF0 VA: 0x13E9FF0 Slot: 4
	protected virtual void OnEnable() { }

	// RVA: 0x13EA100 Offset: 0x13EA100 VA: 0x13EA100 Slot: 5
	protected virtual void OnDisable() { }

	// RVA: 0x13EA1A4 Offset: 0x13EA1A4 VA: 0x13EA1A4 Slot: 6
	protected virtual void Start() { }

	// RVA: 0x13EA2D8 Offset: 0x13EA2D8 VA: 0x13EA2D8 Slot: 7
	protected virtual void OnSubmit() { }

	// RVA: 0x13EA3E8 Offset: 0x13EA3E8 VA: 0x13EA3E8 Slot: 8
	protected virtual bool IsModifierActive() { }

	// RVA: 0x13EA740 Offset: 0x13EA740 VA: 0x13EA740 Slot: 9
	protected virtual void Update() { }

	// RVA: 0x13EA9F8 Offset: 0x13EA9F8 VA: 0x13EA9F8 Slot: 10
	protected virtual void OnBindingPress(bool pressed) { }

	// RVA: 0x13EAACC Offset: 0x13EAACC VA: 0x13EAACC Slot: 11
	protected virtual void OnBindingClick() { }

	// RVA: 0x13EAB64 Offset: 0x13EAB64 VA: 0x13EAB64 Slot: 3
	public override string ToString() { }

	// RVA: 0x13EAC7C Offset: 0x13EAC7C VA: 0x13EAC7C
	public static bool GetKeyCode(string text, out KeyCode key, out UIKeyBinding.Modifier modifier) { }

	// RVA: 0x13EB060 Offset: 0x13EB060 VA: 0x13EB060
	public void .ctor() { }

	// RVA: 0x13EB068 Offset: 0x13EB068 VA: 0x13EB068
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Action // TypeDefIndex: 41552
{

	// Fields
	public int value__; // 0x0
	public const UIKeyBinding.Action PressAndClick = 0;
	public const UIKeyBinding.Action Select = 1;
	public const UIKeyBinding.Action All = 2;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Modifier // TypeDefIndex: 41553
{

	// Fields
	public int value__; // 0x0
	public const UIKeyBinding.Modifier Any = 0;
	public const UIKeyBinding.Modifier Shift = 1;
	public const UIKeyBinding.Modifier Control = 2;
	public const UIKeyBinding.Modifier Alt = 3;
	public const UIKeyBinding.Modifier None = 4;
}
