// Dll : Assembly-CSharp.dll
// Namespace: 
[ExecuteInEditMode]
[RequireComponent]
public class CameraPanZoom : MonoBehaviour // TypeDefIndex: 743
{

	// Fields
	[SerializeField]
	private float panX; // 0x20
	[SerializeField]
	private float panY; // 0x24
	private Camera _cam; // 0x28
	private Matrix4x4 _savedProjection; // 0x30
	private bool _appliedThisFrame; // 0x70

	// Properties
	public float PanX { get; }
	public float PanY { get; }

	// Methods

	// RVA: 0x6FAC71C Offset: 0x6FAC71C VA: 0x6FAC71C
	private void OnEnable() { }

	// RVA: 0x6FAC780 Offset: 0x6FAC780 VA: 0x6FAC780
	public float get_PanX() { }

	// RVA: 0x6FAC788 Offset: 0x6FAC788 VA: 0x6FAC788
	public float get_PanY() { }

	// RVA: 0x6FAC790 Offset: 0x6FAC790 VA: 0x6FAC790
	public void SetPan(float x, float y, bool reset = false) { }

	// RVA: 0x6FAC9C8 Offset: 0x6FAC9C8 VA: 0x6FAC9C8
	private void OnDisable() { }

	// RVA: 0x6FACB58 Offset: 0x6FACB58 VA: 0x6FACB58
	private void OnPreCull() { }

	// RVA: 0x6FACF28 Offset: 0x6FACF28 VA: 0x6FACF28
	private void OnPostRender() { }

	// RVA: 0x6FAC904 Offset: 0x6FAC904 VA: 0x6FAC904
	private void Restore() { }

	// RVA: 0x6FACDE8 Offset: 0x6FACDE8 VA: 0x6FACDE8
	private static Matrix4x4 BuildProjectionMatrix(Camera cam) { }

	// RVA: 0x6FACEF0 Offset: 0x6FACEF0 VA: 0x6FACEF0
	private static void ApplyPanXY(ref Matrix4x4 p, float x, float y, bool orthographic) { }

	// RVA: 0x6FACFEC Offset: 0x6FACFEC VA: 0x6FACFEC
	public void .ctor() { }
}
