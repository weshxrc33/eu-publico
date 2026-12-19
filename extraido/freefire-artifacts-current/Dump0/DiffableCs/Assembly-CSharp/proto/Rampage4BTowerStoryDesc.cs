// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Rampage4BTowerStoryDesc // TypeDefIndex: 10782
{

	// Fields
	[ProtoMember(1)]
	public uint story_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] next_story_id; // 0x18
	[ProtoMember(3)]
	public uint story_content_type; // 0x20
	[ProtoMember(4)]
	public uint character_id; // 0x24
	[DefaultValue("")]
	[ProtoMember(5)]
	public string story_content_key; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string fight_character_vfx; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string fight_character_sound; // 0x38
	[ProtoMember(8)]
	public uint story_result; // 0x40
	[ProtoMember(9)]
	public uint bg_character_id; // 0x44
	[ProtoMember(10)]
	[DefaultValue("")]
	public string after_dialogue_show_spine_res; // 0x48

	// Methods

	// RVA: 0x3FC1C5C Offset: 0x3FC1C5C VA: 0x3FC1C5C
	public void .ctor() { }
}
