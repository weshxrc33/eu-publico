// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCFeedBackConfigData : CSVBaseData, IEventContext // TypeDefIndex: 11978
{

	// Fields
	public uint ID; // 0x10
	public uint Type; // 0x14
	public uint Parent; // 0x18
	public string Key; // 0x20

	// Methods

	// RVA: 0x50DC9D0 Offset: 0x50DC9D0 VA: 0x50DC9D0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50DCA2C Offset: 0x50DCA2C VA: 0x50DCA2C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x50DCBC4 Offset: 0x50DCBC4 VA: 0x50DCBC4
	public void .ctor() { }

	// RVA: 0x50DCC4C Offset: 0x50DCC4C VA: 0x50DCC4C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50DCC98 Offset: 0x50DCC98 VA: 0x50DCC98
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
