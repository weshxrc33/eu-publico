// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MouseOrTouch // TypeDefIndex: 27858
{

	// Fields
	public KeyCode key; // 0x10
	public Vector2 pos; // 0x14
	public Vector2 lastPos; // 0x1C
	public Vector2 dragStartPos; // 0x24
	public Vector2 delta; // 0x2C
	public Vector2 totalDelta; // 0x34
	public GameObject last; // 0x40
	public GameObject current; // 0x48
	public GameObject pressed; // 0x50
	public GameObject dragged; // 0x58
	public float pressTime; // 0x60
	public float clickTime; // 0x64
	public bool touchBegan; // 0x68
	public bool pressStarted; // 0x69
	public bool dragStarted; // 0x6A

	// Properties
	public float deltaTime { get; }

	// Methods

	// RVA: 0x4FB504C Offset: 0x4FB504C VA: 0x4FB504C
	public float get_deltaTime() { }

	// RVA: 0x4FB50B8 Offset: 0x4FB50B8 VA: 0x4FB50B8
	public void .ctor() { }
}
