// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SmartAdjustSetting : CSVBaseData, IGetId // TypeDefIndex: 11889
{

	// Fields
	public string[] TrackedHudNames; // 0x10
	public uint SmartHudAdjustType; // 0x18
	public uint MaxDrawPointCnt; // 0x1C
	public float NoiseThresholdMultiplier; // 0x20
	public uint MaxMatchFilesPerPreset; // 0x24
	public uint MinClickCountForAdjust; // 0x28
	public uint MinMatchCountForAdjust; // 0x2C
	public uint MaxClickRecords; // 0x30
	public uint Level; // 0x34

	// Methods

	// RVA: 0x5016FAC Offset: 0x5016FAC VA: 0x5016FAC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x5017008 Offset: 0x5017008 VA: 0x5017008 Slot: 14
	public uint GetId() { }

	// RVA: 0x5017060 Offset: 0x5017060 VA: 0x5017060 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x50170B8 Offset: 0x50170B8 VA: 0x50170B8 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x5017110 Offset: 0x5017110 VA: 0x5017110 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x5017290 Offset: 0x5017290 VA: 0x5017290
	public void .ctor() { }

	// RVA: 0x5017318 Offset: 0x5017318 VA: 0x5017318
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x5017364 Offset: 0x5017364 VA: 0x5017364
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x501736C Offset: 0x501736C VA: 0x501736C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x5017374 Offset: 0x5017374 VA: 0x5017374
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
