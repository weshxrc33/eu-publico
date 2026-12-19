// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelPreVeteran : UIBaseModel // TypeDefIndex: 26782
{

	// Fields
	public const uint PropID_ClaimTaskRewards = 2;
	public const uint PropID_PreVeteranInfoUpdate = 4;
	private bool m_IsPreVeteran; // 0x1C
	private uint m_PreVeteranTaskId; // 0x20
	private EAttendance.PreVeteranActionType m_PreVeteranType; // 0x24
	private CSGetPreVeteranTaskDescRes m_TaskDesc; // 0x28
	private List<VeteranTaskInfo> m_TaskInfosList; // 0x30
	private ulong m_PreVeteranStartTime; // 0x38
	private ulong m_PreVeteranEndTime; // 0x40

	// Methods

	// RVA: 0x4BD90BC Offset: 0x4BD90BC VA: 0x4BD90BC Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4BD915C Offset: 0x4BD915C VA: 0x4BD915C Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4BD91BC Offset: 0x4BD91BC VA: 0x4BD91BC
	public void SetPreVeteran() { }

	// RVA: 0x4BD9218 Offset: 0x4BD9218 VA: 0x4BD9218
	public bool IsPreVeteran() { }

	// RVA: 0x4BD9270 Offset: 0x4BD9270 VA: 0x4BD9270
	public void ProcessPreVeteranInfo(CSGetVeteranRewardListRes res) { }

	// RVA: 0x4BD9684 Offset: 0x4BD9684 VA: 0x4BD9684
	public List<ClientVeteranTaskDesc> GetTaskDescList() { }

	// RVA: 0x4BD96FC Offset: 0x4BD96FC VA: 0x4BD96FC
	public string GetTaskTimeStr() { }

	// RVA: 0x4BD9894 Offset: 0x4BD9894 VA: 0x4BD9894
	public ulong GetPreVeteranEndTime() { }

	// RVA: 0x4BD9930 Offset: 0x4BD9930 VA: 0x4BD9930
	public uint GetTaskState(uint taskid) { }

	// RVA: 0x4BD99C4 Offset: 0x4BD99C4 VA: 0x4BD99C4
	public VeteranTaskInfo GetTaskInfo(uint taskId) { }

	// RVA: 0x4BD9B00 Offset: 0x4BD9B00 VA: 0x4BD9B00
	public ClientVeteranTaskDesc GetCurTaskDesc() { }

	// RVA: 0x4BD9C04 Offset: 0x4BD9C04 VA: 0x4BD9C04
	public bool IsAbleToClaimeReward() { }

	// RVA: 0x4BD9DB4 Offset: 0x4BD9DB4 VA: 0x4BD9DB4
	public bool IsAllTaskDone() { }

	// RVA: 0x4BD9F9C Offset: 0x4BD9F9C VA: 0x4BD9F9C
	public EAttendance.PreVeteranActionType GetAttendanceType() { }

	// RVA: 0x4BD942C Offset: 0x4BD942C VA: 0x4BD942C
	public void RequestTaskDesc(HttpManager.Priority priority = 0) { }

	// RVA: 0x4BD9FFC Offset: 0x4BD9FFC VA: 0x4BD9FFC
	public void RequestTaskInfo(HttpManager.Priority priority) { }

	// RVA: 0x4BDA1FC Offset: 0x4BDA1FC VA: 0x4BDA1FC
	public void RequestClaimTaskRewards(uint taskId) { }

	// RVA: 0x4BDA47C Offset: 0x4BDA47C VA: 0x4BDA47C
	private void RefreshTipsNum() { }

	// RVA: 0x4BDA520 Offset: 0x4BDA520 VA: 0x4BDA520
	public void OnTcpUpdateTaskInfos(List<VeteranTaskUpdateInfo> taskInfoList) { }

	// RVA: 0x4BDA9F4 Offset: 0x4BDA9F4 VA: 0x4BDA9F4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4BDA9FC Offset: 0x4BDA9FC VA: 0x4BDA9FC
	private bool <GetCurTaskDesc>b__19_0(ClientVeteranTaskDesc desc) { }

	[CompilerGenerated]
	// RVA: 0x4BDAA20 Offset: 0x4BDAA20 VA: 0x4BDAA20
	private void <RequestTaskInfo>b__24_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4BDAB28 Offset: 0x4BDAB28 VA: 0x4BDAB28
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26777
{

	// Fields
	public static readonly UIModelPreVeteran.<>c <>9; // 0x0
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__25_1; // 0x8

	// Methods

	// RVA: 0x4BDAB30 Offset: 0x4BDAB30 VA: 0x4BDAB30
	private static void .cctor() { }

	// RVA: 0x4BDAB94 Offset: 0x4BDAB94 VA: 0x4BDAB94
	public void .ctor() { }

	// RVA: 0x4BDAB9C Offset: 0x4BDAB9C VA: 0x4BDAB9C
	internal CommonRewardItemInfo <RequestClaimTaskRewards>b__25_1(BaseItemInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 26778
{

	// Fields
	public uint taskId; // 0x10

	// Methods

	// RVA: 0x4BD9AF8 Offset: 0x4BD9AF8 VA: 0x4BD9AF8
	public void .ctor() { }

	// RVA: 0x4BDABA8 Offset: 0x4BDABA8 VA: 0x4BDABA8
	internal bool <GetTaskInfo>b__0(VeteranTaskInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 26779
{

	// Fields
	public UIModelPreVeteran <>4__this; // 0x10
	public HttpManager.Priority priority; // 0x18

	// Methods

	// RVA: 0x4BD9FF4 Offset: 0x4BD9FF4 VA: 0x4BD9FF4
	public void .ctor() { }

	// RVA: 0x4BDABCC Offset: 0x4BDABCC VA: 0x4BDABCC
	internal void <RequestTaskDesc>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0 // TypeDefIndex: 26780
{

	// Fields
	public UIModelPreVeteran <>4__this; // 0x10
	public uint taskId; // 0x18

	// Methods

	// RVA: 0x4BDA474 Offset: 0x4BDA474 VA: 0x4BDA474
	public void .ctor() { }

	// RVA: 0x4BDACF0 Offset: 0x4BDACF0 VA: 0x4BDACF0
	internal void <RequestClaimTaskRewards>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 26781
{

	// Fields
	public VeteranTaskUpdateInfo newTaskInfo; // 0x10

	// Methods

	// RVA: 0x4BDA9AC Offset: 0x4BDA9AC VA: 0x4BDA9AC
	public void .ctor() { }

	// RVA: 0x4BDAFD4 Offset: 0x4BDAFD4 VA: 0x4BDAFD4
	internal bool <OnTcpUpdateTaskInfos>b__0(ClientVeteranTaskDesc desc) { }

	// RVA: 0x4BDB004 Offset: 0x4BDB004 VA: 0x4BDB004
	internal bool <OnTcpUpdateTaskInfos>b__1(VeteranTaskInfo x) { }
}
