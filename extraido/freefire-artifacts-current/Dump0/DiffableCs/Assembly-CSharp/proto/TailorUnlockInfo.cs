// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class TailorUnlockInfo // TypeDefIndex: 9237
{

	// Fields
	[ProtoMember(1)]
	public uint tailor_id; // 0x10
	[ProtoMember(2)]
	public bool base_unlock; // 0x14
	[ProtoMember(3)]
	public List<TailorUnlockInfo.UnlockItem> unlock_items; // 0x18

	// Methods

	// RVA: 0x3CB0234 Offset: 0x3CB0234 VA: 0x3CB0234
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class UnlockItem // TypeDefIndex: 9236
{

	// Fields
	[ProtoMember(1)]
	public uint unlock_id; // 0x10
	[ProtoMember(2)]
	public bool unlock; // 0x14
	[ProtoMember(3)]
	public uint progress; // 0x18
	[ProtoMember(4)]
	public uint max_process; // 0x1C

	// Methods

	// RVA: 0x3CB02C0 Offset: 0x3CB02C0 VA: 0x3CB02C0
	public void .ctor() { }
}
