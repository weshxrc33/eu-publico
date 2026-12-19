// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RegionActivityData : CSVBaseData // TypeDefIndex: 13772
{

	// Fields
	public uint iID; // 0x10
	public string StyleType; // 0x18
	public int activityType; // 0x20
	public int Priority; // 0x24
	public string[] activityParams; // 0x28
	public bool PreLoad; // 0x30

	// Methods

	// RVA: 0x68FAAD0 Offset: 0x68FAAD0 VA: 0x68FAAD0
	public uint GetId() { }

	// RVA: 0x68FAB28 Offset: 0x68FAB28 VA: 0x68FAB28 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x68FAB84 Offset: 0x68FAB84 VA: 0x68FAB84 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x68FADC4 Offset: 0x68FADC4 VA: 0x68FADC4
	public void .ctor() { }

	// RVA: 0x68FAE4C Offset: 0x68FAE4C VA: 0x68FAE4C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x68FAE98 Offset: 0x68FAE98 VA: 0x68FAE98
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
