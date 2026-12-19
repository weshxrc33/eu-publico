// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Interaction/Button Message (Legacy)")]
public class UIButtonMessage : MonoBehaviour // TypeDefIndex: 41524
{

	// Fields
	public GameObject target; // 0x20
	public string functionName; // 0x28
	public UIButtonMessage.Trigger trigger; // 0x30
	public bool includeChildren; // 0x34
	private bool mStarted; // 0x35

	// Methods

	// RVA: 0x13DC000 Offset: 0x13DC000 VA: 0x13DC000
	private void Start() { }

	// RVA: 0x13DC00C Offset: 0x13DC00C VA: 0x13DC00C
	private void OnEnable() { }

	// RVA: 0x13DC0C8 Offset: 0x13DC0C8 VA: 0x13DC0C8
	private void OnHover(bool isOver) { }

	// RVA: 0x13DC2E8 Offset: 0x13DC2E8 VA: 0x13DC2E8
	private void OnPress(bool isPressed) { }

	// RVA: 0x13DC33C Offset: 0x13DC33C VA: 0x13DC33C
	private void OnSelect(bool isSelected) { }

	// RVA: 0x13DC424 Offset: 0x13DC424 VA: 0x13DC424
	private void OnClick() { }

	// RVA: 0x13DC464 Offset: 0x13DC464 VA: 0x13DC464
	private void OnDoubleClick() { }

	// RVA: 0x13DC11C Offset: 0x13DC11C VA: 0x13DC11C
	private void Send() { }

	// RVA: 0x13DC4A8 Offset: 0x13DC4A8 VA: 0x13DC4A8
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum Trigger // TypeDefIndex: 41523
{

	// Fields
	public int value__; // 0x0
	public const UIButtonMessage.Trigger OnClick = 0;
	public const UIButtonMessage.Trigger OnMouseOver = 1;
	public const UIButtonMessage.Trigger OnMouseOut = 2;
	public const UIButtonMessage.Trigger OnPress = 3;
	public const UIButtonMessage.Trigger OnRelease = 4;
	public const UIButtonMessage.Trigger OnDoubleClick = 5;
}
