// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BackPackData : CSVBaseData, IGetId // TypeDefIndex: 11272
{

	// Fields
	public uint iID; // 0x10
	public uint sortId; // 0x14
	public ESourceType sourceTypeKey; // 0x18
	public bool IsShow; // 0x19
	public ResourceID FeMaleIngameEffectLV3; // 0x1C
	public ResourceID MaleIngameEffectLV3; // 0x20
	public bool IsEffectsTrigger; // 0x24
	public ResourceID ModleIDM; // 0x28
	public ResourceID ModleIDF; // 0x2C
	public ResourceID LowModleIDM; // 0x30
	public ResourceID LowModleIDF; // 0x34
	public ResourceID MaleIdleEffectLV3; // 0x38
	public ResourceID FemaleIdleEffectLV3; // 0x3C
	public ResourceID MaleTriggerEffectLV3; // 0x40
	public ResourceID FemaleTriggerEffectLV3; // 0x44
	public ResourceID previewResLV1; // 0x48
	public ResourceID previewResLV2; // 0x4C
	public ResourceID previewResLV3; // 0x50
	public uint LobbyNumber; // 0x54
	public uint IdleNumber; // 0x58
	public ResourceID MaleEffectLV1; // 0x5C
	public ResourceID FemaleEffectLV1; // 0x60
	public ResourceID MaleEffectLV2; // 0x64
	public ResourceID FemaleEffectLV2; // 0x68
	public uint NewMatType; // 0x6C
	public bool IfOnlyLv3; // 0x70
	public int[] maleRecipes; // 0x78
	public int[] maleRecipes_N; // 0x80
	public int[] femaleRecipes; // 0x88
	public int[] femaleRecipes_N; // 0x90

	// Methods

	// RVA: 0x43F4794 Offset: 0x43F4794 VA: 0x43F4794 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x43F4E6C Offset: 0x43F4E6C VA: 0x43F4E6C Slot: 14
	public uint GetId() { }

	// RVA: 0x43F4EC4 Offset: 0x43F4EC4 VA: 0x43F4EC4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43F4F20 Offset: 0x43F4F20 VA: 0x43F4F20 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x43F6070 Offset: 0x43F6070 VA: 0x43F6070
	public int GetCollectionRecipe(bool female, bool useHQ, uint level) { }

	// RVA: 0x43F6158 Offset: 0x43F6158 VA: 0x43F6158
	public ResourceID GetPreviewResourceIDByLevel(ECollectionLevel level) { }

	// RVA: 0x43F6270 Offset: 0x43F6270 VA: 0x43F6270
	public bool IsNewMatType() { }

	// RVA: 0x43F62D0 Offset: 0x43F62D0 VA: 0x43F62D0
	public void .ctor() { }

	// RVA: 0x43F6358 Offset: 0x43F6358 VA: 0x43F6358
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }

	// RVA: 0x43F6360 Offset: 0x43F6360 VA: 0x43F6360
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43F63AC Offset: 0x43F63AC VA: 0x43F63AC
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
