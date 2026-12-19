// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIModelReplay : UIBaseModel // TypeDefIndex: 26958
{

	// Fields
	private List<ReplayInfo> m_ReplayInfoList; // 0x20
	private List<UIModelReplay.ReportReplayInfo> m_ReportReplayInfoList; // 0x28
	private Dictionary<ulong, Dictionary<string, int>> m_MatchOffenderMapping; // 0x30
	private Dictionary<string, int> m_OffenderMapping; // 0x38
	private Dictionary<string, int> m_ReporterMapping; // 0x40
	private Dictionary<string, int> m_PlayerMapping; // 0x48
	private List<UIModelReplay.ReportReviewInfo> m_ReportReviewInfoList; // 0x50
	private Dictionary<string, Dictionary<string, int>> m_reviewMatchOffenderMapping; // 0x58
	public bool IsReportReplay; // 0x60
	private UIModelReplay.ReportReplayInfo m_CurReportReplayInfo; // 0x68
	public int m_ReviewType; // 0x70
	private int m_ReviewDurationHours; // 0x74
	private string m_AppStartTime; // 0x78
	private Dictionary<ulong, string> m_ViolationTable; // 0x80
	private Dictionary<string, string> m_ViolationDateTable; // 0x88
	public bool IsReportPlaying; // 0x90
	public UIModelReplay.DateSortMode m_DateMode; // 0x94
	public UIModelReplay.DurationSortMode m_DurationMode; // 0x98
	public readonly string[] STATUS_KEY_ARRAY; // 0xA0
	public const uint PropID_ReplayDeleted = 2;
	public const uint PropID_GetReportReplays = 4;
	public const uint PropID_VerifyAccount = 8;
	public const uint PropID_GetReportReviews = 16;
	private Dictionary<ulong, UIModelReplay.AIReplayResults> m_AIReplayResultsDict; // 0xA8
	private Dictionary<ulong, Dictionary<uint, Dictionary<uint, bool>>> m_CacheSelectListReasonsMapping; // 0xB0

	// Methods

	// RVA: 0x4CBF2B4 Offset: 0x4CBF2B4 VA: 0x4CBF2B4 Slot: 4
	public override void Init() { }

	// RVA: 0x4CBF310 Offset: 0x4CBF310 VA: 0x4CBF310
	public void SetWatchReplayInfo(UIModelReplay.ReportReplayInfo reportReplayInfo) { }

	// RVA: 0x4CBF5B0 Offset: 0x4CBF5B0 VA: 0x4CBF5B0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4CBF610 Offset: 0x4CBF610 VA: 0x4CBF610
	public List<ReplayInfo> GetAllReplaysByTime() { }

	// RVA: 0x4CBF7B4 Offset: 0x4CBF7B4 VA: 0x4CBF7B4
	public bool Play(ReplayInfo info, bool isReportReplay = false, UIModelReplay.ReportReplayInfo reportReplayInfo) { }

	// RVA: 0x4CBF8C4 Offset: 0x4CBF8C4 VA: 0x4CBF8C4
	public void Del(ReplayInfo info) { }

	// RVA: 0x4CBF9B0 Offset: 0x4CBF9B0 VA: 0x4CBF9B0 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4CBFA88 Offset: 0x4CBFA88 VA: 0x4CBFA88
	public void InitCacheReason() { }

	// RVA: 0x4CBFAE4 Offset: 0x4CBFAE4 VA: 0x4CBFAE4
	public void ClearCacheReason() { }

	// RVA: 0x4CBFB74 Offset: 0x4CBFB74 VA: 0x4CBFB74
	public void SetCacheReasonSelect(Dictionary<uint, Dictionary<uint, bool>> reasonMap, uint type, uint reason, bool selectTag) { }

	// RVA: 0x4CBFD08 Offset: 0x4CBFD08 VA: 0x4CBFD08
	public bool CheckCacheReasonSelect(Dictionary<uint, Dictionary<uint, bool>> reasonMap, uint type, uint reason) { }

	// RVA: 0x4CBFE6C Offset: 0x4CBFE6C VA: 0x4CBFE6C
	public void SetCacheReasonSelectListById(ulong id, uint type, uint reason, bool selectTag) { }

	// RVA: 0x4CC0010 Offset: 0x4CC0010 VA: 0x4CC0010
	public bool CheckCacheReasonSelectListById(ulong id, uint type, uint reason) { }

	// RVA: 0x4CC0130 Offset: 0x4CC0130 VA: 0x4CC0130
	public void .ctor() { }

	// RVA: 0x4CC06B4 Offset: 0x4CC06B4 VA: 0x4CC06B4
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4CC06BC Offset: 0x4CC06BC VA: 0x4CC06BC
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ReviewType // TypeDefIndex: 26937
{

	// Fields
	public int value__; // 0x0
	public const UIModelReplay.ReviewType AT_NONE = 0;
	public const UIModelReplay.ReviewType AT_KOL = 1;
	public const UIModelReplay.ReviewType AT_SHANGHAI = 2;
	public const UIModelReplay.ReviewType AT_LOCAL = 3;
	public const UIModelReplay.ReviewType AT_OutSourcing = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum DateSortMode // TypeDefIndex: 26938
{

	// Fields
	public int value__; // 0x0
	public const UIModelReplay.DateSortMode DSM_None = 0;
	public const UIModelReplay.DateSortMode DSM_Ascend = 1;
	public const UIModelReplay.DateSortMode DSM_Descend = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum DurationSortMode // TypeDefIndex: 26939
{

	// Fields
	public int value__; // 0x0
	public const UIModelReplay.DurationSortMode DSM_None = 0;
	public const UIModelReplay.DurationSortMode DSM_Ascend = 1;
	public const UIModelReplay.DurationSortMode DSM_Descend = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Status // TypeDefIndex: 26940
{

	// Fields
	public int value__; // 0x0
	public const UIModelReplay.Status READY = 0;
	public const UIModelReplay.Status PENDING = 1;
	public const UIModelReplay.Status Qualified = 2;
	public const UIModelReplay.Status Violation = 3;
	public const UIModelReplay.Status Hold = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AIReplayResults // TypeDefIndex: 26942
{

	// Fields
	public List<UIModelReplay.AIReplayResultData> replay_results; // 0x10

	// Methods

	// RVA: 0x4CC06C4 Offset: 0x4CC06C4 VA: 0x4CC06C4
	public void SortByHackerProb() { }

	// RVA: 0x4CC082C Offset: 0x4CC082C VA: 0x4CC082C
	public UIModelReplay.AIReplayResults Clone() { }

	// RVA: 0x4CC0E04 Offset: 0x4CC0E04 VA: 0x4CC0E04
	public bool ExistHacker() { }

	// RVA: 0x4CC0AE8 Offset: 0x4CC0AE8 VA: 0x4CC0AE8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26941
{

	// Fields
	public static readonly UIModelReplay.AIReplayResults.<>c <>9; // 0x0
	public static Comparison<UIModelReplay.AIReplayResultData> <>9__1_0; // 0x8

	// Methods

	// RVA: 0x4CC0F84 Offset: 0x4CC0F84 VA: 0x4CC0F84
	private static void .cctor() { }

	// RVA: 0x4CC0FE8 Offset: 0x4CC0FE8 VA: 0x4CC0FE8
	public void .ctor() { }

	// RVA: 0x4CC0FF0 Offset: 0x4CC0FF0 VA: 0x4CC0FF0
	internal int <SortByHackerProb>b__1_0(UIModelReplay.AIReplayResultData x, UIModelReplay.AIReplayResultData y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AIReplayResultData // TypeDefIndex: 26943
{

	// Fields
	public string item_id; // 0x10
	public double hacker_prob; // 0x18
	public bool is_hacker; // 0x20
	public List<UIModelReplay.AIReplayResultSuscipiousInfo> chunk_attentions; // 0x28

	// Methods

	// RVA: 0x4CC0AF0 Offset: 0x4CC0AF0 VA: 0x4CC0AF0
	public UIModelReplay.AIReplayResultData Clone() { }

	// RVA: 0x4CC1020 Offset: 0x4CC1020 VA: 0x4CC1020
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AIReplayResultSuscipiousInfo // TypeDefIndex: 26944
{

	// Fields
	public double start_time; // 0x10
	public double end_time; // 0x18
	public double attention; // 0x20

	// Methods

	// RVA: 0x4CC1028 Offset: 0x4CC1028 VA: 0x4CC1028
	public UIModelReplay.AIReplayResultSuscipiousInfo Clone() { }

	// RVA: 0x4CC1118 Offset: 0x4CC1118 VA: 0x4CC1118
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class VerifyRes // TypeDefIndex: 26945
{

	// Fields
	public string status; // 0x10
	public string msg; // 0x18
	public UIModelReplay.VerifyData data; // 0x20

	// Methods

	// RVA: 0x4CC1120 Offset: 0x4CC1120 VA: 0x4CC1120
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class VerifyData // TypeDefIndex: 26946
{

	// Fields
	public bool is_staff; // 0x10
	public UIModelReplay.StaffInfo staff_info; // 0x18

	// Methods

	// RVA: 0x4CC1128 Offset: 0x4CC1128 VA: 0x4CC1128
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class StaffInfo // TypeDefIndex: 26947
{

	// Fields
	public int review_type; // 0x10
	public int report_progress_duration_hours; // 0x14

	// Methods

	// RVA: 0x4CC1130 Offset: 0x4CC1130 VA: 0x4CC1130
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class VideosRes // TypeDefIndex: 26948
{

	// Fields
	public string status; // 0x10
	public string msg; // 0x18
	public List<UIModelReplay.ReportReplayInfo> data; // 0x20

	// Methods

	// RVA: 0x4CC1138 Offset: 0x4CC1138 VA: 0x4CC1138
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ReasonInfo // TypeDefIndex: 26949
{

	// Fields
	public uint main_reason; // 0x10
	public List<uint> sub_reasons; // 0x18

	// Methods

	// RVA: 0x4CC1140 Offset: 0x4CC1140 VA: 0x4CC1140
	public void .ctor(uint mainReason) { }

	// RVA: 0x4CC11E0 Offset: 0x4CC11E0 VA: 0x4CC11E0
	public UIModelReplay.ReasonInfo Clone() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ReportReplayInfo // TypeDefIndex: 26950
{

	// Fields
	public ulong id; // 0x10
	public ulong match_id; // 0x18
	public int date; // 0x20
	public int game_mode; // 0x24
	public int group_mode; // 0x28
	public List<UIModelReplay.Offender> reported; // 0x30
	public int duration; // 0x38
	public string url; // 0x40
	public int uploaded; // 0x48
	public string release_version; // 0x50
	public UIModelReplay.AIReplayResults replay_check; // 0x58
	public int report_replay_type; // 0x60

	// Methods

	// RVA: 0x4CC14F0 Offset: 0x4CC14F0 VA: 0x4CC14F0
	public UIModelReplay.ReportReplayInfo Clone() { }

	// RVA: 0x4CC1DC4 Offset: 0x4CC1DC4 VA: 0x4CC1DC4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Offender // TypeDefIndex: 26951
{

	// Fields
	public ulong user_id; // 0x10
	public string name; // 0x18
	public int status; // 0x20
	public List<UIModelReplay.Reporter> reporters; // 0x28
	public List<UIModelReplay.ReasonInfo> reasons; // 0x30
	public UIModelReplay.MatchReplayStats match_stats; // 0x38
	public string remark; // 0x40

	// Methods

	// RVA: 0x4CC1844 Offset: 0x4CC1844 VA: 0x4CC1844
	public UIModelReplay.Offender Clone() { }

	// RVA: 0x4CC1F08 Offset: 0x4CC1F08 VA: 0x4CC1F08
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MatchReplayStats // TypeDefIndex: 26952
{

	// Fields
	public int knock_down_count; // 0x10
	public int total_kill_count; // 0x14
	public int head_shot_kill_count; // 0x18
	public double move_distance_byself; // 0x20

	// Methods

	// RVA: 0x4CC1F10 Offset: 0x4CC1F10 VA: 0x4CC1F10
	public UIModelReplay.MatchReplayStats Clone() { }

	// RVA: 0x4CC1FC8 Offset: 0x4CC1FC8 VA: 0x4CC1FC8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Reporter // TypeDefIndex: 26953
{

	// Fields
	public ulong user_id; // 0x10
	public string name; // 0x18
	public int reason; // 0x20
	public uint main_reason; // 0x24
	public uint sub_reason; // 0x28
	public int reporter_time_ms; // 0x2C

	// Methods

	// RVA: 0x4CC1DCC Offset: 0x4CC1DCC VA: 0x4CC1DCC
	public UIModelReplay.Reporter Clone() { }

	// RVA: 0x4CC1FD0 Offset: 0x4CC1FD0 VA: 0x4CC1FD0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ReplayReviewStatus // TypeDefIndex: 26954
{

	// Fields
	public string status; // 0x10
	public string msg; // 0x18
	public List<UIModelReplay.ReportReviewInfo> data; // 0x20

	// Methods

	// RVA: 0x4CC1FD8 Offset: 0x4CC1FD8 VA: 0x4CC1FD8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ReplayReviewMainReason // TypeDefIndex: 26955
{

	// Fields
	public uint main_reason; // 0x10
	public List<uint> sub_reasons; // 0x18

	// Methods

	// RVA: 0x4CC1FE0 Offset: 0x4CC1FE0 VA: 0x4CC1FE0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ReportReviewInfo // TypeDefIndex: 26956
{

	// Fields
	public ulong updated_at; // 0x10
	public ulong created_at; // 0x18
	public string match_id; // 0x20
	public ulong reported_uid; // 0x28
	public string reported_name; // 0x30
	public List<UIModelReplay.ReplayReviewMainReason> audit_reasons; // 0x38
	public int hacker_cdt_id; // 0x40
	public int hacker_tag; // 0x44
	public int ban_reason; // 0x48
	public int death_reason; // 0x4C
	public bool is_hacker; // 0x50
	public int expireSeconds; // 0x54

	// Methods

	// RVA: 0x4CC1FE8 Offset: 0x4CC1FE8 VA: 0x4CC1FE8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26957
{

	// Fields
	public static readonly UIModelReplay.<>c <>9; // 0x0
	public static Comparison<ReplayInfo> <>9__30_0; // 0x8

	// Methods

	// RVA: 0x4CC1FF0 Offset: 0x4CC1FF0 VA: 0x4CC1FF0
	private static void .cctor() { }

	// RVA: 0x4CC2054 Offset: 0x4CC2054 VA: 0x4CC2054
	public void .ctor() { }

	// RVA: 0x4CC205C Offset: 0x4CC205C VA: 0x4CC205C
	internal int <GetAllReplaysByTime>b__30_0(ReplayInfo a, ReplayInfo b) { }
}
