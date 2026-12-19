// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BattleFlagConfigData : CSVBaseData, IGetId // TypeDefIndex: 11286
{

	// Fields
	public uint iID; // 0x10
	public uint LinkID; // 0x14
	public ResourceID resLobbyModel; // 0x18
	public ResourceID resModel; // 0x1C
	public ResourceID EffectRes; // 0x20
	public uint HandPoint; // 0x24
	public uint InfoMessage; // 0x28
	public Vector3 InfoRevision; // 0x2C

	// Methods

	// RVA: 0x4510520 Offset: 0x4510520 VA: 0x4510520 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x451057C Offset: 0x451057C VA: 0x451057C Slot: 14
	public uint GetId() { }

	// RVA: 0x45105D4 Offset: 0x45105D4 VA: 0x45105D4 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4510A58 Offset: 0x4510A58 VA: 0x4510A58
	public void .ctor() { }

	// RVA: 0x4510AE0 Offset: 0x4510AE0 VA: 0x4510AE0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4510B2C Offset: 0x4510B2C VA: 0x4510B2C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
