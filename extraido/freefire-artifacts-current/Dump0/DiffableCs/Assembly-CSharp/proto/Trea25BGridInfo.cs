// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Trea25BGridInfo // TypeDefIndex: 9909
{

	// Fields
	[ProtoMember(1)]
	public Trea25BGridInfo.EGridState state; // 0x10
	[ProtoMember(2)]
	public uint trea_id; // 0x14
	[ProtoMember(3)]
	public bool is_obstacle; // 0x18
	[ProtoMember(4)]
	public ulong friend_account_id; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string friend_nickname; // 0x28
	[ProtoMember(6)]
	public uint mining_times; // 0x30
	[ProtoMember(7)]
	public uint probability; // 0x34

	// Methods

	// RVA: 0x3DB59DC Offset: 0x3DB59DC VA: 0x3DB59DC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum EGridState // TypeDefIndex: 9908
{

	// Fields
	public int value__; // 0x0
	public const Trea25BGridInfo.EGridState GS_COVERED = 0;
	public const Trea25BGridInfo.EGridState GS_COVERED_DOUBLE = 1;
	public const Trea25BGridInfo.EGridState GS_MINED = 2;
	public const Trea25BGridInfo.EGridState GS_CLAIMED = 3;
}
