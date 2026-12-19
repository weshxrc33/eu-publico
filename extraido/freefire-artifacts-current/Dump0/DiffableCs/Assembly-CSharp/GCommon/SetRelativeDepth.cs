// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[AddComponentMenu("")]
public class SetRelativeDepth : MonoBehaviour, UISuspendable // TypeDefIndex: 39306
{

	// Fields
	public UIWidget widget; // 0x20
	public SetRelativeDepth.PositionType position; // 0x28
	public bool m_ChangeChildren; // 0x2C
	private int sortingOrder; // 0x30
	private int renderQueue; // 0x34
	private bool m_Suspended; // 0x38
	private UIPanel m_Panel; // 0x40
	private const bool updateEveryFrame = true;
	private List<Renderer> _CachedChildrenRenderers; // 0x48

	// Properties
	private List<Renderer> CachedChildrenRenderers { get; }

	// Methods

	// RVA: 0x72C108C Offset: 0x72C108C VA: 0x72C108C
	private List<Renderer> get_CachedChildrenRenderers() { }

	// RVA: 0x72C12B8 Offset: 0x72C12B8 VA: 0x72C12B8
	private void Start() { }

	// RVA: 0x72C12C0 Offset: 0x72C12C0 VA: 0x72C12C0
	private void OnValidate() { }

	// RVA: 0x72C12C8 Offset: 0x72C12C8 VA: 0x72C12C8
	private void LateUpdate() { }

	// RVA: 0x72C1378 Offset: 0x72C1378 VA: 0x72C1378
	private void RegisterUIPanel() { }

	// RVA: 0x72C14F0 Offset: 0x72C14F0 VA: 0x72C14F0
	private void UnregisterUIPanel() { }

	// RVA: 0x72C1668 Offset: 0x72C1668 VA: 0x72C1668 Slot: 4
	public void Suspend() { }

	// RVA: 0x72C1870 Offset: 0x72C1870 VA: 0x72C1870 Slot: 5
	public void Resume() { }

	// RVA: 0x72C1A78 Offset: 0x72C1A78 VA: 0x72C1A78
	private void OnEnable() { }

	// RVA: 0x72C1D80 Offset: 0x72C1D80 VA: 0x72C1D80
	private void OnDisable() { }

	// RVA: 0x72C0110 Offset: 0x72C0110 VA: 0x72C0110
	public void Refresh(bool isForce = false) { }

	// RVA: 0x72C1EF8 Offset: 0x72C1EF8 VA: 0x72C1EF8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PositionType // TypeDefIndex: 39305
{

	// Fields
	public int value__; // 0x0
	public const SetRelativeDepth.PositionType Above = 0;
	public const SetRelativeDepth.PositionType Behind = 1;
}
