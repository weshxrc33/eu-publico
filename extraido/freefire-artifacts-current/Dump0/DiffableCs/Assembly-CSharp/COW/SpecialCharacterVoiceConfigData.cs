// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SpecialCharacterVoiceConfigData : CSVBaseData // TypeDefIndex: 11912
{

	// Fields
	public uint ID; // 0x10
	public uint[] CharacterID; // 0x18
	public uint[] GameModeSetting; // 0x20
	public uint EffectsTriggerEventID; // 0x28
	public uint EffectsConditionID; // 0x2C
	public string EffectsConditionParam; // 0x30
	private string EffectSoundIDName; // 0x38
	private ResourceID EffectSoundID; // 0x40
	public int Priority; // 0x44
	public string[] LangSuffix; // 0x48
	public float AudioColdDownTime; // 0x50
	public int StackType; // 0x54
	public int AudibleRange; // 0x58

	// Methods

	// RVA: 0x501BD88 Offset: 0x501BD88 VA: 0x501BD88 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x501BDF8 Offset: 0x501BDF8 VA: 0x501BDF8 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x501C1D8 Offset: 0x501C1D8 VA: 0x501C1D8
	public ResourceID GetEffectSoundID() { }

	// RVA: 0x501C460 Offset: 0x501C460 VA: 0x501C460
	public bool IsTriggerOnce() { }

	// RVA: 0x501C4C0 Offset: 0x501C4C0 VA: 0x501C4C0
	public bool IsOnlySelfCanTrigger() { }

	// RVA: 0x501C520 Offset: 0x501C520 VA: 0x501C520
	public bool CheckModeSetting(uint mode) { }

	// RVA: 0x501C5DC Offset: 0x501C5DC VA: 0x501C5DC
	public void .ctor() { }

	// RVA: 0x501C664 Offset: 0x501C664 VA: 0x501C664
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x501C6B0 Offset: 0x501C6B0 VA: 0x501C6B0
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EStackType // TypeDefIndex: 11910
{

	// Fields
	public int value__; // 0x0
	public const SpecialCharacterVoiceConfigData.EStackType Always = 0;
	public const SpecialCharacterVoiceConfigData.EStackType Once = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EAudibleRange // TypeDefIndex: 11911
{

	// Fields
	public int value__; // 0x0
	public const SpecialCharacterVoiceConfigData.EAudibleRange OnlySelf = 0;
	public const SpecialCharacterVoiceConfigData.EAudibleRange Teammates = 1;
}
