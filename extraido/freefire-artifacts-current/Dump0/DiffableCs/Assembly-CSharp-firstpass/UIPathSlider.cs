// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/NGUI Path Slider")]
public class UIPathSlider : UISlider // TypeDefIndex: 41802
{

	// Fields
	public Transform m_PathTrans; // 0xB0
	public int m_PathStep; // 0xB8
	private Transform[] m_Anchors; // 0xC0
	private Vector3[] m_Points; // 0xC8
	private Vector3[] m_Samples; // 0xD0
	private bool m_Init; // 0xD8

	// Methods

	// RVA: 0x13EFD1C Offset: 0x13EFD1C VA: 0x13EFD1C Slot: 5
	protected override void OnStart() { }

	// RVA: 0x13EFFC0 Offset: 0x13EFFC0 VA: 0x13EFFC0 Slot: 7
	public override void ForceUpdate() { }

	// RVA: 0x13F0304 Offset: 0x13F0304 VA: 0x13F0304 Slot: 6
	protected override float LocalToValue(Vector2 localPos) { }

	[ContextMenu("Recalculate")]
	// RVA: 0x13EFD44 Offset: 0x13EFD44 VA: 0x13EFD44
	public void Recalculate() { }

	// RVA: 0x13F05E8 Offset: 0x13F05E8 VA: 0x13F05E8
	private void ClearPath() { }

	// RVA: 0x13F00D4 Offset: 0x13F00D4 VA: 0x13F00D4
	private bool CheckRecalculate() { }

	// RVA: 0x13F0630 Offset: 0x13F0630 VA: 0x13F0630
	private void BuildSamples() { }

	// RVA: 0x13F079C Offset: 0x13F079C VA: 0x13F079C
	private Vector3 BezierInterpolation(float t, Vector3[] points) { }

	// RVA: 0x13F012C Offset: 0x13F012C VA: 0x13F012C
	private Vector3 GetLocalPoint(float sliderValue) { }

	// RVA: 0x13F03B0 Offset: 0x13F03B0 VA: 0x13F03B0
	private float LocalToPathValue(Vector2 localPos) { }

	// RVA: 0x13F0AA8 Offset: 0x13F0AA8 VA: 0x13F0AA8
	private bool TryGetPointAtAxis(float axis, float expectedPathValue, out Vector3 point) { }

	// RVA: 0x13F0D10 Offset: 0x13F0D10 VA: 0x13F0D10
	private float GetClosestPathValue(Vector2 localPos) { }

	// RVA: 0x13F0CE0 Offset: 0x13F0CE0 VA: 0x13F0CE0
	private float GetAxis(Vector2 value) { }

	// RVA: 0x13F0A78 Offset: 0x13F0A78 VA: 0x13F0A78
	private float GetAxis(Vector3 value) { }

	// RVA: 0x13F0E24 Offset: 0x13F0E24 VA: 0x13F0E24
	private Vector2 ToVector2(Vector3 value) { }

	// RVA: 0x13F0E28 Offset: 0x13F0E28 VA: 0x13F0E28
	public void .ctor() { }
}
