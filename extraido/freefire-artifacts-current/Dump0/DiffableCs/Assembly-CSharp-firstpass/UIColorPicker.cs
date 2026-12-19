// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[RequireComponent]
public class UIColorPicker : MonoBehaviour // TypeDefIndex: 41769
{

	// Fields
	public static UIColorPicker current; // 0x0
	public Color value; // 0x20
	public UIWidget selectionWidget; // 0x30
	public List<EventDelegate> onChange; // 0x38
	private Transform mTrans; // 0x40
	private UITexture mUITex; // 0x48
	private Texture2D mTex; // 0x50
	private UICamera mCam; // 0x58
	private Vector2 mPos; // 0x60
	private int mWidth; // 0x68
	private int mHeight; // 0x6C
	private static AnimationCurve mRed; // 0x8
	private static AnimationCurve mGreen; // 0x10
	private static AnimationCurve mBlue; // 0x18

	// Methods

	// RVA: 0x1516DA0 Offset: 0x1516DA0 VA: 0x1516DA0
	private void Start() { }

	// RVA: 0x1517D0C Offset: 0x1517D0C VA: 0x1517D0C
	private void OnDestroy() { }

	// RVA: 0x1517D84 Offset: 0x1517D84 VA: 0x1517D84
	private void OnPress(bool pressed) { }

	// RVA: 0x1518114 Offset: 0x1518114 VA: 0x1518114
	private void OnDrag(Vector2 delta) { }

	// RVA: 0x151814C Offset: 0x151814C VA: 0x151814C
	private void OnPan(Vector2 delta) { }

	// RVA: 0x1517E2C Offset: 0x1517E2C VA: 0x1517E2C
	private void Sample() { }

	// RVA: 0x15181C0 Offset: 0x15181C0 VA: 0x15181C0
	public void Select(Vector2 v) { }

	// RVA: 0x15179BC Offset: 0x15179BC VA: 0x15179BC
	public Vector2 Select(Color c) { }

	// RVA: 0x1517064 Offset: 0x1517064 VA: 0x1517064
	public static Color Sample(float x, float y) { }

	// RVA: 0x1518448 Offset: 0x1518448 VA: 0x1518448
	public void .ctor() { }
}
