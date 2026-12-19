// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BannerBaseInfo : CollectionBaseInfo, IComparable<BannerBaseInfo>, IEventContext // TypeDefIndex: 25657
{

	// Fields
	public uint banner_id; // 0x30
	public BannerData banner_data; // 0x38
	public Item banner_item; // 0x40

	// Methods

	// RVA: 0x477A6C4 Offset: 0x477A6C4 VA: 0x477A6C4
	public void .ctor(uint bannerId) { }

	[IDTag(0)]
	// RVA: 0x477A958 Offset: 0x477A958 VA: 0x477A958
	public static BannerBaseInfo op_Implicit(Item it) { }

	[IDTag(1)]
	// RVA: 0x477A9F4 Offset: 0x477A9F4 VA: 0x477A9F4
	public static BannerBaseInfo op_Implicit(BannerData bd) { }

	// RVA: 0x477AA98 Offset: 0x477AA98 VA: 0x477AA98 Slot: 5
	public override uint GetCurrentId() { }

	// RVA: 0x477ABE0 Offset: 0x477ABE0 VA: 0x477ABE0 Slot: 6
	public int CompareTo(BannerBaseInfo other) { }

	// RVA: 0x477AEB4 Offset: 0x477AEB4 VA: 0x477AEB4
	public uint <>iFixBaseProxy_GetCurrentId() { }
}
