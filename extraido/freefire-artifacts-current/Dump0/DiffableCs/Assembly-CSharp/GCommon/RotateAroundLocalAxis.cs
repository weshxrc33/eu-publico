// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class RotateAroundLocalAxis : MonoBehaviour // TypeDefIndex: 38971
{

	// Fields
	public RotateAroundLocalAxis.ERotateAxis Axis; // 0x20
	public float Speed; // 0x24
	private Vector3 m_RotationAxis; // 0x28

	// Methods

	// RVA: 0x71A5B30 Offset: 0x71A5B30 VA: 0x71A5B30
	private void Start() { }

	// RVA: 0x71A5C08 Offset: 0x71A5C08 VA: 0x71A5C08
	private void Update() { }

	// RVA: 0x71A5C74 Offset: 0x71A5C74 VA: 0x71A5C74
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ERotateAxis // TypeDefIndex: 38970
{

	// Fields
	public int value__; // 0x0
	public const RotateAroundLocalAxis.ERotateAxis X = 0;
	public const RotateAroundLocalAxis.ERotateAxis Y = 1;
	public const RotateAroundLocalAxis.ERotateAxis Z = 2;
}
