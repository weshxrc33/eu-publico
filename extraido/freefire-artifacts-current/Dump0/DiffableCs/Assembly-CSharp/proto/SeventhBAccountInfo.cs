// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SeventhBAccountInfo // TypeDefIndex: 9439
{

	// Fields
	[ProtoMember(1)]
	public SeventhBAccountInfo.SocialType social_type; // 0x10
	[ProtoMember(2)]
	public List<SeventhBChatper> chapters; // 0x18
	[ProtoMember(3)]
	public uint send_msg_id; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string other_message; // 0x28
	[ProtoMember(5, IsPacked = true)]
	public uint[] claimed_progress; // 0x30
	[ProtoMember(6)]
	public ulong signature_time; // 0x38
	[ProtoMember(7)]
	[DefaultValue("")]
	public string signature; // 0x40

	// Methods

	// RVA: 0x3DABEB0 Offset: 0x3DABEB0 VA: 0x3DABEB0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum SocialType // TypeDefIndex: 9438
{

	// Fields
	public int value__; // 0x0
	public const SeventhBAccountInfo.SocialType NONE = 0;
	public const SeventhBAccountInfo.SocialType SOLO = 1;
	public const SeventhBAccountInfo.SocialType TEAM = 2;
}
