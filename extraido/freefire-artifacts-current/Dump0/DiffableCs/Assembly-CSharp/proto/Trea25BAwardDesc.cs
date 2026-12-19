// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Trea25BAwardDesc // TypeDefIndex: 11063
{

	// Fields
	[ProtoMember(1)]
	public uint map_id; // 0x10
	[ProtoMember(2)]
	public uint trea_id; // 0x14
	[ProtoMember(3)]
	public uint trea_type; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string trea_name; // 0x20
	[ProtoMember(5)]
	public AwardDesc normal_award; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string icon; // 0x30
	[ProtoMember(7)]
	public AwardDesc helper_award; // 0x38

	// Methods

	// RVA: 0x40B19CC Offset: 0x40B19CC VA: 0x40B19CC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ETreaType // TypeDefIndex: 11060
{

	// Fields
	public int value__; // 0x0
	public const Trea25BAwardDesc.ETreaType ETT_NONE = 0;
	public const Trea25BAwardDesc.ETreaType ETT_NORMAL = 1;
	public const Trea25BAwardDesc.ETreaType ETT_SPECIAL = 2;
	public const Trea25BAwardDesc.ETreaType ETT_TREA_PIECE = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ESpecialType // TypeDefIndex: 11061
{

	// Fields
	public int value__; // 0x0
	public const Trea25BAwardDesc.ESpecialType EST_NONE = 0;
	public const Trea25BAwardDesc.ESpecialType EST_GOLDENSHOVEL = 1;
	public const Trea25BAwardDesc.ESpecialType EST_RADAR = 2;
	public const Trea25BAwardDesc.ESpecialType EST_BOMB = 3;
	public const Trea25BAwardDesc.ESpecialType EST_SKYROCKET = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ETreaPieceType // TypeDefIndex: 11062
{

	// Fields
	public int value__; // 0x0
	public const Trea25BAwardDesc.ETreaPieceType ETPT_NONE = 0;
	public const Trea25BAwardDesc.ETreaPieceType ETPT_TOP = 1;
	public const Trea25BAwardDesc.ETreaPieceType ETPT_MIDDLE = 2;
	public const Trea25BAwardDesc.ETreaPieceType ETPT_BOTTOM = 3;
}
