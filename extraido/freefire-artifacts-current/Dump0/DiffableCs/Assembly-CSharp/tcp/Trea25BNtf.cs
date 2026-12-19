// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class Trea25BNtf // TypeDefIndex: 1950
{

	// Fields
	[ProtoMember(1)]
	public Trea25BNtf.NTFReason ntf_reason; // 0x10
	[ProtoMember(2)]
	public ulong account_id; // 0x18
	[ProtoMember(3)]
	public uint map_id; // 0x20
	[ProtoMember(4)]
	public int grid_index; // 0x24
	[ProtoMember(5)]
	public Trea25BNtf.Trea25BGridInfo grid_info; // 0x28
	[ProtoMember(6)]
	public uint daily_be_helped_count; // 0x30

	// Methods

	// RVA: 0x220A3EC Offset: 0x220A3EC VA: 0x220A3EC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class Trea25BGridInfo // TypeDefIndex: 1948
{

	// Fields
	[ProtoMember(1)]
	public uint state; // 0x10
	[ProtoMember(2)]
	public uint trea_id; // 0x14
	[ProtoMember(3)]
	public ulong friend_account_id; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string friend_nickname; // 0x20

	// Methods

	// RVA: 0x220A3F4 Offset: 0x220A3F4 VA: 0x220A3F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum NTFReason // TypeDefIndex: 1949
{

	// Fields
	public int value__; // 0x0
	public const Trea25BNtf.NTFReason NTFR_NONE = 0;
	public const Trea25BNtf.NTFReason NTFR_BE_HELPED = 1;
	public const Trea25BNtf.NTFReason NTFR_BE_ASKED_HELP = 2;
}
