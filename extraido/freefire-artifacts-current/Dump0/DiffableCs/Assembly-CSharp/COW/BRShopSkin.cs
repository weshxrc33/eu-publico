// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BRShopSkin : CSVBaseData, IGetId // TypeDefIndex: 11301
{

	// Fields
	public uint[] DisabledBuyBtnLabelColor; // 0x10
	public uint[] BuyBtnLabelColor; // 0x18
	public string DisableBuyBtn; // 0x20
	public string BuyBtn; // 0x28
	public string CloseBtn; // 0x30
	public string TitleBg; // 0x38
	public uint SkinType; // 0x40

	// Methods

	// RVA: 0x4514CAC Offset: 0x4514CAC VA: 0x4514CAC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4514D08 Offset: 0x4514D08 VA: 0x4514D08 Slot: 14
	public uint GetId() { }

	// RVA: 0x4514D60 Offset: 0x4514D60 VA: 0x4514D60 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4514DB8 Offset: 0x4514DB8 VA: 0x4514DB8 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4514E10 Offset: 0x4514E10 VA: 0x4514E10 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4514F7C Offset: 0x4514F7C VA: 0x4514F7C
	public void .ctor() { }

	// RVA: 0x4515004 Offset: 0x4515004 VA: 0x4515004
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4515050 Offset: 0x4515050 VA: 0x4515050
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4515058 Offset: 0x4515058 VA: 0x4515058
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4515060 Offset: 0x4515060 VA: 0x4515060
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
