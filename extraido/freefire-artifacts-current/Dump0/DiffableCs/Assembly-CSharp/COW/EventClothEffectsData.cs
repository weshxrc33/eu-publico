// Dll : Assembly-CSharp.dll
// Namespace: COW
public class EventClothEffectsData : CSVBaseData // TypeDefIndex: 11452
{

	// Fields
	public EventClothEffectsData.TriggerEffectType EffectType; // 0x10
	public uint UMAPlayOnceInPrivilege; // 0x14
	public ResourceID FemaleCountEffectPriview; // 0x18
	public ResourceID MaleCountEffectPriview; // 0x1C
	public uint MultipleTriggerType; // 0x20
	public uint SoloEffectTrigger; // 0x24
	public ResourceID PrivilegeEffectWithoutAvatar; // 0x28
	public ResourceID PrivilegeEffectIDMF; // 0x2C
	public ResourceID PrivilegeEffectIDM; // 0x30
	public ResourceID PrivilegeNormalEffect; // 0x34
	public ResourceID EffectReverseIDF3P; // 0x38
	public ResourceID EffectReverseIDM3P; // 0x3C
	public ResourceID EffectReverseIDF; // 0x40
	public ResourceID EffectReverseIDM; // 0x44
	public ResourceID EffectFinishIDF; // 0x48
	public ResourceID EffectFinishIDM; // 0x4C
	public uint TriggerEffectItemID; // 0x50
	public uint StateID; // 0x54
	public ResourceID FEMaleRefID; // 0x58
	public ResourceID MaleRefID; // 0x5C
	public ResourceID EffectIDF3P; // 0x60
	public ResourceID EffectIDM3P; // 0x64
	public ResourceID LobbyEffectIDF; // 0x68
	public ResourceID LobbyEffectIDM; // 0x6C
	public ResourceID EffectIDF; // 0x70
	public ResourceID EffectIDM; // 0x74
	public uint TIME; // 0x78
	public uint IsHide; // 0x7C
	public uint IsStepEffect; // 0x80
	public uint EffectsTriggerID; // 0x84
	public uint ClothID; // 0x88

	// Methods

	// RVA: 0x48823F8 Offset: 0x48823F8 VA: 0x48823F8 Slot: 13
	public override void PostDeserializeData() { }

	// RVA: 0x48826F8 Offset: 0x48826F8 VA: 0x48826F8 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x48833AC Offset: 0x48833AC VA: 0x48833AC
	public bool HasPrivilegeSpecializedEffect(bool isFemale) { }

	// RVA: 0x4883474 Offset: 0x4883474 VA: 0x4883474
	public ResourceID GetPrivilegePreviewEffect(bool isFemale) { }

	// RVA: 0x48836B0 Offset: 0x48836B0 VA: 0x48836B0
	public bool HasLobbySpecializedEffect(bool isFemale) { }

	// RVA: 0x48837D4 Offset: 0x48837D4 VA: 0x48837D4
	public ResourceID GetLobbyEffect(bool isFemale) { }

	// RVA: 0x4883988 Offset: 0x4883988 VA: 0x4883988
	public static EventClothEffectsData PartialClone(EventClothEffectsData d) { }

	// RVA: 0x4883B24 Offset: 0x4883B24 VA: 0x4883B24
	public bool ContainEventTriggerType(uint type) { }

	// RVA: 0x4883C1C Offset: 0x4883C1C VA: 0x4883C1C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4883C78 Offset: 0x4883C78 VA: 0x4883C78 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4883A9C Offset: 0x4883A9C VA: 0x4883A9C
	public void .ctor() { }

	// RVA: 0x4884114 Offset: 0x4884114 VA: 0x4884114
	public void <>iFixBaseProxy_PostDeserializeData() { }

	// RVA: 0x488411C Offset: 0x488411C VA: 0x488411C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x4884124 Offset: 0x4884124 VA: 0x4884124
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4884170 Offset: 0x4884170 VA: 0x4884170
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TriggerEffectType // TypeDefIndex: 11451
{

	// Fields
	public int value__; // 0x0
	public const EventClothEffectsData.TriggerEffectType NormalEffect = 0;
	public const EventClothEffectsData.TriggerEffectType VFXMaterialEffect = 1;
	public const EventClothEffectsData.TriggerEffectType VFXMaterialHasReverse = 2;
}
