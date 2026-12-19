// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CupTierDesc : IMessage // TypeDefIndex: 10648
{

	// Fields
	[ProtoMember(1)]
	public uint cup_type; // 0x10
	[ProtoMember(2)]
	public uint tier; // 0x14
	[ProtoMember(3)]
	public uint tier_lower_bound; // 0x18
	[ProtoMember(4)]
	public bool is_pure_tier; // 0x1C

	// Methods

	// RVA: 0x3FBBFCC Offset: 0x3FBBFCC VA: 0x3FBBFCC
	public void .ctor() { }

	// RVA: 0x3FBBFD4 Offset: 0x3FBBFD4 VA: 0x3FBBFD4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
