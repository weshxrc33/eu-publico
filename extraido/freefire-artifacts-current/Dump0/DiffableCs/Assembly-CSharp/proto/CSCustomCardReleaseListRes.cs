// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSCustomCardReleaseListRes // TypeDefIndex: 9302
{

	// Fields
	[ProtoMember(1)]
	public List<CSCustomCardReleaseListRes.releaseCardInfo> infos; // 0x10

	// Methods

	// RVA: 0x3CB1338 Offset: 0x3CB1338 VA: 0x3CB1338
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class releaseCardInfo // TypeDefIndex: 9301
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint card_id; // 0x18
	[ProtoMember(3)]
	public ulong ts_wish; // 0x20
	[ProtoMember(4)]
	public uint serial; // 0x28
	[ProtoMember(5)]
	public uint give_me_total; // 0x2C

	// Methods

	// RVA: 0x3CB13C4 Offset: 0x3CB13C4 VA: 0x3CB13C4
	public void .ctor() { }
}
