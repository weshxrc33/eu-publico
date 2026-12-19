// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DebrisDetail // TypeDefIndex: 7613
{

	// Fields
	[ProtoMember(1)]
	public Item debris; // 0x10
	[ProtoMember(2)]
	public uint debris_gained_today; // 0x18
	[ProtoMember(3)]
	public uint debris_gain_limit; // 0x1C
	[ProtoMember(4)]
	public bool debris_reach_avatar_limit; // 0x20
	[ProtoMember(5)]
	public DebrisDetail.Source source; // 0x24

	// Methods

	// RVA: 0x3A95CE8 Offset: 0x3A95CE8 VA: 0x3A95CE8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Source // TypeDefIndex: 7612
{

	// Fields
	public int value__; // 0x0
	public const DebrisDetail.Source NONE = 0;
	public const DebrisDetail.Source AVATAR = 1;
	public const DebrisDetail.Source SKILL = 2;
}
