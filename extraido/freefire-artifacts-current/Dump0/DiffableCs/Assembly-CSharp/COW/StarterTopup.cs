// Dll : Assembly-CSharp.dll
// Namespace: COW
public class StarterTopup : CSVBaseData, IGetId // TypeDefIndex: 11919
{

	// Fields
	public string cost_string; // 0x10
	public string resource_name; // 0x18
	public string cdn_url_key; // 0x20
	public uint bonus_amount; // 0x28
	public uint base_amount; // 0x2C
	public uint rebate_id; // 0x30
	public uint tier; // 0x34
	public uint product_id; // 0x38

	// Methods

	// RVA: 0x501D5A0 Offset: 0x501D5A0 VA: 0x501D5A0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x501D5FC Offset: 0x501D5FC VA: 0x501D5FC Slot: 14
	public uint GetId() { }

	// RVA: 0x501D654 Offset: 0x501D654 VA: 0x501D654 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x501D6AC Offset: 0x501D6AC VA: 0x501D6AC Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x501D704 Offset: 0x501D704 VA: 0x501D704 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x501D884 Offset: 0x501D884 VA: 0x501D884
	public void .ctor() { }

	// RVA: 0x501D90C Offset: 0x501D90C VA: 0x501D90C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x501D958 Offset: 0x501D958 VA: 0x501D958
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x501D960 Offset: 0x501D960 VA: 0x501D960
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x501D968 Offset: 0x501D968 VA: 0x501D968
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
