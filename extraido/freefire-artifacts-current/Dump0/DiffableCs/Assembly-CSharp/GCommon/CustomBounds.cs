// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[DisallowMultipleComponent]
public class CustomBounds : MonoBehaviour // TypeDefIndex: 38600
{

	// Fields
	private const float MinBoundsSize = 0.001;
	[SerializeField]
	private bool m_UseCustomBounds; // 0x20
	[SerializeField]
	private Vector3 m_Center; // 0x24
	[SerializeField]
	private Vector3 m_Size; // 0x30

	// Properties
	public bool UseCustomBounds { get; set; }
	public Vector3 LocalCenter { get; }
	public Vector3 LocalSize { get; }

	// Methods

	// RVA: 0x70E132C Offset: 0x70E132C VA: 0x70E132C
	public bool get_UseCustomBounds() { }

	// RVA: 0x70E1334 Offset: 0x70E1334 VA: 0x70E1334
	public void set_UseCustomBounds(bool value) { }

	// RVA: 0x70E133C Offset: 0x70E133C VA: 0x70E133C
	public Vector3 get_LocalCenter() { }

	// RVA: 0x70E1348 Offset: 0x70E1348 VA: 0x70E1348
	public Vector3 get_LocalSize() { }

	// RVA: 0x70E1354 Offset: 0x70E1354 VA: 0x70E1354
	public Bounds GetLocalBounds() { }

	// RVA: 0x70E13D0 Offset: 0x70E13D0 VA: 0x70E13D0
	public Bounds GetWorldBounds() { }

	// RVA: 0x70E1688 Offset: 0x70E1688 VA: 0x70E1688
	public void SetLocalBounds(Vector3 center, Vector3 size) { }

	[ContextMenu("Fit From Child Renderers")]
	// RVA: 0x70E16C0 Offset: 0x70E16C0 VA: 0x70E16C0
	public void FitFromChildRenderers() { }

	// RVA: 0x70E1A48 Offset: 0x70E1A48 VA: 0x70E1A48
	private void OnValidate() { }

	// RVA: 0x70E13A8 Offset: 0x70E13A8 VA: 0x70E13A8
	private static Vector3 NormalizeSize(Vector3 size) { }

	// RVA: 0x70E155C Offset: 0x70E155C VA: 0x70E155C
	private static Bounds TransformBounds(Bounds localBounds, Matrix4x4 matrix) { }

	// RVA: 0x70E1A7C Offset: 0x70E1A7C VA: 0x70E1A7C
	public void .ctor() { }
}
