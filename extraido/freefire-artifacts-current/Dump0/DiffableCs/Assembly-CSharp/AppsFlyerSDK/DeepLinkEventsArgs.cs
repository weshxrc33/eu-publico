// Dll : Assembly-CSharp.dll
// Namespace: AppsFlyerSDK
public class DeepLinkEventsArgs : EventArgs // TypeDefIndex: 1527
{

	// Fields
	public Dictionary<string, object> deepLink; // 0x10
	[CompilerGenerated]
	private readonly DeepLinkStatus <status>k__BackingField; // 0x18
	[CompilerGenerated]
	private readonly DeepLinkError <error>k__BackingField; // 0x1C

	// Properties
	public DeepLinkStatus status { get; }
	public DeepLinkError error { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x2109140 Offset: 0x2109140 VA: 0x2109140
	public DeepLinkStatus get_status() { }

	[CompilerGenerated]
	// RVA: 0x2109148 Offset: 0x2109148 VA: 0x2109148
	public DeepLinkError get_error() { }

	// RVA: 0x2109150 Offset: 0x2109150 VA: 0x2109150
	public string getMatchType() { }

	// RVA: 0x2109288 Offset: 0x2109288 VA: 0x2109288
	public string getDeepLinkValue() { }

	// RVA: 0x21092E0 Offset: 0x21092E0 VA: 0x21092E0
	public string getClickHttpReferrer() { }

	// RVA: 0x2109338 Offset: 0x2109338 VA: 0x2109338
	public string getMediaSource() { }

	// RVA: 0x2109390 Offset: 0x2109390 VA: 0x2109390
	public string getCampaign() { }

	// RVA: 0x21093E8 Offset: 0x21093E8 VA: 0x21093E8
	public string getCampaignId() { }

	// RVA: 0x2109440 Offset: 0x2109440 VA: 0x2109440
	public string getAfSub1() { }

	// RVA: 0x2109498 Offset: 0x2109498 VA: 0x2109498
	public string getAfSub2() { }

	// RVA: 0x21094F0 Offset: 0x21094F0 VA: 0x21094F0
	public string getAfSub3() { }

	// RVA: 0x2109548 Offset: 0x2109548 VA: 0x2109548
	public string getAfSub4() { }

	// RVA: 0x21095A0 Offset: 0x21095A0 VA: 0x21095A0
	public string getAfSub5() { }

	// RVA: 0x21095F8 Offset: 0x21095F8 VA: 0x21095F8
	public bool isDeferred() { }

	// RVA: 0x21097CC Offset: 0x21097CC VA: 0x21097CC
	public Dictionary<string, object> getDeepLinkDictionary() { }

	// RVA: 0x2108538 Offset: 0x2108538 VA: 0x2108538
	public void .ctor(string str) { }

	// RVA: 0x21091A8 Offset: 0x21091A8 VA: 0x21091A8
	private string getDeepLinkParameter(string name) { }
}
