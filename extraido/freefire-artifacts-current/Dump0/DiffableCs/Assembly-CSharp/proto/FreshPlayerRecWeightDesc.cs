// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FreshPlayerRecWeightDesc // TypeDefIndex: 10465
{

	// Fields
	[ProtoMember(1)]
	public FreshPlayerRecWeightDesc.TagType tag; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string tag_sub_type; // 0x18
	[ProtoMember(3)]
	public uint weight; // 0x20

	// Methods

	// RVA: 0x3EC6B1C Offset: 0x3EC6B1C VA: 0x3EC6B1C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum TagType // TypeDefIndex: 10464
{

	// Fields
	public int value__; // 0x0
	public const FreshPlayerRecWeightDesc.TagType TagType_None = 0;
	public const FreshPlayerRecWeightDesc.TagType TagType_Language = 1;
	public const FreshPlayerRecWeightDesc.TagType TagType_GameModePrefer = 2;
	public const FreshPlayerRecWeightDesc.TagType TagType_SocialWillingnessPrefer = 3;
	public const FreshPlayerRecWeightDesc.TagType TagType_TeamUp = 4;
	public const FreshPlayerRecWeightDesc.TagType TagType_CloseRank = 5;
}
