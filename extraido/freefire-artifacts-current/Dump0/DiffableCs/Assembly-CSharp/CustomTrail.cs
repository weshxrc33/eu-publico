// Dll : Assembly-CSharp.dll
// Namespace: 
[RequireComponent]
public class CustomTrail : MonoBehaviour // TypeDefIndex: 758
{

	// Fields
	public Transform customSpace; // 0x20
	public float trailTime; // 0x28
	public float pointSpacing; // 0x2C
	private List<Vector3> localPoints; // 0x30
	private List<float> timeStamps; // 0x38
	private LineRenderer line; // 0x40

	// Methods

	// RVA: 0x6FAFB08 Offset: 0x6FAFB08 VA: 0x6FAFB08
	private void Start() { }

	// RVA: 0x6FAFEB4 Offset: 0x6FAFEB4 VA: 0x6FAFEB4
	private void Update() { }

	// RVA: 0x6FB023C Offset: 0x6FB023C VA: 0x6FB023C
	private float GetTime() { }

	// RVA: 0x6FAFC8C Offset: 0x6FAFC8C VA: 0x6FAFC8C
	private void AddPoint(Nullable<Vector3> localPos, Nullable<float> time) { }

	// RVA: 0x6FB0244 Offset: 0x6FB0244 VA: 0x6FB0244
	public void .ctor() { }
}
