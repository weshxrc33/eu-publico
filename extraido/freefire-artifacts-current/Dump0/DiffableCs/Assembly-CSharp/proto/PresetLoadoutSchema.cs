// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PresetLoadoutSchema // TypeDefIndex: 8083
{

	// Fields
	[ProtoMember(1)]
	public uint entry_id; // 0x10
	[ProtoMember(2)]
	public uint avatar_id; // 0x14
	[ProtoMember(3)]
	public List<AvatarSkillSlot> avatar_skills; // 0x18
	[ProtoMember(4)]
	public uint pet_skill; // 0x20
	[ProtoMember(5)]
	public uint loadout_id; // 0x24
	[ProtoMember(6)]
	[DefaultValue("")]
	public string schema_name; // 0x28
	[ProtoMember(7)]
	public bool is_selected; // 0x30
	[ProtoMember(8)]
	public uint auto_mode; // 0x34
	[ProtoMember(9)]
	public uint pet_id; // 0x38
	[ProtoMember(10)]
	public uint load_out_v2; // 0x3C

	// Methods

	// RVA: 0x3BA65D4 Offset: 0x3BA65D4 VA: 0x3BA65D4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum AutoMode // TypeDefIndex: 8082
{

	// Fields
	public int value__; // 0x0
	public const PresetLoadoutSchema.AutoMode None = 0;
	public const PresetLoadoutSchema.AutoMode CsMode = 1;
	public const PresetLoadoutSchema.AutoMode BrMode = 2;
}
