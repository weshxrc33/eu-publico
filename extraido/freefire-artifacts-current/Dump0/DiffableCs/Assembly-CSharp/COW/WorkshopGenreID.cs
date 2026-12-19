// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WorkshopGenreID : CSVBaseData, IGetId // TypeDefIndex: 12098
{

	// Fields
	public string TextKey; // 0x10
	public string CoverCDN; // 0x18
	public string TipKey; // 0x20
	public uint GenreID; // 0x28

	// Methods

	// RVA: 0x51ADE78 Offset: 0x51ADE78 VA: 0x51ADE78 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x51ADED4 Offset: 0x51ADED4 VA: 0x51ADED4 Slot: 14
	public uint GetId() { }

	// RVA: 0x51ADF2C Offset: 0x51ADF2C VA: 0x51ADF2C Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x51ADF84 Offset: 0x51ADF84 VA: 0x51ADF84 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x51ADFDC Offset: 0x51ADFDC VA: 0x51ADFDC Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x51AE0DC Offset: 0x51AE0DC VA: 0x51AE0DC
	public void .ctor() { }

	// RVA: 0x51AE164 Offset: 0x51AE164 VA: 0x51AE164
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x51AE1B0 Offset: 0x51AE1B0 VA: 0x51AE1B0
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x51AE1B8 Offset: 0x51AE1B8 VA: 0x51AE1B8
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x51AE1C0 Offset: 0x51AE1C0 VA: 0x51AE1C0
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
