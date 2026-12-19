// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UserControlTouchData // TypeDefIndex: 38810
{

	// Fields
	public UserControlTouchInfo TouchInfo; // 0x10
	public UserControlTouchInfo LastTouchInfo; // 0x18
	private bool m_IsTouched; // 0x20
	private bool m_IsActuallyMoved; // 0x21
	private Vector3 m_StartScreenPos; // 0x24
	private Vector3 m_CurrentScreenPos; // 0x30
	private float m_ActuallyMovedDistance; // 0x3C
	private Vector3 m_CachedScreenPos; // 0x40

	// Methods

	// RVA: 0x715827C Offset: 0x715827C VA: 0x715827C
	public void .ctor(float actually_move_dist) { }

	// RVA: 0x715D3FC Offset: 0x715D3FC VA: 0x715D3FC
	public void OnBegin(Vector3 startPos) { }

	// RVA: 0x715D4B4 Offset: 0x715D4B4 VA: 0x715D4B4
	public void OnEnd() { }

	// RVA: 0x71630A4 Offset: 0x71630A4 VA: 0x71630A4
	public void OnStationary(Vector3 curPos) { }

	// RVA: 0x715D57C Offset: 0x715D57C VA: 0x715D57C
	public void OnMove(Vector3 lastPos, Vector3 curPos) { }

	// RVA: 0x715E270 Offset: 0x715E270 VA: 0x715E270
	public bool HaveCachedTouchPos() { }

	// RVA: 0x71630B0 Offset: 0x71630B0 VA: 0x71630B0
	public bool IsTouched() { }

	// RVA: 0x715E430 Offset: 0x715E430 VA: 0x715E430
	public Vector3 GetCachedTouchPos() { }

	// RVA: 0x715D5D0 Offset: 0x715D5D0 VA: 0x715D5D0
	public void ClearTouchInfo() { }
}
