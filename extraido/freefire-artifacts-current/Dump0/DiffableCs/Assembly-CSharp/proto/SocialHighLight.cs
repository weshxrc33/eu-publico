// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SocialHighLight : IMessage // TypeDefIndex: 6625
{

	// Fields
	[ProtoMember(1)]
	public ESocial.HighLight high_light; // 0x10
	[ProtoMember(2)]
	public long expire_at; // 0x18
	[ProtoMember(3)]
	public uint value; // 0x20

	// Methods

	// RVA: 0x398A924 Offset: 0x398A924 VA: 0x398A924
	public void .ctor() { }

	// RVA: 0x398A92C Offset: 0x398A92C VA: 0x398A92C Slot: 4
	public void ParseFrom(ProtoReader reader) { }

	// RVA: 0x398A9C8 Offset: 0x398A9C8 VA: 0x398A9C8
	public static SocialHighLight GetMaxPriorityHighlight(List<SocialHighLight> socialhighlights, EMatch.MatchMode matchMode = 0) { }

	// RVA: 0x398ABB4 Offset: 0x398ABB4 VA: 0x398ABB4
	public static List<SocialHighLight> GetTeamUpRecommendSocialHighlightBR(List<SocialHighLight> socialhighlights) { }

	// RVA: 0x398AF4C Offset: 0x398AF4C VA: 0x398AF4C
	public static List<SocialHighLight> GetTeamUpRecommendSocialHighlightCS(List<SocialHighLight> socialhighlights) { }

	// RVA: 0x398B2E4 Offset: 0x398B2E4 VA: 0x398B2E4
	private static uint GetTeamUpRecommendPriortyBR(SocialHighLight socialHighLight) { }

	// RVA: 0x398B33C Offset: 0x398B33C VA: 0x398B33C
	private static uint GetTeamUpRecommendPriortyCS(SocialHighLight socialHighLight) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 6624
{

	// Fields
	public static readonly SocialHighLight.<>c <>9; // 0x0
	public static Comparison<SocialHighLight> <>9__7_0; // 0x8
	public static Comparison<SocialHighLight> <>9__8_0; // 0x10

	// Methods

	// RVA: 0x398B394 Offset: 0x398B394 VA: 0x398B394
	private static void .cctor() { }

	// RVA: 0x398B3F8 Offset: 0x398B3F8 VA: 0x398B3F8
	public void .ctor() { }

	// RVA: 0x398B400 Offset: 0x398B400 VA: 0x398B400
	internal int <GetTeamUpRecommendSocialHighlightBR>b__7_0(SocialHighLight a, SocialHighLight b) { }

	// RVA: 0x398B4F0 Offset: 0x398B4F0 VA: 0x398B4F0
	internal int <GetTeamUpRecommendSocialHighlightCS>b__8_0(SocialHighLight a, SocialHighLight b) { }
}
