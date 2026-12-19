// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelLiveTv : UIBaseModel // TypeDefIndex: 26379
{

	// Fields
	private List<LiveDesc> m_TabDesc; // 0x20
	private static string m_LiveTVLobbyRedTipsVerID; // 0x0
	private bool m_HasRequested; // 0x28
	private int m_Version; // 0x2C
	public static string HAS_ENTERED_LIVETV_KEY; // 0x8
	private int m_NowLivingStartTime; // 0x30
	private List<EsportsWebLinkDesc> m_EsportsWebLinkDescs; // 0x38

	// Properties
	public int NowLivingStartTime { get; }

	// Methods

	// RVA: 0x49FDC10 Offset: 0x49FDC10 VA: 0x49FDC10
	public int get_NowLivingStartTime() { }

	// RVA: 0x49FDC70 Offset: 0x49FDC70 VA: 0x49FDC70 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x49FDCD0 Offset: 0x49FDCD0 VA: 0x49FDCD0 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x49FDDA8 Offset: 0x49FDDA8 VA: 0x49FDDA8
	public void ProcessTabDesc(CSGetLiveDescRes live_desc) { }

	// RVA: 0x49FDE9C Offset: 0x49FDE9C VA: 0x49FDE9C
	public void ProcessEsportsWebLinkDesc(List<EsportsWebLinkDesc> esportsWebLinkDescs) { }

	// RVA: 0x49FDF88 Offset: 0x49FDF88 VA: 0x49FDF88
	public bool IsNowLiving() { }

	// RVA: 0x49FE360 Offset: 0x49FE360 VA: 0x49FE360
	public string GetTournamentWebLink(ETournamentWebLink type) { }

	// RVA: 0x49FE624 Offset: 0x49FE624 VA: 0x49FE624
	public string TournamentURL() { }

	// RVA: 0x49FE838 Offset: 0x49FE838 VA: 0x49FE838
	public string LiveTVURL() { }

	// RVA: 0x49FEA4C Offset: 0x49FEA4C VA: 0x49FEA4C
	public string BooyahTVURL() { }

	// RVA: 0x49FEC60 Offset: 0x49FEC60 VA: 0x49FEC60
	public string LiveTVReqPointWebRequestURL() { }

	// RVA: 0x49FEE00 Offset: 0x49FEE00 VA: 0x49FEE00
	public string TournamentTabName() { }

	// RVA: 0x49FEFA0 Offset: 0x49FEFA0 VA: 0x49FEFA0
	public string LiveTabName() { }

	// RVA: 0x49FF140 Offset: 0x49FF140 VA: 0x49FF140
	public string BooyahTabName() { }

	// RVA: 0x49FF2E0 Offset: 0x49FF2E0 VA: 0x49FF2E0
	public void LiveTvRedTip(int version) { }

	// RVA: 0x49FF47C Offset: 0x49FF47C VA: 0x49FF47C
	public void RequesetLiveTvVersion() { }

	// RVA: 0x49FF64C Offset: 0x49FF64C VA: 0x49FF64C
	public void .ctor() { }

	// RVA: 0x49FF734 Offset: 0x49FF734 VA: 0x49FF734
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x49FF7C8 Offset: 0x49FF7C8 VA: 0x49FF7C8
	private void <RequesetLiveTvVersion>b__25_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x49FF910 Offset: 0x49FF910 VA: 0x49FF910
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class LiveTvVersion // TypeDefIndex: 26375
{

	// Fields
	public Dictionary<string, string> data; // 0x10

	// Methods

	// RVA: 0x49FF918 Offset: 0x49FF918 VA: 0x49FF918
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum LiveType // TypeDefIndex: 26376
{

	// Fields
	public int value__; // 0x0
	public const UIModelLiveTv.LiveType LiveTVReqPointWebRequest = 9999;
	public const UIModelLiveTv.LiveType LiveTV = 1;
	public const UIModelLiveTv.LiveType BooyahTV = 2;
	public const UIModelLiveTv.LiveType Tournament = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26377
{

	// Fields
	public static readonly UIModelLiveTv.<>c <>9; // 0x0
	public static Predicate<LiveDesc> <>9__17_0; // 0x8
	public static Predicate<LiveDesc> <>9__18_0; // 0x10
	public static Predicate<LiveDesc> <>9__19_0; // 0x18
	public static Predicate<LiveDesc> <>9__20_0; // 0x20
	public static Predicate<LiveDesc> <>9__21_0; // 0x28
	public static Predicate<LiveDesc> <>9__22_0; // 0x30
	public static Predicate<LiveDesc> <>9__23_0; // 0x38

	// Methods

	// RVA: 0x49FF920 Offset: 0x49FF920 VA: 0x49FF920
	private static void .cctor() { }

	// RVA: 0x49FF984 Offset: 0x49FF984 VA: 0x49FF984
	public void .ctor() { }

	// RVA: 0x49FF98C Offset: 0x49FF98C VA: 0x49FF98C
	internal bool <TournamentURL>b__17_0(LiveDesc x) { }

	// RVA: 0x49FF9AC Offset: 0x49FF9AC VA: 0x49FF9AC
	internal bool <LiveTVURL>b__18_0(LiveDesc x) { }

	// RVA: 0x49FF9CC Offset: 0x49FF9CC VA: 0x49FF9CC
	internal bool <BooyahTVURL>b__19_0(LiveDesc x) { }

	// RVA: 0x49FF9EC Offset: 0x49FF9EC VA: 0x49FF9EC
	internal bool <LiveTVReqPointWebRequestURL>b__20_0(LiveDesc x) { }

	// RVA: 0x49FFA10 Offset: 0x49FFA10 VA: 0x49FFA10
	internal bool <TournamentTabName>b__21_0(LiveDesc x) { }

	// RVA: 0x49FFA30 Offset: 0x49FFA30 VA: 0x49FFA30
	internal bool <LiveTabName>b__22_0(LiveDesc x) { }

	// RVA: 0x49FFA50 Offset: 0x49FFA50 VA: 0x49FFA50
	internal bool <BooyahTabName>b__23_0(LiveDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 26378
{

	// Fields
	public ETournamentWebLink type; // 0x10

	// Methods

	// RVA: 0x49FE61C Offset: 0x49FE61C VA: 0x49FE61C
	public void .ctor() { }

	// RVA: 0x49FFA70 Offset: 0x49FFA70 VA: 0x49FFA70
	internal bool <GetTournamentWebLink>b__0(EsportsWebLinkDesc desc) { }
}
