// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CSShopSkin : CSVBaseData, IGetId // TypeDefIndex: 11423
{

	// Fields
	public float[] TitleLabelOffset; // 0x10
	public string PowerUpAbilityPointBg; // 0x18
	public string PowerUpPanalTipBg; // 0x20
	public string PowerUpPanalAbilityPointLine; // 0x28
	public string PowerUpPanalAbilityPointBg; // 0x30
	public string PowerUpTipAbilityPointLine; // 0x38
	public string PowerUpAbilityPointLine; // 0x40
	public string PowerUpTipAbilityPoint; // 0x48
	public string CloseBtn; // 0x50
	public float[] CloseBtnLocalPos; // 0x58
	public float[] CountDownLocalPos; // 0x60
	public uint[] CountDownColor; // 0x68
	public string BuyBtn; // 0x70
	public ResourceID[] SkinnedItemAdditional; // 0x78
	public string[] SkinnedItemCategoryKey; // 0x80
	public string[] SkinnedItemCategoryBullet; // 0x88
	public uint[] SkinnedItemFilters; // 0x90
	public uint[] AskLabelColor; // 0x98
	public string AskBtn; // 0xA0
	public uint[] DisableBuyLabelColor; // 0xA8
	public string DisableBuyBtn; // 0xB0
	public uint[] BuyLabelColor; // 0xB8
	public string TitleBg; // 0xC0
	public uint[] TitleLabelColor; // 0xC8
	public ResourceID Additional; // 0xD0
	public ResourceID PowerUpAbilityPointFX; // 0xD4
	public ResourceID PowerUpShelterFX; // 0xD8
	public uint TitleEffect; // 0xDC
	public ResourceID PowerUpAbilityBgFX; // 0xE0
	public ResourceID PowerUpAbilityPointUnlockFX; // 0xE4
	public uint SkinType; // 0xE8
	public ResourceID OpenSoundResID; // 0xEC
	public ResourceID PowerUpBG; // 0xF0

	// Methods

	// RVA: 0x4762DEC Offset: 0x4762DEC VA: 0x4762DEC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4762E48 Offset: 0x4762E48 VA: 0x4762E48 Slot: 14
	public uint GetId() { }

	// RVA: 0x4762EA0 Offset: 0x4762EA0 VA: 0x4762EA0 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4762EF8 Offset: 0x4762EF8 VA: 0x4762EF8 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4762F50 Offset: 0x4762F50 VA: 0x4762F50 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x47634D0 Offset: 0x47634D0 VA: 0x47634D0
	public void .ctor() { }

	// RVA: 0x4763558 Offset: 0x4763558 VA: 0x4763558
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x47635A4 Offset: 0x47635A4 VA: 0x47635A4
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x47635AC Offset: 0x47635AC VA: 0x47635AC
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x47635B4 Offset: 0x47635B4 VA: 0x47635B4
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
