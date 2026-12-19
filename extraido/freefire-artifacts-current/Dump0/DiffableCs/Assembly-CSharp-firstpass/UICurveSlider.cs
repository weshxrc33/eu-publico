// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class UICurveSlider : UISlider // TypeDefIndex: 41770
{

	// Fields
	public Transform m_PathTrans; // 0xB0
	private Transform[] anchor; // 0xB8
	private Vector3[] points; // 0xC0
	private bool mInit; // 0xC8

	// Methods

	// RVA: 0x15184DC Offset: 0x15184DC VA: 0x15184DC Slot: 5
	protected override void OnStart() { }

	// RVA: 0x1518750 Offset: 0x1518750 VA: 0x1518750 Slot: 7
	public override void ForceUpdate() { }

	// RVA: 0x1518C28 Offset: 0x1518C28 VA: 0x1518C28
	private Vector3 bezier_interpolation_func(float t, Vector3[] points) { }

	[ContextMenu("Execute")]
	// RVA: 0x1518504 Offset: 0x1518504 VA: 0x1518504
	private void Recalculate() { }

	// RVA: 0x1518F20 Offset: 0x1518F20 VA: 0x1518F20
	private Vector3 GetWorldPoint(Vector3 localPoint) { }

	// RVA: 0x1518F6C Offset: 0x1518F6C VA: 0x1518F6C
	public void .ctor() { }
}
