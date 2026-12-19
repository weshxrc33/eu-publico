// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class UGCRockSystem : MonoBehaviour // TypeDefIndex: 32644
{

	// Fields
	public List<GameObject> m_RockTypes; // 0x20
	private Dictionary<string, List<GameObject>> m_SceneRocks; // 0x28
	private Dictionary<string, List<UGCRockSystem.RockDistributionData>> m_SceneRockDistributionDatas; // 0x30
	private List<GameObject> Rocks; // 0x38
	private List<GameObject> RockInst; // 0x40

	// Methods

	// RVA: 0x56B40BC Offset: 0x56B40BC VA: 0x56B40BC
	private List<GameObject> buildRockMesh(string sceneID) { }

	// RVA: 0x56B5454 Offset: 0x56B5454 VA: 0x56B5454
	public bool LoadFERockData(string sceneid, byte[] data) { }

	// RVA: 0x56B54D0 Offset: 0x56B54D0 VA: 0x56B54D0
	private bool LoadFERockDataNew_i(string sceneid, byte[] data) { }

	// RVA: 0x56B5D00 Offset: 0x56B5D00 VA: 0x56B5D00
	public void ReleaseFERockData(string sceneid) { }

	// RVA: 0x56B5F60 Offset: 0x56B5F60 VA: 0x56B5F60
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class RockDistributionData : BaseCustomSerializedObject // TypeDefIndex: 32643
{

	// Fields
	public int m_meshID; // 0x10
	public Vector3 m_position; // 0x14
	public Vector3 m_scale; // 0x20
	public Quaternion m_rotation; // 0x2C

	// Methods

	// RVA: 0x56B5CF8 Offset: 0x56B5CF8 VA: 0x56B5CF8
	public void .ctor() { }

	// RVA: 0x56B60B8 Offset: 0x56B60B8 VA: 0x56B60B8 Slot: 6
	protected override void OnJsonRead(JsonData json_data) { }

	// RVA: 0x56B61AC Offset: 0x56B61AC VA: 0x56B61AC Slot: 7
	protected override void OnJsonWrite(ref JsonWriter writer) { }

	// RVA: 0x56B62A8 Offset: 0x56B62A8 VA: 0x56B62A8 Slot: 4
	protected override void OnBinaryRead(ref BinaryReader reader) { }

	// RVA: 0x56B63C8 Offset: 0x56B63C8 VA: 0x56B63C8 Slot: 5
	protected override void OnBinaryWrite(ref BinaryWriter writer) { }

	// RVA: 0x56B64F0 Offset: 0x56B64F0 VA: 0x56B64F0
	public void <>iFixBaseProxy_OnBinaryRead(ref BinaryReader P0) { }

	// RVA: 0x56B64F8 Offset: 0x56B64F8 VA: 0x56B64F8
	public void <>iFixBaseProxy_OnBinaryWrite(ref BinaryWriter P0) { }
}
