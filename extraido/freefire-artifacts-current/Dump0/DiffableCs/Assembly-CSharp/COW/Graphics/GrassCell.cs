// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
[Serializable]
public class GrassCell : BaseCustomSerializedObject // TypeDefIndex: 32575
{

	// Fields
	public GrassSubCell[] m_subCells; // 0x10
	public Vector3 m_position; // 0x18
	public bool m_hassGrass; // 0x24

	// Methods

	// RVA: 0x5668F84 Offset: 0x5668F84 VA: 0x5668F84
	public void .ctor() { }

	// RVA: 0x5668F8C Offset: 0x5668F8C VA: 0x5668F8C
	public void .ctor(Vector3 pos) { }

	// RVA: 0x5669024 Offset: 0x5669024 VA: 0x5669024 Slot: 4
	protected override void OnBinaryRead(ref BinaryReader reader) { }

	// RVA: 0x56692A8 Offset: 0x56692A8 VA: 0x56692A8 Slot: 5
	protected override void OnBinaryWrite(ref BinaryWriter writer) { }

	// RVA: 0x5669498 Offset: 0x5669498 VA: 0x5669498 Slot: 6
	protected override void OnJsonRead(JsonData json_data) { }

	// RVA: 0x56697B0 Offset: 0x56697B0 VA: 0x56697B0 Slot: 7
	protected override void OnJsonWrite(ref JsonWriter writer) { }

	// RVA: 0x56699C4 Offset: 0x56699C4 VA: 0x56699C4
	public void <>iFixBaseProxy_OnBinaryRead(ref BinaryReader P0) { }

	// RVA: 0x5669A20 Offset: 0x5669A20 VA: 0x5669A20
	public void <>iFixBaseProxy_OnBinaryWrite(ref BinaryWriter P0) { }
}
