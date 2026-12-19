// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BundleShowData : CSVBaseData, IMessage // TypeDefIndex: 6451
{

	// Fields
	public const int OptimizedDataUIntCount = 8;
	public const int OptimizedDataByteSize = 32;
	public uint ID; // 0x10
	[ProtoMember(1)]
	public uint award_id; // 0x14
	[ProtoMember(2)]
	public bool is_preview; // 0x18
	[ProtoMember(3)]
	public uint preview_avatar; // 0x1C
	[ProtoMember(4)]
	public uint award_num; // 0x20
	[ProtoMember(5)]
	public EInventory.AwardType award_type; // 0x24
	[ProtoMember(6)]
	[DefaultValue("")]
	public string image_url; // 0x28
	[ProtoMember(7)]
	public EInventory.AwardType return_type; // 0x30
	[ProtoMember(8)]
	public uint return_id; // 0x34
	[ProtoMember(9)]
	public uint return_num; // 0x38
	[ProtoMember(10)]
	[DefaultValue("")]
	public string back_ground_url; // 0x40
	[ProtoMember(11)]
	public uint default_male_role; // 0x48
	[ProtoMember(12)]
	public uint default_female_role; // 0x4C
	[ProtoMember(13)]
	public uint award_time; // 0x50
	[ProtoMember(14)]
	public uint no_forced_open; // 0x54
	[ProtoMember(15)]
	public uint award_unique_id; // 0x58

	// Methods

	// RVA: 0x39846D8 Offset: 0x39846D8 VA: 0x39846D8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x39846E4 Offset: 0x39846E4 VA: 0x39846E4
	private static string ReadBackgroundUrl(byte[] data, int stringDataOffset, uint packedOffsetAndLength) { }

	// RVA: 0x3984888 Offset: 0x3984888 VA: 0x3984888
	public static BundleShowData DeserializeOptimizedData(uint[] data, byte[] dataBytes, int offset, int stringDataOffset) { }

	// RVA: 0x3984B2C Offset: 0x3984B2C VA: 0x3984B2C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x3984A94 Offset: 0x3984A94 VA: 0x3984A94
	public void .ctor() { }

	// RVA: 0x3984D28 Offset: 0x3984D28 VA: 0x3984D28 Slot: 14
	public void ParseFrom(ProtoReader reader) { }
}
