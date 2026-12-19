// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AwardItemInfo : BaseItemInfo // TypeDefIndex: 25295
{

	// Fields
	[CompilerGenerated]
	private EInventory.AwardType <Award_Type>k__BackingField; // 0x84
	[CompilerGenerated]
	private uint <Award_Max_Num>k__BackingField; // 0x88

	// Properties
	public EInventory.AwardType Award_Type { get; set; }
	public uint Award_ID { get; set; }
	public uint Award_Num { get; set; }
	public uint Award_Max_Num { get; set; }
	public ResourceID Award_Item_IconRes { get; set; }
	public string Award_Item_Name { get; set; }
	public int Award_Item_Type { get; set; }
	public uint Award_Expire_Time { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4657EA0 Offset: 0x4657EA0 VA: 0x4657EA0
	public EInventory.AwardType get_Award_Type() { }

	[CompilerGenerated]
	// RVA: 0x4657EA8 Offset: 0x4657EA8 VA: 0x4657EA8
	private void set_Award_Type(EInventory.AwardType value) { }

	// RVA: 0x4657EB0 Offset: 0x4657EB0 VA: 0x4657EB0
	public uint get_Award_ID() { }

	// RVA: 0x4657F08 Offset: 0x4657F08 VA: 0x4657F08
	private void set_Award_ID(uint value) { }

	// RVA: 0x4657F68 Offset: 0x4657F68 VA: 0x4657F68
	public uint get_Award_Num() { }

	// RVA: 0x4657FC8 Offset: 0x4657FC8 VA: 0x4657FC8
	private void set_Award_Num(uint value) { }

	[CompilerGenerated]
	// RVA: 0x4658028 Offset: 0x4658028 VA: 0x4658028
	public uint get_Award_Max_Num() { }

	[CompilerGenerated]
	// RVA: 0x4658030 Offset: 0x4658030 VA: 0x4658030
	private void set_Award_Max_Num(uint value) { }

	// RVA: 0x4658038 Offset: 0x4658038 VA: 0x4658038
	public ResourceID get_Award_Item_IconRes() { }

	// RVA: 0x4658098 Offset: 0x4658098 VA: 0x4658098
	private void set_Award_Item_IconRes(ResourceID value) { }

	// RVA: 0x46580F8 Offset: 0x46580F8 VA: 0x46580F8
	public string get_Award_Item_Name() { }

	// RVA: 0x4658158 Offset: 0x4658158 VA: 0x4658158
	private void set_Award_Item_Name(string value) { }

	// RVA: 0x46581C0 Offset: 0x46581C0 VA: 0x46581C0
	public int get_Award_Item_Type() { }

	// RVA: 0x4658220 Offset: 0x4658220 VA: 0x4658220
	private void set_Award_Item_Type(int value) { }

	// RVA: 0x4658280 Offset: 0x4658280 VA: 0x4658280
	public uint get_Award_Expire_Time() { }

	// RVA: 0x46582E0 Offset: 0x46582E0 VA: 0x46582E0
	private void set_Award_Expire_Time(uint value) { }

	// RVA: 0x4658340 Offset: 0x4658340 VA: 0x4658340
	public void .ctor() { }

	// RVA: 0x46583C8 Offset: 0x46583C8 VA: 0x46583C8
	public static AwardItemInfo op_Implicit(AwardDesc item) { }

	// RVA: 0x46586D8 Offset: 0x46586D8 VA: 0x46586D8
	private static void FindIcon(AwardItemInfo info) { }
}
