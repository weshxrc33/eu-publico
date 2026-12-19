// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHDPetInputHandler : MonoBehaviour // TypeDefIndex: 16869
{

	// Fields
	public float PanMovementSensitivity; // 0x20
	public float RotateSensitivity; // 0x24
	private float CurrentPanAngle; // 0x28
	private bool m_isTouched; // 0x2C
	private Vector2 lastTouchPos; // 0x30
	private Vector2 tempLastTouchPos; // 0x38
	public bool InputEnable; // 0x40
	private const string TargetAreaName = "ItemRotateTouchArea";

	// Methods

	// RVA: 0x1F764B4 Offset: 0x1F764B4 VA: 0x1F764B4
	private void Start() { }

	// RVA: 0x1F767F4 Offset: 0x1F767F4 VA: 0x1F767F4
	private void OnDestroy() { }

	// RVA: 0x1F76B6C Offset: 0x1F76B6C VA: 0x1F76B6C
	private void FingerSet(LeanFinger finger) { }

	// RVA: 0x1F772B0 Offset: 0x1F772B0 VA: 0x1F772B0
	private void FingerDown(LeanFinger finger) { }

	// RVA: 0x1F7763C Offset: 0x1F7763C VA: 0x1F7763C
	private void FingerUp(LeanFinger finger) { }

	// RVA: 0x1F776BC Offset: 0x1F776BC VA: 0x1F776BC
	private void Update() { }

	// RVA: 0x1F77364 Offset: 0x1F77364 VA: 0x1F77364
	public bool IsTargetArea(Vector2 screenPosition) { }

	// RVA: 0x1F7704C Offset: 0x1F7704C VA: 0x1F7704C
	private void RotateItem() { }

	// RVA: 0x1F77718 Offset: 0x1F77718 VA: 0x1F77718
	public float GetCurrentPanAngle() { }

	// RVA: 0x1F77778 Offset: 0x1F77778 VA: 0x1F77778
	public void ResetPetRatation(float angle) { }

	// RVA: 0x1F777F0 Offset: 0x1F777F0 VA: 0x1F777F0
	public void EnableInput(bool v) { }

	// RVA: 0x1F77858 Offset: 0x1F77858 VA: 0x1F77858
	public void ResetPetInput() { }

	// RVA: 0x1F76C34 Offset: 0x1F76C34 VA: 0x1F76C34
	public bool CheckOnUIClick() { }

	// RVA: 0x1F778F4 Offset: 0x1F778F4 VA: 0x1F778F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum MouseButton // TypeDefIndex: 16868
{

	// Fields
	public int value__; // 0x0
	public const UIHDPetInputHandler.MouseButton Left = 0;
	public const UIHDPetInputHandler.MouseButton Right = 1;
	public const UIHDPetInputHandler.MouseButton Middle = 2;
	public const UIHDPetInputHandler.MouseButton None = 3;
}
