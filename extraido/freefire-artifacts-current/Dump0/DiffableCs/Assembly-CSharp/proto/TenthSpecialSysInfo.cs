// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TenthSpecialSysInfo // TypeDefIndex: 7491
{

	// Fields
	[ProtoMember(1)]
	public uint event_id; // 0x10
	[ProtoMember(2)]
	public uint status; // 0x14

	// Methods

	// RVA: 0x3A93AC0 Offset: 0x3A93AC0 VA: 0x3A93AC0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum Status // TypeDefIndex: 7490
{

	// Fields
	public int value__; // 0x0
	public const TenthSpecialSysInfo.Status None = 0;
	public const TenthSpecialSysInfo.Status PreGrant = 1;
	public const TenthSpecialSysInfo.Status Finish = 2;
	public const TenthSpecialSysInfo.Status Cleaned = 3;
}
