// Dll : Assembly-CSharp.dll
// Namespace: COW.DynamicPVS
public class DynamicPVSEventHandler // TypeDefIndex: 32167
{

	// Fields
	public Transform root; // 0x10
	public bool isBounds; // 0x18
	public Vector3 size; // 0x1C
	public float boundsCenterOffset; // 0x28
	public float ignoreGroundHeight; // 0x2C
	public Action<bool> callBack; // 0x30
	public DynamicPVSType type; // 0x38
	public bool isVisible; // 0x3C

	// Properties
	public bool isValid { get; }
	public Bounds Bounds { get; }

	// Methods

	// RVA: 0x5535DE0 Offset: 0x5535DE0 VA: 0x5535DE0
	public bool get_isValid() { }

	// RVA: 0x5535EB0 Offset: 0x5535EB0 VA: 0x5535EB0
	public Bounds get_Bounds() { }

	// RVA: 0x5535FD0 Offset: 0x5535FD0 VA: 0x5535FD0
	public void Clear() { }

	// RVA: 0x55360A8 Offset: 0x55360A8 VA: 0x55360A8
	public void .ctor() { }
}
