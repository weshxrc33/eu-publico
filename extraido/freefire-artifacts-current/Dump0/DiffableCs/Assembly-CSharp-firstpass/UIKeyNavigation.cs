// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Interaction/Key Navigation")]
public class UIKeyNavigation : MonoBehaviour // TypeDefIndex: 41556
{

	// Fields
	public static BetterList<UIKeyNavigation> list; // 0x0
	public UIKeyNavigation.Constraint constraint; // 0x20
	public GameObject onUp; // 0x28
	public GameObject onDown; // 0x30
	public GameObject onLeft; // 0x38
	public GameObject onRight; // 0x40
	public GameObject onClick; // 0x48
	public GameObject onTab; // 0x50
	public bool startsSelected; // 0x58
	private bool mStarted; // 0x59
	public static int mLastFrame; // 0x8

	// Properties
	public static UIKeyNavigation current { get; }
	public bool isColliderEnabled { get; }

	// Methods

	// RVA: 0x13EB0FC Offset: 0x13EB0FC VA: 0x13EB0FC
	public static UIKeyNavigation get_current() { }

	// RVA: 0x13EB204 Offset: 0x13EB204 VA: 0x13EB204
	public bool get_isColliderEnabled() { }

	// RVA: 0x13DBE24 Offset: 0x13DBE24 VA: 0x13DBE24 Slot: 4
	protected virtual void OnEnable() { }

	// RVA: 0x13EB374 Offset: 0x13EB374 VA: 0x13EB374
	private void Start() { }

	// RVA: 0x13EB420 Offset: 0x13EB420 VA: 0x13EB420 Slot: 5
	protected virtual void OnDisable() { }

	// RVA: 0x13EB4C4 Offset: 0x13EB4C4 VA: 0x13EB4C4
	private static bool IsActive(GameObject go) { }

	// RVA: 0x13EB65C Offset: 0x13EB65C VA: 0x13EB65C
	public GameObject GetLeft() { }

	// RVA: 0x13EBB64 Offset: 0x13EBB64 VA: 0x13EBB64
	public GameObject GetRight() { }

	// RVA: 0x13EBC68 Offset: 0x13EBC68 VA: 0x13EBC68
	public GameObject GetUp() { }

	// RVA: 0x13EBD6C Offset: 0x13EBD6C VA: 0x13EBD6C
	public GameObject GetDown() { }

	// RVA: 0x13EB760 Offset: 0x13EB760 VA: 0x13EB760
	public GameObject Get(Vector3 myDir, float x = 1, float y = 1) { }

	// RVA: 0x13EBE70 Offset: 0x13EBE70 VA: 0x13EBE70
	protected static Vector3 GetCenter(GameObject go) { }

	// RVA: 0x13EC1A8 Offset: 0x13EC1A8 VA: 0x13EC1A8 Slot: 6
	public virtual void OnNavigate(KeyCode key) { }

	// RVA: 0x13EC364 Offset: 0x13EC364 VA: 0x13EC364 Slot: 7
	public virtual void OnKey(KeyCode key) { }

	// RVA: 0x13EC7FC Offset: 0x13EC7FC VA: 0x13EC7FC Slot: 8
	protected virtual void OnClick() { }

	// RVA: 0x13DBFF8 Offset: 0x13DBFF8 VA: 0x13DBFF8
	public void .ctor() { }

	// RVA: 0x13EC8E4 Offset: 0x13EC8E4 VA: 0x13EC8E4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Constraint // TypeDefIndex: 41555
{

	// Fields
	public int value__; // 0x0
	public const UIKeyNavigation.Constraint None = 0;
	public const UIKeyNavigation.Constraint Vertical = 1;
	public const UIKeyNavigation.Constraint Horizontal = 2;
	public const UIKeyNavigation.Constraint Explicit = 3;
}
