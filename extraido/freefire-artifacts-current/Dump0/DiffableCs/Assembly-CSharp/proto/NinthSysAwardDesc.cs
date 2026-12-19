// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NinthSysAwardDesc // TypeDefIndex: 11116
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public AwardDesc award; // 0x18
	[ProtoMember(3)]
	public NinthSysAwardDesc.ELevel level; // 0x20
	[ProtoMember(4)]
	public bool is_privilege; // 0x24
	[ProtoMember(5)]
	public uint cdnid; // 0x28
	[ProtoMember(6)]
	public uint probability; // 0x2C
	[ProtoMember(7)]
	public bool is_guarantee; // 0x30

	// Methods

	// RVA: 0x41B1D58 Offset: 0x41B1D58 VA: 0x41B1D58
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ELevel // TypeDefIndex: 11115
{

	// Fields
	public int value__; // 0x0
	public const NinthSysAwardDesc.ELevel None = 0;
	public const NinthSysAwardDesc.ELevel Normal = 1;
	public const NinthSysAwardDesc.ELevel Rare = 2;
	public const NinthSysAwardDesc.ELevel SuperRare = 3;
}
