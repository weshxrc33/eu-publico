// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelAnnoucementReward : UIBaseModel // TypeDefIndex: 25302
{

	// Fields
	public const uint PropID_AttendanceLisUpdate = 8;
	public const uint PropID_GetReward = 16;
	public const uint PropID_TurntableAttendanceListUpdate = 32;
	public const uint PropID_TurntableSigned = 64;
	private List<AttendaceItemInfo> m_AttendaceInfoList; // 0x20
	public bool HaveGetAttendance; // 0x28
	private DateTime m_AttendanceEndTime; // 0x30
	private AwardItemInfo m_CurrentAwardInfo; // 0x38
	private DateTimeOffset m_BeijingLastSignedTime; // 0x40
	private int m_LastSignedIndex; // 0x50
	private string m_SignPictureUrl; // 0x58
	private string m_SignDesc; // 0x60
	private bool m_WaitingForReponse; // 0x68
	private bool m_IsSignedToday; // 0x69
	private uint m_ConfigId; // 0x6C
	private AttendanceList m_TurntableAttendanceRes; // 0x70
	private DateTime m_LastRefreshTurntableDateTime; // 0x78
	private bool waitTurntableResponse; // 0x80

	// Properties
	public List<AttendaceItemInfo> AttendaceInfoList { get; }
	public DateTime AttendanceEndTime { get; }
	public AwardItemInfo CurrentAwardInfo { get; }
	public DateTimeOffset LastSingedTime { get; }
	public int LastSignedIndex { get; }
	public string SignPictureUrl { get; }
	public string SignDesc { get; }
	public AttendanceList TurntableAttendanceRes { get; }

	// Methods

	// RVA: 0x46595AC Offset: 0x46595AC VA: 0x46595AC Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x465960C Offset: 0x465960C VA: 0x465960C
	public List<AttendaceItemInfo> get_AttendaceInfoList() { }

	// RVA: 0x4659664 Offset: 0x4659664 VA: 0x4659664
	public DateTime get_AttendanceEndTime() { }

	// RVA: 0x46596BC Offset: 0x46596BC VA: 0x46596BC
	public AwardItemInfo get_CurrentAwardInfo() { }

	// RVA: 0x465971C Offset: 0x465971C VA: 0x465971C
	public DateTimeOffset get_LastSingedTime() { }

	// RVA: 0x4659780 Offset: 0x4659780 VA: 0x4659780
	public int get_LastSignedIndex() { }

	// RVA: 0x46597E0 Offset: 0x46597E0 VA: 0x46597E0
	public string get_SignPictureUrl() { }

	// RVA: 0x4659840 Offset: 0x4659840 VA: 0x4659840
	public string get_SignDesc() { }

	// RVA: 0x4659898 Offset: 0x4659898 VA: 0x4659898
	public AttendanceList get_TurntableAttendanceRes() { }

	// RVA: 0x46598F8 Offset: 0x46598F8 VA: 0x46598F8
	public bool IsSignedToday() { }

	// RVA: 0x4659950 Offset: 0x4659950 VA: 0x4659950
	public bool CheckIsNeedAutoSign() { }

	// RVA: 0x4659AD8 Offset: 0x4659AD8 VA: 0x4659AD8 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4659C58 Offset: 0x4659C58 VA: 0x4659C58
	public void RequestAttendanceRes(uint httpOp = 0, bool force = false, LoadingType loadingType = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4659FAC Offset: 0x4659FAC VA: 0x4659FAC
	public void RequestGetVeteranRewardList(HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x465A1D0 Offset: 0x465A1D0 VA: 0x465A1D0
	public void ProcessTurntableRes(AttendanceList rewards) { }

	// RVA: 0x465A3C4 Offset: 0x465A3C4 VA: 0x465A3C4
	public void ProcessAttendanceRes(AttendanceList res) { }

	// RVA: 0x465A88C Offset: 0x465A88C VA: 0x465A88C
	public void AttendanceSignin(AwardItemInfo itemInfo, int AttendaceInfoIndex) { }

	// RVA: 0x465AB50 Offset: 0x465AB50 VA: 0x465AB50 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x465AC6C Offset: 0x465AC6C VA: 0x465AC6C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x465ADB4 Offset: 0x465ADB4 VA: 0x465ADB4
	private void <RequestAttendanceRes>b__37_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x465B030 Offset: 0x465B030 VA: 0x465B030
	public void <>iFixBaseProxy_Logout(object[] P0) { }

	// RVA: 0x465B038 Offset: 0x465B038 VA: 0x465B038
	public void <>iFixBaseProxy_Login(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyArgs // TypeDefIndex: 25298
{

	// Fields
	public bool success; // 0x10
	public uint signId; // 0x14

	// Methods

	// RVA: 0x465B040 Offset: 0x465B040 VA: 0x465B040
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25299
{

	// Fields
	public static readonly UIModelAnnoucementReward.<>c <>9; // 0x0
	public static Comparison<AttendanceItem> <>9__40_0; // 0x8

	// Methods

	// RVA: 0x465B048 Offset: 0x465B048 VA: 0x465B048
	private static void .cctor() { }

	// RVA: 0x465B0AC Offset: 0x465B0AC VA: 0x465B0AC
	public void .ctor() { }

	// RVA: 0x465B0B4 Offset: 0x465B0B4 VA: 0x465B0B4
	internal int <ProcessTurntableRes>b__40_0(AttendanceItem x, AttendanceItem y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass38_0 // TypeDefIndex: 25300
{

	// Fields
	public HttpManager.EHttpChannel channel; // 0x10

	// Methods

	// RVA: 0x465A1C8 Offset: 0x465A1C8 VA: 0x465A1C8
	public void .ctor() { }

	// RVA: 0x465B0E0 Offset: 0x465B0E0 VA: 0x465B0E0
	internal void <RequestGetVeteranRewardList>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass42_0 // TypeDefIndex: 25301
{

	// Fields
	public int AttendaceInfoIndex; // 0x10
	public UIModelAnnoucementReward <>4__this; // 0x18

	// Methods

	// RVA: 0x465AB48 Offset: 0x465AB48 VA: 0x465AB48
	public void .ctor() { }

	// RVA: 0x465B200 Offset: 0x465B200 VA: 0x465B200
	internal void <AttendanceSignin>b__0(HttpErrorCode errorCode, object res) { }
}
