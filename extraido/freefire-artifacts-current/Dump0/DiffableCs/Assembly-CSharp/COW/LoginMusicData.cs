// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LoginMusicData : CSVBaseData, IGetId // TypeDefIndex: 11653
{

	// Fields
	public uint ID; // 0x10
	public string Region; // 0x18
	public ResourceID ResourceName; // 0x20
	public string StartTime; // 0x28
	public string EndTime; // 0x30

	// Methods

	// RVA: 0x4CB7388 Offset: 0x4CB7388 VA: 0x4CB7388 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4CB73E4 Offset: 0x4CB73E4 VA: 0x4CB73E4 Slot: 14
	public uint GetId() { }

	// RVA: 0x4CB743C Offset: 0x4CB743C VA: 0x4CB743C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4CB7494 Offset: 0x4CB7494 VA: 0x4CB7494 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4CB74EC Offset: 0x4CB74EC VA: 0x4CB74EC Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4CB7668 Offset: 0x4CB7668 VA: 0x4CB7668
	public void .ctor() { }

	// RVA: 0x4CB76F0 Offset: 0x4CB76F0 VA: 0x4CB76F0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4CB773C Offset: 0x4CB773C VA: 0x4CB773C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4CB7744 Offset: 0x4CB7744 VA: 0x4CB7744
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4CB774C Offset: 0x4CB774C VA: 0x4CB774C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
