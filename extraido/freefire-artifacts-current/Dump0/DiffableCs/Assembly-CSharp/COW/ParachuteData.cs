// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ParachuteData : CSVBaseData, IGetId // TypeDefIndex: 11334
{

	// Fields
	public uint iID; // 0x10
	public uint sortId; // 0x14
	public ResourceID previewRes; // 0x18
	public ResourceID inGameRes; // 0x1C
	public ResourceID inGameModleRes; // 0x20
	public ESourceType sourceTypeKey; // 0x24

	// Methods

	// RVA: 0x451D17C Offset: 0x451D17C VA: 0x451D17C Slot: 14
	public uint GetId() { }

	// RVA: 0x451D1D4 Offset: 0x451D1D4 VA: 0x451D1D4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x451D230 Offset: 0x451D230 VA: 0x451D230 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x451D66C Offset: 0x451D66C VA: 0x451D66C
	public void .ctor() { }

	// RVA: 0x451D724 Offset: 0x451D724 VA: 0x451D724
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x451D770 Offset: 0x451D770 VA: 0x451D770
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
