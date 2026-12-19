// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelReport : UIBaseModel // TypeDefIndex: 26962
{

	// Fields
	private const string ClanReportTimesKey = "ClanReportTimesKey";

	// Properties
	public uint ClanReportTimes { get; set; }

	// Methods

	// RVA: 0x4CC2104 Offset: 0x4CC2104 VA: 0x4CC2104 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4CC2164 Offset: 0x4CC2164 VA: 0x4CC2164
	internal void SetFeedBackUDP(CLKPJLMCIFK msg) { }

	// RVA: 0x4CC27FC Offset: 0x4CC27FC VA: 0x4CC27FC
	internal void SetFeedbackTCP(ReportFeedbackNtf msg) { }

	// RVA: 0x4CC2C2C Offset: 0x4CC2C2C VA: 0x4CC2C2C
	public void SendHackerReportRequest(ulong m_ReporteeUserId, string m_NickName, uint m_HeadPic, ulong m_MatchID, uint m_GameMode, uint m_MatchMode) { }

	// RVA: 0x4CC2FB0 Offset: 0x4CC2FB0 VA: 0x4CC2FB0
	public uint get_ClanReportTimes() { }

	// RVA: 0x4CC322C Offset: 0x4CC322C VA: 0x4CC322C
	private void set_ClanReportTimes(uint value) { }

	// RVA: 0x4CC33F0 Offset: 0x4CC33F0 VA: 0x4CC33F0
	public void ConsumeClanReportQuota() { }

	// RVA: 0x4CC345C Offset: 0x4CC345C VA: 0x4CC345C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EReportMethod // TypeDefIndex: 26960
{

	// Fields
	public int value__; // 0x0
	public const UIModelReport.EReportMethod Common = 0;
	public const UIModelReport.EReportMethod Ingame_MannualReport = 1;
	public const UIModelReport.EReportMethod Ingame_QuickReport = 2;
	public const UIModelReport.EReportMethod Ingame_MannualReportAfterQuickReport = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26961
{

	// Fields
	public static readonly UIModelReport.<>c <>9; // 0x0
	public static Action<HttpErrorCode, object> <>9__4_0; // 0x8

	// Methods

	// RVA: 0x4CC3464 Offset: 0x4CC3464 VA: 0x4CC3464
	private static void .cctor() { }

	// RVA: 0x4CC34C8 Offset: 0x4CC34C8 VA: 0x4CC34C8
	public void .ctor() { }

	// RVA: 0x4CC34D0 Offset: 0x4CC34D0 VA: 0x4CC34D0
	internal void <SendHackerReportRequest>b__4_0(HttpErrorCode errCode, object obj) { }
}
