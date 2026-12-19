// Dll : Assembly-CSharp.dll
// Namespace: COW
internal struct PetConfigInfo // TypeDefIndex: 24964
{

	// Fields
	public uint Pet_ID; // 0x0
	public int Exp; // 0x4
	public int RareType; // 0x8
	public uint Level; // 0xC
	public PetData Pet_Data; // 0x10
	public List<PetActionData> PetAction_data_List; // 0x18
	public List<PetSkinData> PetSkin_Data_List; // 0x20
	public List<PetSkillInfoData> PetSkill_Data_list; // 0x28
	public PetLevelExpData Pet_Exp_Data; // 0x30

	// Methods

	// RVA: 0x4570F14 Offset: 0x4570F14 VA: 0x4570F14
	public void .ctor(uint pet_id, uint Lv) { }
}
