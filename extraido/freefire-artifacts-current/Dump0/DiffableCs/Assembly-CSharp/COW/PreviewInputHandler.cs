// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PreviewInputHandler : MonoBehaviour // TypeDefIndex: 13800
{

	// Fields
	private float RotateSensitivity; // 0x20
	private float CurrentPanAngle; // 0x24
	private Vector2 lastTouchPos; // 0x28
	private bool InputEnable; // 0x30
	public List<GameObject> m_PreviewTransList; // 0x38

	// Methods

	// RVA: 0x6A28A54 Offset: 0x6A28A54 VA: 0x6A28A54
	public void SetPreviewInputEnable(bool flag) { }

	// RVA: 0x6A28AB4 Offset: 0x6A28AB4 VA: 0x6A28AB4
	private void Start() { }

	// RVA: 0x6A28CF4 Offset: 0x6A28CF4 VA: 0x6A28CF4
	private void OnDestroy() { }

	// RVA: 0x6A28FC0 Offset: 0x6A28FC0 VA: 0x6A28FC0
	private void FingerSet(LeanFinger finger) { }

	// RVA: 0x6A29380 Offset: 0x6A29380 VA: 0x6A29380
	private void FingerDown(LeanFinger finger) { }

	// RVA: 0x6A29064 Offset: 0x6A29064 VA: 0x6A29064
	public static bool IsOverGUIElements(Vector2 screenPosition) { }

	// RVA: 0x6A2916C Offset: 0x6A2916C VA: 0x6A2916C
	private void RotateList(float angle, float angledelta = 0) { }

	// RVA: 0x6A293F4 Offset: 0x6A293F4 VA: 0x6A293F4
	private void Update() { }

	// RVA: 0x6A29448 Offset: 0x6A29448 VA: 0x6A29448
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum MouseButton // TypeDefIndex: 13799
{

	// Fields
	public int value__; // 0x0
	public const PreviewInputHandler.MouseButton Left = 0;
	public const PreviewInputHandler.MouseButton Right = 1;
	public const PreviewInputHandler.MouseButton Middle = 2;
	public const PreviewInputHandler.MouseButton None = 3;
}
