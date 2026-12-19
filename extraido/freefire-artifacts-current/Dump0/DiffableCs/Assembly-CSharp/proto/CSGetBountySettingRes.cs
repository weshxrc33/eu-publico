// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetBountySettingRes // TypeDefIndex: 8607
{

	// Fields
	[ProtoMember(1)]
	public BountySettingDesc setting; // 0x10
	[ProtoMember(2)]
	public List<BigEventTokenTipsDesc> exchange_token_tips; // 0x18
	[ProtoMember(3)]
	public List<BountyPlayerRatingDesc> player_ratings; // 0x20

	// Methods

	// RVA: 0x3C9E604 Offset: 0x3C9E604 VA: 0x3C9E604
	public void .ctor() { }
}
