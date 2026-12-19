// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class BriefPresetSchema // TypeDefIndex: 2438
{

	// Fields
	[ProtoMember(1)]
	public uint entry_id; // 0x10
	[ProtoMember(2)]
	public List<AvatarSkillSlot> avatar_skills; // 0x18
	[ProtoMember(3)]
	public uint pet_skill; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string schema_name; // 0x28
	[ProtoMember(5)]
	public bool is_selected; // 0x30

	// Methods

	// RVA: 0x2317304 Offset: 0x2317304 VA: 0x2317304
	public void .ctor() { }
}
