// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SkyboardBaseInfo : CollectionBaseInfo, IComparable<SkyboardBaseInfo> // TypeDefIndex: 25664
{

	// Fields
	public SkyboardData skyboard_data; // 0x30

	// Methods

	// RVA: 0x477CB40 Offset: 0x477CB40 VA: 0x477CB40
	public void .ctor(uint itemid) { }

	[IDTag(0)]
	// RVA: 0x477CD74 Offset: 0x477CD74 VA: 0x477CD74
	public static SkyboardBaseInfo op_Implicit(Item it) { }

	[IDTag(1)]
	// RVA: 0x477CE10 Offset: 0x477CE10 VA: 0x477CE10
	public static SkyboardBaseInfo op_Implicit(SkyboardData data) { }

	// RVA: 0x477CEB4 Offset: 0x477CEB4 VA: 0x477CEB4 Slot: 5
	public override uint GetCurrentId() { }

	// RVA: 0x477CFA4 Offset: 0x477CFA4 VA: 0x477CFA4 Slot: 6
	public int CompareTo(SkyboardBaseInfo other) { }

	// RVA: 0x477D010 Offset: 0x477D010 VA: 0x477D010
	public uint <>iFixBaseProxy_GetCurrentId() { }
}
