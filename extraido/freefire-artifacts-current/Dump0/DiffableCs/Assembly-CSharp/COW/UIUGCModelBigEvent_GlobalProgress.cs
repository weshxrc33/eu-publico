// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCModelBigEvent_GlobalProgress : UIBaseModel // TypeDefIndex: 24741
{

	// Fields
	private Dictionary<uint, ulong> m_DictUseTypeToCurrentGloabalProgressValue; // 0x20
	public Dictionary<uint, Dictionary<uint, CustomEventProcessSettingDesc>> DictUseTypeToDictProcessSettings; // 0x28
	private readonly Dictionary<uint, List<uint>> m_DictUseTypeToListProcessIdHaveClaimedReward; // 0x30
	public const int PropID_GetProcessSettingDesc = 2;
	public const int PropID_GetRewardStateInfo = 4;
	public const int PropID_GetGlobalProgressValue = 8;
	public const int PropID_ClaimProcessRewards = 16;

	// Methods

	// RVA: 0x44D0A58 Offset: 0x44D0A58 VA: 0x44D0A58 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x44D0AB8 Offset: 0x44D0AB8 VA: 0x44D0AB8 Slot: 4
	public override void Init() { }

	// RVA: 0x44D0C08 Offset: 0x44D0C08 VA: 0x44D0C08 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x44D0C80 Offset: 0x44D0C80 VA: 0x44D0C80 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x44D0B24 Offset: 0x44D0B24 VA: 0x44D0B24
	private void ClearCachedData() { }

	// RVA: 0x44D0CF8 Offset: 0x44D0CF8 VA: 0x44D0CF8
	public bool HasGetProcessSetting(uint useType) { }

	// RVA: 0x44D0DD4 Offset: 0x44D0DD4 VA: 0x44D0DD4
	private CustomEventProcessSettingDesc GetProcessSettingByProcessId(uint useType, uint processId) { }

	// RVA: 0x44D0EFC Offset: 0x44D0EFC VA: 0x44D0EFC
	public float GetCurrentGlobalProgressPercentage(uint useType) { }

	// RVA: 0x44D1250 Offset: 0x44D1250 VA: 0x44D1250
	public ulong GetCurrentGlobalProgressValue(uint useType) { }

	// RVA: 0x44D0FF8 Offset: 0x44D0FF8 VA: 0x44D0FF8
	private ulong GetMaxGloabalProgressValue(uint useType) { }

	// RVA: 0x44D130C Offset: 0x44D130C VA: 0x44D130C
	public ulong GetGlobalProgressEndValueByProcessId(uint useType, uint process) { }

	// RVA: 0x44D1394 Offset: 0x44D1394 VA: 0x44D1394
	public float GetGlobalProgressPercentageByProcessId(uint useType, uint process) { }

	// RVA: 0x44D1458 Offset: 0x44D1458 VA: 0x44D1458
	public int GetCanClaimRewardCount(uint useType) { }

	// RVA: 0x44D16A0 Offset: 0x44D16A0 VA: 0x44D16A0
	public bool GetRewardStateByIndex(uint useType, uint processId, out EActivity.State state) { }

	// RVA: 0x44D1844 Offset: 0x44D1844 VA: 0x44D1844
	public bool IsLobbyEntranceTipsNeedShow(uint useType) { }

	// RVA: 0x44D18BC Offset: 0x44D18BC VA: 0x44D18BC
	public void RequestGlobalProgressSetting(uint useType, bool forceReq = false) { }

	// RVA: 0x44D1BC8 Offset: 0x44D1BC8 VA: 0x44D1BC8
	public void RequestGetCurrentGlobalProgressValue(uint useType) { }

	// RVA: 0x44D1E48 Offset: 0x44D1E48 VA: 0x44D1E48
	public void RequestClaimProcessRewards(uint useType, uint processId) { }

	// RVA: 0x44D2118 Offset: 0x44D2118 VA: 0x44D2118
	public void RequestGetRewardState(uint useType) { }

	// RVA: 0x44D2398 Offset: 0x44D2398 VA: 0x44D2398
	public void .ctor() { }

	// RVA: 0x44D24CC Offset: 0x44D24CC VA: 0x44D24CC
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x44D24D4 Offset: 0x44D24D4 VA: 0x44D24D4
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x44D24DC Offset: 0x44D24DC VA: 0x44D24DC
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24736
{

	// Fields
	public static readonly UIUGCModelBigEvent_GlobalProgress.<>c <>9; // 0x0
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__24_1; // 0x8

	// Methods

	// RVA: 0x44D24E4 Offset: 0x44D24E4 VA: 0x44D24E4
	private static void .cctor() { }

	// RVA: 0x44D2548 Offset: 0x44D2548 VA: 0x44D2548
	public void .ctor() { }

	// RVA: 0x44D2550 Offset: 0x44D2550 VA: 0x44D2550
	internal CommonRewardItemInfo <RequestClaimProcessRewards>b__24_1(BaseItemInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 24737
{

	// Fields
	public UIUGCModelBigEvent_GlobalProgress <>4__this; // 0x10
	public uint useType; // 0x18

	// Methods

	// RVA: 0x44D1BC0 Offset: 0x44D1BC0 VA: 0x44D1BC0
	public void .ctor() { }

	// RVA: 0x44D255C Offset: 0x44D255C VA: 0x44D255C
	internal void <RequestGlobalProgressSetting>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 24738
{

	// Fields
	public UIUGCModelBigEvent_GlobalProgress <>4__this; // 0x10
	public uint useType; // 0x18

	// Methods

	// RVA: 0x44D1E40 Offset: 0x44D1E40 VA: 0x44D1E40
	public void .ctor() { }

	// RVA: 0x44D283C Offset: 0x44D283C VA: 0x44D283C
	internal void <RequestGetCurrentGlobalProgressValue>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 24739
{

	// Fields
	public UIUGCModelBigEvent_GlobalProgress <>4__this; // 0x10
	public uint useType; // 0x18
	public uint processId; // 0x1C

	// Methods

	// RVA: 0x44D2110 Offset: 0x44D2110 VA: 0x44D2110
	public void .ctor() { }

	// RVA: 0x44D2A08 Offset: 0x44D2A08 VA: 0x44D2A08
	internal void <RequestClaimProcessRewards>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0 // TypeDefIndex: 24740
{

	// Fields
	public UIUGCModelBigEvent_GlobalProgress <>4__this; // 0x10
	public uint useType; // 0x18

	// Methods

	// RVA: 0x44D2390 Offset: 0x44D2390 VA: 0x44D2390
	public void .ctor() { }

	// RVA: 0x44D2F8C Offset: 0x44D2F8C VA: 0x44D2F8C
	internal void <RequestGetRewardState>b__0(HttpErrorCode errorCode, object res) { }
}
