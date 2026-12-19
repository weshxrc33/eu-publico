// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HexCSBuildCardInfoData : CSVBaseData, IHexBuildCardInfo, IGetId // TypeDefIndex: 11519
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

	// RVA: 0x49BD77C Offset: 0x49BD77C VA: 0x49BD77C Slot: 14
	private uint COW.IHexBuildCardInfo.get_CardId() { }

	// RVA: 0x49BD7D4 Offset: 0x49BD7D4 VA: 0x49BD7D4 Slot: 15
	private string COW.IHexBuildCardInfo.get_CardName() { }

	// RVA: 0x49BD82C Offset: 0x49BD82C VA: 0x49BD82C Slot: 16
	private string COW.IHexBuildCardInfo.get_Desc() { }

	// RVA: 0x49BD884 Offset: 0x49BD884 VA: 0x49BD884 Slot: 17
	private string[] COW.IHexBuildCardInfo.get_Params() { }

	// RVA: 0x49BD8DC Offset: 0x49BD8DC VA: 0x49BD8DC Slot: 18
	private uint COW.IHexBuildCardInfo.get_BuildGroupId() { }

	// RVA: 0x49BD934 Offset: 0x49BD934 VA: 0x49BD934 Slot: 19
	private uint COW.IHexBuildCardInfo.get_CardGroupType() { }

	// RVA: 0x49BD98C Offset: 0x49BD98C VA: 0x49BD98C Slot: 20
	private string[] COW.IHexBuildCardInfo.get_Tags() { }

	// RVA: 0x49BD9E4 Offset: 0x49BD9E4 VA: 0x49BD9E4 Slot: 21
	private ResourceID COW.IHexBuildCardInfo.get_BuildIcon() { }

	// RVA: 0x49BDA3C Offset: 0x49BDA3C VA: 0x49BDA3C Slot: 22
	private string[] COW.IHexBuildCardInfo.get_PriorityTags() { }

	// RVA: 0x49BDA94 Offset: 0x49BDA94 VA: 0x49BDA94 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x49BDAF0 Offset: 0x49BDAF0 VA: 0x49BDAF0 Slot: 23
	public uint GetId() { }

	// RVA: 0x49BDB48 Offset: 0x49BDB48 VA: 0x49BDB48 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x49BDBA0 Offset: 0x49BDBA0 VA: 0x49BDBA0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x49BDBF8 Offset: 0x49BDBF8 VA: 0x49BDBF8 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x49BDDE8 Offset: 0x49BDDE8 VA: 0x49BDDE8
	public void .ctor() { }

	// RVA: 0x49BDE70 Offset: 0x49BDE70 VA: 0x49BDE70
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x49BDEBC Offset: 0x49BDEBC VA: 0x49BDEBC
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x49BDEC4 Offset: 0x49BDEC4 VA: 0x49BDEC4
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x49BDECC Offset: 0x49BDECC VA: 0x49BDECC
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
