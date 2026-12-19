// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
[ExecuteInEditMode]
[RequireComponent]
public class LineMovePlatformController : MovePlatformController // TypeDefIndex: 36033
{

	// Fields
	public List<LineMovePlatformController.MoveData> moveDataList; // 0x20
	private bool GGNHBDCACGF; // 0x28

	// Methods

	// RVA: 0x661AE4C Offset: 0x661AE4C VA: 0x661AE4C
	private void Start() { }

	// RVA: 0x661B134 Offset: 0x661B134 VA: 0x661B134
	public void ResetMoveInEdiotr(bool FMBAOOFNDFI) { }

	// RVA: 0x661B4AC Offset: 0x661B4AC VA: 0x661B4AC
	private void Update() { }

	// RVA: 0x661B50C Offset: 0x661B50C VA: 0x661B50C
	public void UpdateClientMove() { }

	// RVA: 0x661BDE0 Offset: 0x661BDE0 VA: 0x661BDE0
	public void CreateMoveData() { }

	// RVA: 0x661C0EC Offset: 0x661C0EC VA: 0x661C0EC
	public void RefreshPathNode() { }

	// RVA: 0x661AFE8 Offset: 0x661AFE8 VA: 0x661AFE8
	public void ClearAll() { }

	// RVA: 0x661BCB8 Offset: 0x661BCB8 VA: 0x661BCB8
	public Quaternion LookRotation(Vector3 ILHOJJIPCFF) { }

	// RVA: 0x661C4FC Offset: 0x661C4FC VA: 0x661C4FC
	private Quaternion EEMHOAKDFPK(Vector3 NDGLAHAGMGE, Vector3 MAOEEOOMMFF) { }

	// RVA: 0x661C904 Offset: 0x661C904 VA: 0x661C904
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class MoveData // TypeDefIndex: 36032
{

	// Fields
	public Transform m_MovePlatform; // 0x10
	public float m_MoveSpeed; // 0x18
	public bool m_IsNeedLoop; // 0x1C
	public bool m_IsFaceToFoward; // 0x1D
	public float m_RotSpeed; // 0x20
	public bool m_IsHitKillPlayer; // 0x24
	public bool EndToTurn; // 0x25
	public List<Transform> m_MoveLine; // 0x28
	[HideInInspector]
	public int curTargetNodeIndex; // 0x30
	[HideInInspector]
	public bool isMovingForward; // 0x34
	[HideInInspector]
	public bool isArrive; // 0x35
	[HideInInspector]
	public Vector3 curMoveDirection; // 0x38
	[HideInInspector]
	public Transform pathNodeRoot; // 0x48

	// Methods

	// RVA: 0x661C990 Offset: 0x661C990 VA: 0x661C990
	public void .ctor() { }
}
