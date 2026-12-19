// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSelectPresetLoadoutReq // TypeDefIndex: 8093
{

	// Fields
	[ProtoMember(1)]
	public CSSelectPresetLoadoutReq.SelectProfile select_profile; // 0x10
	[ProtoMember(2)]
	public CSSelectPresetLoadoutReq.EquipSkill equip_skill; // 0x18
	[ProtoMember(3)]
	public CSSelectPresetLoadoutReq.ChooseLoadout choose_loadout; // 0x20
	[ProtoMember(4)]
	public CSSelectPresetLoadoutReq.SelectPet select_pet; // 0x28
	[ProtoMember(5)]
	public CSSelectPresetLoadoutReq.SelectPetSkill select_pet_skill; // 0x30
	[ProtoMember(6)]
	public CSSelectPresetLoadoutReq.UpdatePresetLoadout update_preset_loadout; // 0x38
	[ProtoMember(7)]
	public CSSelectPresetLoadoutReq.ChooseLoadOutV2 choose_load_out_v2; // 0x40
	[ProtoMember(11)]
	public uint build_id; // 0x48
	[ProtoMember(12)]
	public ulong group_id; // 0x50
	[ProtoMember(13)]
	public ulong room_id; // 0x58
	[ProtoMember(14)]
	public ulong shard_key; // 0x60
	[ProtoMember(15)]
	public uint game_mode; // 0x68

	// Methods

	// RVA: 0x3BA677C Offset: 0x3BA677C VA: 0x3BA677C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class SelectProfile // TypeDefIndex: 8086
{

	// Fields
	[ProtoMember(1)]
	public uint avatar_id; // 0x10

	// Methods

	// RVA: 0x3BA6784 Offset: 0x3BA6784 VA: 0x3BA6784
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class EquipSkill // TypeDefIndex: 8087
{

	// Fields
	[ProtoMember(1)]
	public uint avatar_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] slot_ids; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] skill_ids; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public List<EProfile.EquipSource> equip_sources; // 0x28

	// Methods

	// RVA: 0x3BA678C Offset: 0x3BA678C VA: 0x3BA678C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class ChooseLoadout // TypeDefIndex: 8088
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] loadouts; // 0x10

	// Methods

	// RVA: 0x3BA6818 Offset: 0x3BA6818 VA: 0x3BA6818
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class SelectPet // TypeDefIndex: 8089
{

	// Fields
	[ProtoMember(1)]
	public uint pet_id; // 0x10
	[ProtoMember(2)]
	public bool is_selected; // 0x14

	// Methods

	// RVA: 0x3BA6820 Offset: 0x3BA6820 VA: 0x3BA6820
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class SelectPetSkill // TypeDefIndex: 8090
{

	// Fields
	[ProtoMember(1)]
	public uint pet_id; // 0x10
	[ProtoMember(3)]
	public uint skill_id; // 0x14

	// Methods

	// RVA: 0x3BA6828 Offset: 0x3BA6828 VA: 0x3BA6828
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class UpdatePresetLoadout // TypeDefIndex: 8091
{

	// Fields
	[ProtoMember(1)]
	public List<PresetLoadoutSchema> preset_schema; // 0x10

	// Methods

	// RVA: 0x3BA6830 Offset: 0x3BA6830 VA: 0x3BA6830
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class ChooseLoadOutV2 // TypeDefIndex: 8092
{

	// Fields
	[ProtoMember(1)]
	public uint load_out_v2; // 0x10

	// Methods

	// RVA: 0x3BA68BC Offset: 0x3BA68BC VA: 0x3BA68BC
	public void .ctor() { }
}
