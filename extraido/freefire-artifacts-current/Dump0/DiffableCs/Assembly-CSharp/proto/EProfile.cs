// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EProfile // TypeDefIndex: 6651
{

	// Methods

	// RVA: 0x3A836B8 Offset: 0x3A836B8 VA: 0x3A836B8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum UnlockType // TypeDefIndex: 6647
{

	// Fields
	public int value__; // 0x0
	public const EProfile.UnlockType UnlockType_NONE = 0;
	public const EProfile.UnlockType UnlockType_LINK = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum LinkProfileTagType // TypeDefIndex: 6648
{

	// Fields
	public int value__; // 0x0
	public const EProfile.LinkProfileTagType LinkProfileTagType_NONE = 0;
	public const EProfile.LinkProfileTagType LinkProfileTagType_NEW = 1;
	public const EProfile.LinkProfileTagType LinkProfileTagType_POPULAR = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum EquipSource // TypeDefIndex: 6649
{

	// Fields
	public int value__; // 0x0
	public const EProfile.EquipSource EquipSource_SELF = 0;
	public const EProfile.EquipSource EquipSource_CONFIDANT_FRIEND = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ProficiencyChangeReason // TypeDefIndex: 6650
{

	// Fields
	public int value__; // 0x0
	public const EProfile.ProficiencyChangeReason ProficiencyChangeReason_NONE = 0;
	public const EProfile.ProficiencyChangeReason ProficiencyChangeReason_ENDMATCH = 1;
	public const EProfile.ProficiencyChangeReason ProficiencyChangeReason_GMTOOL = 2;
	public const EProfile.ProficiencyChangeReason ProficiencyChangeReason_LEVELTURN = 3;
}
