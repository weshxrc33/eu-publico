// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HexBRBuildCardInfoData : CSVBaseData, IHexBuildCardInfo, IGetId // TypeDefIndex: 11517
{

	// Fields
	public string[] PriorityTags; // 0x10
	public string[] Tags; // 0x18
	public string CardName; // 0x20
	public string Desc; // 0x28
	public string[] Params; // 0x30
	public uint BuildGroupId; // 0x38
	public uint CardGroupType; // 0x3C
	public uint CardId; // 0x40
	public ResourceID BuildIcon; // 0x44

	// Properties
	private uint COW.IHexBuildCardInfo.CardId { get; }
	private string COW.IHexBuildCardInfo.CardName { get; }
	private string COW.IHexBuildCardInfo.Desc { get; }
	private string[] COW.IHexBuildCardInfo.Params { get; }
	private uint COW.IHexBuildCardInfo.BuildGroupId { get; }
	private uint COW.IHexBuildCardInfo.CardGroupType { get; }
	private string[] COW.IHexBuildCardInfo.Tags { get; }
	private ResourceID COW.IHexBuildCardInfo.BuildIcon { get; }
	private string[] COW.IHexBuildCardInfo.PriorityTags { get; }

	// Methods

	// RVA: 0x49BCD2C Offset: 0x49BCD2C VA: 0x49BCD2C Slot: 14
	private uint COW.IHexBuildCardInfo.get_CardId() { }

	// RVA: 0x49BCD84 Offset: 0x49BCD84 VA: 0x49BCD84 Slot: 15
	private string COW.IHexBuildCardInfo.get_CardName() { }

	// RVA: 0x49BCDDC Offset: 0x49BCDDC VA: 0x49BCDDC Slot: 16
	private string COW.IHexBuildCardInfo.get_Desc() { }

	// RVA: 0x49BCE34 Offset: 0x49BCE34 VA: 0x49BCE34 Slot: 17
	private string[] COW.IHexBuildCardInfo.get_Params() { }

	// RVA: 0x49BCE8C Offset: 0x49BCE8C VA: 0x49BCE8C Slot: 18
	private uint COW.IHexBuildCardInfo.get_BuildGroupId() { }

	// RVA: 0x49BCEE4 Offset: 0x49BCEE4 VA: 0x49BCEE4 Slot: 19
	private uint COW.IHexBuildCardInfo.get_CardGroupType() { }

	// RVA: 0x49BCF3C Offset: 0x49BCF3C VA: 0x49BCF3C Slot: 20
	private string[] COW.IHexBuildCardInfo.get_Tags() { }

	// RVA: 0x49BCF94 Offset: 0x49BCF94 VA: 0x49BCF94 Slot: 21
	private ResourceID COW.IHexBuildCardInfo.get_BuildIcon() { }

	// RVA: 0x49BCFEC Offset: 0x49BCFEC VA: 0x49BCFEC Slot: 22
	private string[] COW.IHexBuildCardInfo.get_PriorityTags() { }

	// RVA: 0x49BD044 Offset: 0x49BD044 VA: 0x49BD044 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49BD0A0 Offset: 0x49BD0A0 VA: 0x49BD0A0 Slot: 23
	public uint GetId() { }

	// RVA: 0x49BD0F8 Offset: 0x49BD0F8 VA: 0x49BD0F8 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x49BD150 Offset: 0x49BD150 VA: 0x49BD150 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x49BD1A8 Offset: 0x49BD1A8 VA: 0x49BD1A8 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x49BD398 Offset: 0x49BD398 VA: 0x49BD398
	public void .ctor() { }

	// RVA: 0x49BD420 Offset: 0x49BD420 VA: 0x49BD420
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49BD46C Offset: 0x49BD46C VA: 0x49BD46C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x49BD474 Offset: 0x49BD474 VA: 0x49BD474
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x49BD47C Offset: 0x49BD47C VA: 0x49BD47C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
