// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UINB2RESYSMainEggWayPoint : MonoBehaviour // TypeDefIndex: 15101
{

	// Fields
	[Tooltip("Pass 为经过点，飞到后直接转向下一个点；Stay 为停留点，飞到后播待机动画，停够时间再飞往下一个点")]
	public UINB2RESYSMainEggWayPoint.EPointType PointType; // 0x20
	[Tooltip("停留点的停留秒数，经过点不生效")]
	public float StayDuration; // 0x24

	// Properties
	public bool IsStay { get; }

	// Methods

	// RVA: 0x1862FA0 Offset: 0x1862FA0 VA: 0x1862FA0
	public bool get_IsStay() { }

	// RVA: 0x18632B8 Offset: 0x18632B8 VA: 0x18632B8
	private void OnValidate() { }

	// RVA: 0x186331C Offset: 0x186331C VA: 0x186331C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EPointType // TypeDefIndex: 15100
{

	// Fields
	public int value__; // 0x0
	public const UINB2RESYSMainEggWayPoint.EPointType Pass = 0;
	public const UINB2RESYSMainEggWayPoint.EPointType Stay = 1;
}
