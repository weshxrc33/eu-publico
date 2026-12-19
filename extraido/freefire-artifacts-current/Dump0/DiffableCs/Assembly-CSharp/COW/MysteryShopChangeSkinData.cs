// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MysteryShopChangeSkinData : CSVBaseData, IGetId // TypeDefIndex: 11698
{

	// Fields
	public string TitleVFX; // 0x10
	public string ModelChangeVFX; // 0x18
	public string RespinBtColor; // 0x20
	public string DiscountBannerVFX; // 0x28
	public string GrandPrizeBackVFX; // 0x30
	public string LobbyEntranceChangeVFX; // 0x38
	public string LobbyEntranceVFX; // 0x40
	public string BackgroundVFX; // 0x48
	public uint ChangeSkinType; // 0x50

	// Methods

	// RVA: 0x4DDC340 Offset: 0x4DDC340 VA: 0x4DDC340 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DDC39C Offset: 0x4DDC39C VA: 0x4DDC39C Slot: 14
	public uint GetId() { }

	// RVA: 0x4DDC3F4 Offset: 0x4DDC3F4 VA: 0x4DDC3F4 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4DDC44C Offset: 0x4DDC44C VA: 0x4DDC44C Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4DDC4A4 Offset: 0x4DDC4A4 VA: 0x4DDC4A4 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4DDC680 Offset: 0x4DDC680 VA: 0x4DDC680
	public void .ctor() { }

	// RVA: 0x4DDC708 Offset: 0x4DDC708 VA: 0x4DDC708
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DDC754 Offset: 0x4DDC754 VA: 0x4DDC754
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4DDC75C Offset: 0x4DDC75C VA: 0x4DDC75C
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4DDC764 Offset: 0x4DDC764 VA: 0x4DDC764
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
