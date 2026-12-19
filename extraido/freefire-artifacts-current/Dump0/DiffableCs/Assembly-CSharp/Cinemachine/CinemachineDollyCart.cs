// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
[ExecuteAlways]
[DocumentationSorting]
public class CinemachineDollyCart : MonoBehaviour // TypeDefIndex: 1436
{

	// Fields
	[Tooltip("The path to follow")]
	public CinemachinePathBase m_Path; // 0x20
	[Tooltip("When to move the cart, if Velocity is non-zero")]
	public CinemachineDollyCart.UpdateMethod m_UpdateMethod; // 0x28
	[Tooltip("How to interpret the Path Position.  If set to Path Units, values are as follows: 0 represents the first waypoint on the path, 1 is the second, and so on.  Values in-between are points on the path in between the waypoints.  If set to Distance, then Path Position represents distance along the path.")]
	public CinemachinePathBase.PositionUnits m_PositionUnits; // 0x2C
	[FormerlySerializedAs("m_Velocity")]
	[Tooltip("Move the cart with this speed along the path.  The value is interpreted according to the Position Units setting.")]
	public float m_Speed; // 0x30
	[Tooltip("The position along the path at which the cart will be placed.  This can be animated directly or, if the velocity is non-zero, will be updated automatically.  The value is interpreted according to the Position Units setting.")]
	[FormerlySerializedAs("m_CurrentDistance")]
	public float m_Position; // 0x34

	// Methods

	// RVA: 0x1FFDA18 Offset: 0x1FFDA18 VA: 0x1FFDA18
	private void FixedUpdate() { }

	// RVA: 0x1FFDBBC Offset: 0x1FFDBBC VA: 0x1FFDBBC
	private void Update() { }

	// RVA: 0x1FFDC8C Offset: 0x1FFDC8C VA: 0x1FFDC8C
	private void LateUpdate() { }

	// RVA: 0x1FFDA64 Offset: 0x1FFDA64 VA: 0x1FFDA64
	private void SetCartPosition(float distanceAlongPath) { }

	// RVA: 0x1FFDD68 Offset: 0x1FFDD68 VA: 0x1FFDD68
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UpdateMethod // TypeDefIndex: 1435
{

	// Fields
	public int value__; // 0x0
	public const CinemachineDollyCart.UpdateMethod Update = 0;
	public const CinemachineDollyCart.UpdateMethod FixedUpdate = 1;
	public const CinemachineDollyCart.UpdateMethod LateUpdate = 2;
}
