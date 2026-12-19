// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Interaction/Drag-Resize Widget")]
public class UIDragResize : MonoBehaviour // TypeDefIndex: 41542
{

	// Fields
	public UIWidget target; // 0x20
	public UIWidget.Pivot pivot; // 0x28
	public int minWidth; // 0x2C
	public int minHeight; // 0x30
	public int maxWidth; // 0x34
	public int maxHeight; // 0x38
	public bool updateAnchors; // 0x3C
	private Plane mPlane; // 0x40
	private Vector3 mRayPos; // 0x50
	private Vector3 mLocalPos; // 0x5C
	private int mWidth; // 0x68
	private int mHeight; // 0x6C
	private bool mDragging; // 0x70

	// Methods

	// RVA: 0x13E5974 Offset: 0x13E5974 VA: 0x13E5974
	private void OnDragStart() { }

	// RVA: 0x13E5D14 Offset: 0x13E5D14 VA: 0x13E5D14
	private void OnDrag(Vector2 delta) { }

	// RVA: 0x13E6038 Offset: 0x13E6038 VA: 0x13E6038
	private void OnDragEnd() { }

	// RVA: 0x13E6040 Offset: 0x13E6040 VA: 0x13E6040
	public void .ctor() { }
}
