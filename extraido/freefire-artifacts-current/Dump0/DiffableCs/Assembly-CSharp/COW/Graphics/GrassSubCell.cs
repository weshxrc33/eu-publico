// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
[Serializable]
public class GrassSubCell : BaseCustomSerializedObject // TypeDefIndex: 32574
{

	// Fields
	[SerializeField]
	public List<int> m_grassList; // 0x10
	[SerializeField]
	public List<int> m_bushList; // 0x18
	public Vector3 m_position; // 0x20
	public int m_vertCount; // 0x2C
	public bool m_hassGrass; // 0x30
	public int m_updateCount; // 0x34

	// Methods

	// RVA: 0x5667AA0 Offset: 0x5667AA0 VA: 0x5667AA0
	public void .ctor() { }

	// RVA: 0x5667B58 Offset: 0x5667B58 VA: 0x5667B58
	public void .ctor(Vector3 pos, int vertCount = 0) { }

	// RVA: 0x5667C44 Offset: 0x5667C44 VA: 0x5667C44 Slot: 4
	protected override void OnBinaryRead(ref BinaryReader reader) { }

	// RVA: 0x566801C Offset: 0x566801C VA: 0x566801C Slot: 5
	protected override void OnBinaryWrite(ref BinaryWriter writer) { }

	// RVA: 0x566835C Offset: 0x566835C VA: 0x566835C Slot: 6
	protected override void OnJsonRead(JsonData json_data) { }

	// RVA: 0x56688CC Offset: 0x56688CC VA: 0x56688CC Slot: 7
	protected override void OnJsonWrite(ref JsonWriter writer) { }

	// RVA: 0x5668E04 Offset: 0x5668E04 VA: 0x5668E04
	public void <>iFixBaseProxy_OnBinaryRead(ref BinaryReader P0) { }

	// RVA: 0x5668EBC Offset: 0x5668EBC VA: 0x5668EBC
	public void <>iFixBaseProxy_OnBinaryWrite(ref BinaryWriter P0) { }
}
