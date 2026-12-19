// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelBigEvent_GlobalProgress : UIBaseModel // TypeDefIndex: 24721
{

	// Fields
	private Dictionary<uint, ulong> m_DictUseTypeToCurrentGloabalProgressValue; // 0x20
	public Dictionary<uint, Dictionary<uint, CustomEventProcessSettingDesc>> DictUseTypeToDictProcessSettings; // 0x28
	private Dictionary<uint, List<BigEventTemplateTokenTips>> m_DictUseTypeToListTokenTips; // 0x30
	private readonly Dictionary<uint, List<uint>> m_DictUseTypeToListProcessIdHaveClaimedReward; // 0x38
	public const int PropID_GetProcessSettingDesc = 2;
	public const int PropID_GetRewardStateInfo = 4;
	public const int PropID_GetGlobalProgressValue = 8;
	public const int PropID_ClaimProcessRewards = 16;
	private long m_LastClickCDTime; // 0x40
	public const string FirstInEvt = "MechadrakeB_FirstInAnim_Evt";
	public const string Main_Enter = "UIFX_MechadrakeB_MainPage_Ani";
	public const string Token_UpGrade = "UIFX_MechadrakeB_number";
	public const string DRAGON_SPINE_SPECIAL = "MechadrakeB_Dragon_Special";
	public const string DRAGON_SPINE_IDLE = "MechadrakeB_Dragon_Idle";
	public const string FEMALE_SPINE_SPECIAL = "MechadrakeB_Dragon_Special";
	public const string FEMALE_SPINE_IDLE = "MechadrakeB_Female_Idle";
	public const string RoarEvt = "UIFX_MechadrakeB_Dragon_RoarSmoke_Ani";
	public const int STAGE_1 = 1;
	public const int STAGE_2 = 2;
	public const string Mission_In_Ani = "UIFX_MechadrakeB_MissionPopupWnd_In_Ani";
	public const string Mission_Out_Ani = "UIFX_MechadrakeB_MissionPopupWnd_Out_Ani";

	// Methods

	// RVA: 0x44C2BB8 Offset: 0x44C2BB8 VA: 0x44C2BB8 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x44C2C18 Offset: 0x44C2C18 VA: 0x44C2C18 Slot: 4
	public override void Init() { }

	// RVA: 0x44C2D80 Offset: 0x44C2D80 VA: 0x44C2D80 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x44C2DF8 Offset: 0x44C2DF8 VA: 0x44C2DF8 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x44C2C84 Offset: 0x44C2C84 VA: 0x44C2C84
	private void ClearCachedData() { }

	// RVA: 0x44C2E70 Offset: 0x44C2E70 VA: 0x44C2E70
	public bool HasGetProcessSetting(uint useType) { }

	// RVA: 0x44C2F4C Offset: 0x44C2F4C VA: 0x44C2F4C
	private CustomEventProcessSettingDesc GetProcessSettingByProcessId(uint useType, uint processId) { }

	// RVA: 0x44C3074 Offset: 0x44C3074 VA: 0x44C3074
	public float GetCurrentGlobalProgressPercentage(uint useType) { }

	// RVA: 0x44C33C8 Offset: 0x44C33C8 VA: 0x44C33C8
	public ulong GetCurrentGlobalProgressValue(uint useType) { }

	// RVA: 0x44C348C Offset: 0x44C348C VA: 0x44C348C
	public bool TryGetCurrentGlobalProgressValue(uint useType, out ulong progressValue) { }

	// RVA: 0x44C3170 Offset: 0x44C3170 VA: 0x44C3170
	private ulong GetMaxGloabalProgressValue(uint useType) { }

	// RVA: 0x44C3538 Offset: 0x44C3538 VA: 0x44C3538
	public ulong GetGlobalProgressEndValueByProcessId(uint useType, uint process) { }

	// RVA: 0x44C35C0 Offset: 0x44C35C0 VA: 0x44C35C0
	public float GetGlobalProgressPercentageByProcessId(uint useType, uint process) { }

	// RVA: 0x44C3684 Offset: 0x44C3684 VA: 0x44C3684
	public int GetCanClaimRewardCount(uint useType) { }

	// RVA: 0x44C38CC Offset: 0x44C38CC VA: 0x44C38CC
	public bool GetRewardStateByIndex(uint useType, uint processId, out EActivity.State state) { }

	// RVA: 0x44C3A70 Offset: 0x44C3A70 VA: 0x44C3A70
	public bool IsLobbyEntranceTipsNeedShow(uint useType) { }

	// RVA: 0x44C3AE8 Offset: 0x44C3AE8 VA: 0x44C3AE8
	public void RequestGlobalProgressSetting(uint useType, bool forceReq = false) { }

	// RVA: 0x44C3DF4 Offset: 0x44C3DF4 VA: 0x44C3DF4
	public void RequestGetCurrentGlobalProgressValue(uint useType) { }

	// RVA: 0x44C4074 Offset: 0x44C4074 VA: 0x44C4074
	public void RequestClaimProcessRewards(uint useType, uint processId, UICommonRewardWndController.WndStyleEnum style = 0) { }

	// RVA: 0x44C4350 Offset: 0x44C4350 VA: 0x44C4350
	public void RequestGetRewardState(uint useType) { }

	// RVA: 0x44C45D0 Offset: 0x44C45D0 VA: 0x44C45D0
	public bool HaveRequestRewardState() { }

	// RVA: 0x44C4664 Offset: 0x44C4664 VA: 0x44C4664
	public string GetFirstInAnimKey() { }

	// RVA: 0x44C4814 Offset: 0x44C4814 VA: 0x44C4814
	public ResourceID GetGPTextureTitleVFX(uint useType) { }

	// RVA: 0x44C4AE8 Offset: 0x44C4AE8 VA: 0x44C4AE8
	public ResourceID GetGPProgressBGVFX(uint useType) { }

	// RVA: 0x44C4D0C Offset: 0x44C4D0C VA: 0x44C4D0C
	public ResourceID GetGPMainBgVFX(uint useType) { }

	// RVA: 0x44C4F30 Offset: 0x44C4F30 VA: 0x44C4F30
	public ResourceID GetGPItemNumberVFX(uint useType) { }

	// RVA: 0x44C5154 Offset: 0x44C5154 VA: 0x44C5154
	public ResourceID GetGPExchangeStoreVFX(uint useType) { }

	// RVA: 0x44C5378 Offset: 0x44C5378 VA: 0x44C5378
	public ResourceID GetGPBoardExchangeStoreVFX(uint useType) { }

	// RVA: 0x44C559C Offset: 0x44C559C VA: 0x44C559C
	public ResourceID GetGPProgressBarVFX(uint useType) { }

	// RVA: 0x44C4A38 Offset: 0x44C4A38 VA: 0x44C4A38
	private bool GetResult(string str) { }

	// RVA: 0x44C57C0 Offset: 0x44C57C0 VA: 0x44C57C0
	public bool TryClick() { }

	// RVA: 0x44C5904 Offset: 0x44C5904 VA: 0x44C5904
	public void .ctor() { }

	// RVA: 0x44C5A8C Offset: 0x44C5A8C VA: 0x44C5A8C
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x44C5A94 Offset: 0x44C5A94 VA: 0x44C5A94
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x44C5A9C Offset: 0x44C5A9C VA: 0x44C5A9C
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SpineGo // TypeDefIndex: 24712
{

	// Fields
	protected List<GameObject> m_ListEffects; // 0x10
	protected GameObject gameObject; // 0x18
	protected Transform transform; // 0x20
	protected SkeletonAnimation skeletonAnimation; // 0x28

	// Methods

	// RVA: 0x44C5AA4 Offset: 0x44C5AA4 VA: 0x44C5AA4
	public void .ctor() { }

	// RVA: 0x44C5B30 Offset: 0x44C5B30 VA: 0x44C5B30
	protected void Init(ResourceID res_id, Transform parent) { }

	// RVA: 0x44C5E58 Offset: 0x44C5E58 VA: 0x44C5E58
	public void LinkSpine(GameObject goSpine) { }

	// RVA: 0x44C5C8C Offset: 0x44C5C8C VA: 0x44C5C8C
	protected GameObject CreateGameObject(ResourceID res_id, Transform parent) { }

	// RVA: 0x44C5F3C Offset: 0x44C5F3C VA: 0x44C5F3C
	public void Play(string animation, bool loop = false) { }

	// RVA: 0x44C6048 Offset: 0x44C6048 VA: 0x44C6048
	public void AddAnimation(string animation, bool loop = false) { }

	// RVA: 0x44C6158 Offset: 0x44C6158 VA: 0x44C6158
	public void SetActive(bool value) { }

	// RVA: 0x44C6244 Offset: 0x44C6244 VA: 0x44C6244
	protected void ClearEffect() { }

	// RVA: 0x44C641C Offset: 0x44C641C VA: 0x44C641C Slot: 4
	public virtual void Destroy() { }

	// RVA: 0x44C6548 Offset: 0x44C6548 VA: 0x44C6548 Slot: 5
	public virtual string GetIdleAnim(uint stage_id) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EntranceSpineGo : UIModelBigEvent_GlobalProgress.SpineGo // TypeDefIndex: 24713
{

	// Fields
	private Transform m_Parent; // 0x30
	private UIModelBigEvent_GlobalProgress.DragonSpineGo m_DragonSpineGo; // 0x38
	private UIModelBigEvent_GlobalProgress.FemaleSpineGo m_FemaleSpineGo; // 0x40
	private SpineAlphaSync m_DragonSpineAlphaSync; // 0x48
	private SpineAlphaSync m_FemaleSpineAlphaSync; // 0x50
	private GameObject roarObj; // 0x58
	private Animation roarAni; // 0x60
	private uint m_RoarDelayCallID; // 0x68
	private uint m_RoarSoundDelayCallID; // 0x6C

	// Methods

	// RVA: 0x44C65E4 Offset: 0x44C65E4 VA: 0x44C65E4
	public void .ctor() { }

	// RVA: 0x44C6670 Offset: 0x44C6670 VA: 0x44C6670
	public void Init(Transform parent) { }

	// RVA: 0x44C6C74 Offset: 0x44C6C74 VA: 0x44C6C74
	public void Play() { }

	// RVA: 0x44C71B0 Offset: 0x44C71B0 VA: 0x44C71B0 Slot: 4
	public override void Destroy() { }

	[CompilerGenerated]
	// RVA: 0x44C72B4 Offset: 0x44C72B4 VA: 0x44C72B4
	private void <Play>b__11_0() { }

	[CompilerGenerated]
	// RVA: 0x44C7380 Offset: 0x44C7380 VA: 0x44C7380
	private void <Play>b__11_1() { }

	// RVA: 0x44C73C4 Offset: 0x44C73C4 VA: 0x44C73C4
	public void <>iFixBaseProxy_Destroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class DragonSpineGo : UIModelBigEvent_GlobalProgress.SpineGo // TypeDefIndex: 24714
{

	// Fields
	private Transform m_Parent; // 0x30

	// Methods

	// RVA: 0x44C6B5C Offset: 0x44C6B5C VA: 0x44C6B5C
	public void .ctor() { }

	// RVA: 0x44C7088 Offset: 0x44C7088 VA: 0x44C7088
	public string GetBornAnim(uint stage_id) { }

	// RVA: 0x44C73C8 Offset: 0x44C73C8 VA: 0x44C73C8 Slot: 5
	public override string GetIdleAnim(uint stage_id) { }

	// RVA: 0x44C7464 Offset: 0x44C7464 VA: 0x44C7464
	public string <>iFixBaseProxy_GetIdleAnim(uint P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FemaleSpineGo : UIModelBigEvent_GlobalProgress.SpineGo // TypeDefIndex: 24715
{

	// Fields
	private Transform m_Parent; // 0x30

	// Methods

	// RVA: 0x44C6BE8 Offset: 0x44C6BE8 VA: 0x44C6BE8
	public void .ctor() { }

	// RVA: 0x44C711C Offset: 0x44C711C VA: 0x44C711C
	public string GetBornAnim(uint stage_id) { }

	// RVA: 0x44C7500 Offset: 0x44C7500 VA: 0x44C7500 Slot: 5
	public override string GetIdleAnim(uint stage_id) { }

	// RVA: 0x44C759C Offset: 0x44C759C VA: 0x44C759C
	public string <>iFixBaseProxy_GetIdleAnim(uint P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24716
{

	// Fields
	public static readonly UIModelBigEvent_GlobalProgress.<>c <>9; // 0x0
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__26_1; // 0x8

	// Methods

	// RVA: 0x44C7638 Offset: 0x44C7638 VA: 0x44C7638
	private static void .cctor() { }

	// RVA: 0x44C769C Offset: 0x44C769C VA: 0x44C769C
	public void .ctor() { }

	// RVA: 0x44C76A4 Offset: 0x44C76A4 VA: 0x44C76A4
	internal CommonRewardItemInfo <RequestClaimProcessRewards>b__26_1(BaseItemInfo item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 24717
{

	// Fields
	public UIModelBigEvent_GlobalProgress <>4__this; // 0x10
	public uint useType; // 0x18

	// Methods

	// RVA: 0x44C3DEC Offset: 0x44C3DEC VA: 0x44C3DEC
	public void .ctor() { }

	// RVA: 0x44C76B0 Offset: 0x44C76B0 VA: 0x44C76B0
	internal void <RequestGlobalProgressSetting>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass25_0 // TypeDefIndex: 24718
{

	// Fields
	public UIModelBigEvent_GlobalProgress <>4__this; // 0x10
	public uint useType; // 0x18

	// Methods

	// RVA: 0x44C406C Offset: 0x44C406C VA: 0x44C406C
	public void .ctor() { }

	// RVA: 0x44C79D0 Offset: 0x44C79D0 VA: 0x44C79D0
	internal void <RequestGetCurrentGlobalProgressValue>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 24719
{

	// Fields
	public UICommonRewardWndController.WndStyleEnum style; // 0x10
	public UIModelBigEvent_GlobalProgress <>4__this; // 0x18
	public uint useType; // 0x20
	public uint processId; // 0x24

	// Methods

	// RVA: 0x44C4348 Offset: 0x44C4348 VA: 0x44C4348
	public void .ctor() { }

	// RVA: 0x44C7B9C Offset: 0x44C7B9C VA: 0x44C7B9C
	internal void <RequestClaimProcessRewards>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 24720
{

	// Fields
	public UIModelBigEvent_GlobalProgress <>4__this; // 0x10
	public uint useType; // 0x18

	// Methods

	// RVA: 0x44C45C8 Offset: 0x44C45C8 VA: 0x44C45C8
	public void .ctor() { }

	// RVA: 0x44C8174 Offset: 0x44C8174 VA: 0x44C8174
	internal void <RequestGetRewardState>b__0(HttpErrorCode errorCode, object res) { }
}
