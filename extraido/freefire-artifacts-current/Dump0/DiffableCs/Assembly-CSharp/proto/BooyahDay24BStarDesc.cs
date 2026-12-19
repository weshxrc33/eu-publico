// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BooyahDay24BStarDesc // TypeDefIndex: 10914
{

	// Fields
	[ProtoMember(1)]
	public BooyahDay24BMode mode; // 0x10
	[ProtoMember(2)]
	public uint claimed_star; // 0x14
	[ProtoMember(3)]
	public uint gopos; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string sub_gopos; // 0x20
	[ProtoMember(5)]
	public List<AwardDesc> award; // 0x28

	// Methods

	// RVA: 0x40AB8C4 Offset: 0x40AB8C4 VA: 0x40AB8C4
	public void .ctor() { }
}
