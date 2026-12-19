// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FightClubShopSkinData : CSVBaseData, IGetId // TypeDefIndex: 11466
{

	// Fields
	public uint SkinType; // 0x10
	public ResourceID Additional; // 0x14
	public string TitleBg; // 0x18
	public uint[] TitleLabelColor; // 0x20
	public float[] TitleLabelOffset; // 0x28
	public uint TitleEffect; // 0x30
	public string CloseBtn; // 0x38
	public float[] CloseBtnLocalPos; // 0x40
	public string BuyBtn; // 0x48
	public uint[] BuyLabelColor; // 0x50
	public uint[] SkinnedItemFilters; // 0x58
	public string[] SkinnedItemCategoryBullet; // 0x60
	public string[] SkinnedItemCategoryKey; // 0x68
	public ResourceID[] SkinnedItemAdditional; // 0x70
	public ResourceID OpenSoundResID; // 0x78

	// Methods

	// RVA: 0x4887BB4 Offset: 0x4887BB4 VA: 0x4887BB4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4887C10 Offset: 0x4887C10 VA: 0x4887C10 Slot: 14
	public uint GetId() { }

	// RVA: 0x4887C68 Offset: 0x4887C68 VA: 0x4887C68 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4887CC0 Offset: 0x4887CC0 VA: 0x4887CC0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4887D18 Offset: 0x4887D18 VA: 0x4887D18 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4887FEC Offset: 0x4887FEC VA: 0x4887FEC
	public void .ctor() { }

	// RVA: 0x4888074 Offset: 0x4888074 VA: 0x4888074
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x48880C0 Offset: 0x48880C0 VA: 0x48880C0
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x48880C8 Offset: 0x48880C8 VA: 0x48880C8
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x48880D0 Offset: 0x48880D0 VA: 0x48880D0
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
