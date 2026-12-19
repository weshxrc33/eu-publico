// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class SocialHighLight : IMessage // TypeDefIndex: 2388
{

	// Fields
	[ProtoMember(1)]
	public ESocial.HighLight high_light; // 0x10
	[ProtoMember(2)]
	public long expire_at; // 0x18
	[ProtoMember(3)]
	public uint value; // 0x20

	// Methods

	// RVA: 0x23140FC Offset: 0x23140FC VA: 0x23140FC
	public void .ctor() { }

	// RVA: 0x2314104 Offset: 0x2314104 VA: 0x2314104 Slot: 4
	public void ParseFrom(ProtoReader reader) { }

	// RVA: 0x23141A0 Offset: 0x23141A0 VA: 0x23141A0
	public static SocialHighLight GetMaxPriorityHighlight(List<SocialHighLight> socialhighlights, EMatch.MatchMode matchMode = 0) { }

	// RVA: 0x231438C Offset: 0x231438C VA: 0x231438C
	public static List<SocialHighLight> GetTeamUpRecommendSocialHighlightBR(List<SocialHighLight> socialhighlights) { }

	// RVA: 0x23146E4 Offset: 0x23146E4 VA: 0x23146E4
	public static List<SocialHighLight> GetTeamUpRecommendSocialHighlightCS(List<SocialHighLight> socialhighlights) { }

	// RVA: 0x2314A3C Offset: 0x2314A3C VA: 0x2314A3C
	private static uint GetTeamUpRecommendPriortyBR(SocialHighLight socialHighLight) { }

	// RVA: 0x2314A8C Offset: 0x2314A8C VA: 0x2314A8C
	private static uint GetTeamUpRecommendPriortyCS(SocialHighLight socialHighLight) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 2387
{

	// Fields
	public static readonly SocialHighLight.<>c <>9; // 0x0
	public static Comparison<SocialHighLight> <>9__7_0; // 0x8
	public static Comparison<SocialHighLight> <>9__8_0; // 0x10

	// Methods

	// RVA: 0x2314ADC Offset: 0x2314ADC VA: 0x2314ADC
	private static void .cctor() { }

	// RVA: 0x2314B40 Offset: 0x2314B40 VA: 0x2314B40
	public void .ctor() { }

	// RVA: 0x2314B48 Offset: 0x2314B48 VA: 0x2314B48
	internal int <GetTeamUpRecommendSocialHighlightBR>b__7_0(SocialHighLight a, SocialHighLight b) { }

	// RVA: 0x2314BE0 Offset: 0x2314BE0 VA: 0x2314BE0
	internal int <GetTeamUpRecommendSocialHighlightCS>b__8_0(SocialHighLight a, SocialHighLight b) { }
}
