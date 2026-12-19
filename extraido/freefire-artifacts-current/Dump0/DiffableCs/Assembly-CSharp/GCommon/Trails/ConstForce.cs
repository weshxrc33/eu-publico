// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Trails
public class ConstForce : MonoBehaviour // TypeDefIndex: 39487
{

	// Fields
	public List<SmokePlume> trails; // 0x20
	public ConstForce.AxisType axis; // 0x28
	public float speed; // 0x2C

	// Methods

	// RVA: 0x7318974 Offset: 0x7318974 VA: 0x7318974
	private void Start() { }

	// RVA: 0x7318978 Offset: 0x7318978 VA: 0x7318978
	private void Update() { }

	// RVA: 0x7318AB8 Offset: 0x7318AB8 VA: 0x7318AB8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AxisType // TypeDefIndex: 39486
{

	// Fields
	public int value__; // 0x0
	public const ConstForce.AxisType X = 0;
	public const ConstForce.AxisType Y = 1;
	public const ConstForce.AxisType Z = 2;
}
