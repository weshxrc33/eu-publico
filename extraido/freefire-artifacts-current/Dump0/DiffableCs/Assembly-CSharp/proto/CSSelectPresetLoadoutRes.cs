// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSelectPresetLoadoutRes // TypeDefIndex: 8101
{

	// Fields
	[ProtoMember(1)]
	public bool is_success; // 0x10
	[ProtoMember(2)]
	public CSSelectPresetLoadoutRes.SelectProfile select_profile; // 0x18
	[ProtoMember(3)]
	public CSSelectPresetLoadoutRes.EquipSkill equip_skill; // 0x20
	[ProtoMember(4)]
	public CSSelectPresetLoadoutRes.ChooseLoadout choose_loadout; // 0x28
	[ProtoMember(5)]
	public CSSelectPresetLoadoutRes.SelectPet select_pet; // 0x30
	[ProtoMember(6)]
	public CSSelectPresetLoadoutRes.SelectPetSkill select_pet_skill; // 0x38
	[ProtoMember(7)]
	public CSSelectPresetLoadoutRes.UpdatePresetLoadout update_preset_loadout; // 0x40
	[ProtoMember(8)]
	public CSSelectPresetLoadoutRes.ChooseLoadOutV2 choose_load_out_v2; // 0x48

	// Methods

	// RVA: 0x3BA68C4 Offset: 0x3BA68C4 VA: 0x3BA68C4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class SelectProfile // TypeDefIndex: 8094
{

	// Fields
	[ProtoMember(1)]
	public AvatarProfile profile; // 0x10

	// Methods

	// RVA: 0x3BA68CC Offset: 0x3BA68CC VA: 0x3BA68CC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class EquipSkill // TypeDefIndex: 8095
{

	// Fields
	[ProtoMember(1)]
	public List<AvatarProfile> profiles; // 0x10

	// Methods

	// RVA: 0x3BA68D4 Offset: 0x3BA68D4 VA: 0x3BA68D4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class ChooseLoadout // TypeDefIndex: 8096
{

	// Fields
	[ProtoMember(1)]
	public SelectedItems items; // 0x10

	// Methods

	// RVA: 0x3BA6960 Offset: 0x3BA6960 VA: 0x3BA6960
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class SelectPet // TypeDefIndex: 8097
{

	// Methods

	// RVA: 0x3BA6968 Offset: 0x3BA6968 VA: 0x3BA6968
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class SelectPetSkill // TypeDefIndex: 8098
{

	// Methods

	// RVA: 0x3BA6970 Offset: 0x3BA6970 VA: 0x3BA6970
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class UpdatePresetLoadout // TypeDefIndex: 8099
{

	// Methods

	// RVA: 0x3BA6978 Offset: 0x3BA6978 VA: 0x3BA6978
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class ChooseLoadOutV2 // TypeDefIndex: 8100
{

	// Fields
	[ProtoMember(1)]
	public uint load_out_v2; // 0x10

	// Methods

	// RVA: 0x3BA6980 Offset: 0x3BA6980 VA: 0x3BA6980
	public void .ctor() { }
}
