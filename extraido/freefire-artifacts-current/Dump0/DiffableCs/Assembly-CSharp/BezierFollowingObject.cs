// Dll : Assembly-CSharp.dll
// Namespace: 
public class BezierFollowingObject : ReusableObject // TypeDefIndex: 91
{

	// Fields
	public float DefaultFollowTime; // 0x48
	private Transform m_Target; // 0x50
	private Vector3 m_StartPoint; // 0x58
	private Vector3 m_TurnPoint; // 0x64
	private float m_FollowTime; // 0x70
	private float m_StartTime; // 0x74

	// Methods

	// RVA: 0x154A1E4 Offset: 0x154A1E4 VA: 0x154A1E4
	public static void StartFollowing(Transform owner, Transform target, Vector3 startPoint, Vector3 turnPoint, bool isUseDefaultTime = true, float followTime = 0.5) { }

	// RVA: 0x154A404 Offset: 0x154A404 VA: 0x154A404
	public void StartFollow(Transform target, Vector3 startPoint, Vector3 turnPoint, float followTime) { }

	// RVA: 0x154A48C Offset: 0x154A48C VA: 0x154A48C
	private void Update() { }

	// RVA: 0x154A640 Offset: 0x154A640 VA: 0x154A640
	private Vector3 GetCurPoint(float t) { }

	// RVA: 0x154A6D8 Offset: 0x154A6D8 VA: 0x154A6D8
	public void .ctor() { }
}
