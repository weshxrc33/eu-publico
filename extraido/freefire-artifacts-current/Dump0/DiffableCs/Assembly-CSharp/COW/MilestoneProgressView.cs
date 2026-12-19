// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MilestoneProgressView : MonoBehaviour, IUIModelDataChangeObserver // TypeDefIndex: 14980
{

	// Fields
	public UILabel m_NumLabel; // 0x20
	public UINetworkTextureExt m_NumTexture; // 0x28
	public UINetworkTextureExt m_RewardIconTexture; // 0x30
	public UINetworkTextureExt m_ShareIconTexture; // 0x38
	public UISlider m_ProgressSlider; // 0x40
	public UINetworkTextureExt m_BackgroundTexture; // 0x48
	public UINetworkTextureExt m_ForegroundTexture; // 0x50
	public UILabel m_MileageLabel; // 0x58
	public UINetworkTextureExt m_StageBgTexture; // 0x60
	public UILabel m_ProgressValueLabel; // 0x68
	public UINetworkTextureExt m_ProgressDiTexture; // 0x70
	public UINetworkTextureExt m_RedDotTexture; // 0x78
	public GameObject m_ThumbGo; // 0x80
	public UINetworkTextureExt m_HighLighTexture; // 0x88
	public Transform m_EffectParent; // 0x90
	public UIButton m_RewardBtn; // 0x98
	public UIButton m_ShareBtn; // 0xA0
	protected Animation m_Animation; // 0xA8
	protected UIModelBigEvent_Milestone.IProgressInfo m_Info; // 0xB0
	protected CustomMilestoneProgressDesc m_ProgressDesc; // 0xB8
	protected UIModelBigEvent_Milestone m_ModelMilestone; // 0xC0
	protected UIModelBigEventTemplate m_ModelBigEventTemplate; // 0xC8
	protected UIModelBigEvent_Milestone.ProgressStatus m_Status; // 0xD0
	protected uint m_Progress; // 0xD4
	protected CustomMilestoneShareDesc m_ShareDesc; // 0xD8
	protected uint m_CurrentUseType; // 0xE0
	protected GameObject m_EffectGo; // 0xE8
	protected GameObject m_HighLighEffectGo; // 0xF0
	protected uint mEffectDelayKey; // 0xF8
	protected UIModelBigEvent_Milestone.IProgressAnimation m_ProgressAnimation; // 0x100
	protected string m_strNumTextureUrl; // 0x108
	protected string m_strRewardIconTextureUrl; // 0x110
	protected bool m_FirstShare; // 0x118

	// Properties
	public uint StageId { get; }

	// Methods

	// RVA: 0x17F2C84 Offset: 0x17F2C84 VA: 0x17F2C84
	public uint get_StageId() { }

	// RVA: 0x17F2D9C Offset: 0x17F2D9C VA: 0x17F2D9C
	private void Awake() { }

	// RVA: 0x17F2E04 Offset: 0x17F2E04 VA: 0x17F2E04
	private void OnDestroy() { }

	// RVA: 0x17F2E6C Offset: 0x17F2E6C VA: 0x17F2E6C Slot: 6
	protected virtual void OnUIInit() { }

	// RVA: 0x17F31B4 Offset: 0x17F31B4 VA: 0x17F31B4 Slot: 7
	protected virtual void OnUIDestroy() { }

	// RVA: 0x17F344C Offset: 0x17F344C VA: 0x17F344C Slot: 8
	public virtual void SetData(UIModelBigEvent_Milestone.IProgressInfo info, uint useType, UIModelBigEvent_Milestone.IProgressAnimation anim) { }

	// RVA: 0x17F3E38 Offset: 0x17F3E38 VA: 0x17F3E38 Slot: 9
	public virtual void PlayUnlockEffect(Action<uint> callback) { }

	// RVA: 0x17F4588 Offset: 0x17F4588 VA: 0x17F4588 Slot: 10
	protected virtual void SetStatus(UIModelBigEvent_Milestone.ProgressStatus status, MilestoneProgressView.ProgressStatusMode mode) { }

	// RVA: 0x17F516C Offset: 0x17F516C VA: 0x17F516C
	public Vector3 GetThumbPosition() { }

	// RVA: 0x17F524C Offset: 0x17F524C VA: 0x17F524C Slot: 11
	public virtual void OnReceiveStageReward(ExchangeChangeData rewards, Action closeAction) { }

	// RVA: 0x17F548C Offset: 0x17F548C VA: 0x17F548C Slot: 12
	protected virtual void PlayerRewardAndShareSwitchAnim() { }

	// RVA: 0x17F5734 Offset: 0x17F5734 VA: 0x17F5734 Slot: 13
	public virtual void SetProgress(uint progress, float duration, bool effect, Action<uint> callback) { }

	// RVA: 0x17F6144 Offset: 0x17F6144 VA: 0x17F6144 Slot: 14
	protected virtual void OnClickRewardBtn() { }

	// RVA: 0x17F68E4 Offset: 0x17F68E4 VA: 0x17F68E4 Slot: 15
	protected virtual void OnClickShareBtn() { }

	// RVA: 0x17F6C4C Offset: 0x17F6C4C VA: 0x17F6C4C Slot: 4
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x17F6D3C Offset: 0x17F6D3C VA: 0x17F6D3C Slot: 5
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x17F6DC0 Offset: 0x17F6DC0 VA: 0x17F6DC0 Slot: 16
	protected virtual void SetShareActive(bool active) { }

	// RVA: 0x17F7330 Offset: 0x17F7330 VA: 0x17F7330 Slot: 17
	protected virtual void SetEffectActive(bool active) { }

	// RVA: 0x17F7594 Offset: 0x17F7594 VA: 0x17F7594 Slot: 18
	protected virtual void SetThumbActive(bool active) { }

	// RVA: 0x17F77B4 Offset: 0x17F77B4 VA: 0x17F77B4 Slot: 19
	protected virtual void SetRedDotActive(int count) { }

	// RVA: 0x17F78B0 Offset: 0x17F78B0 VA: 0x17F78B0 Slot: 20
	protected virtual void SetRewardIconTextureState(UINetworkTexture texture, UIModelBigEvent_Milestone.ProgressStatus status) { }

	// RVA: 0x17F710C Offset: 0x17F710C VA: 0x17F710C
	protected void SetTween(GameObject go, bool active) { }

	// RVA: 0x17F3D08 Offset: 0x17F3D08 VA: 0x17F3D08
	protected void SetUINetworkTexture(UINetworkTexture texture, string url) { }

	// RVA: 0x17F4D98 Offset: 0x17F4D98 VA: 0x17F4D98
	protected AnimationClip GetAnimationClip(Animation anim) { }

	// RVA: 0x17F7A44 Offset: 0x17F7A44 VA: 0x17F7A44
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x17F7A4C Offset: 0x17F7A4C VA: 0x17F7A4C
	private void <PlayerRewardAndShareSwitchAnim>b__45_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected enum ProgressStatusMode // TypeDefIndex: 14975
{

	// Fields
	public int value__; // 0x0
	public const MilestoneProgressView.ProgressStatusMode Init = 0;
	public const MilestoneProgressView.ProgressStatusMode Force = 1;
	public const MilestoneProgressView.ProgressStatusMode Pre = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14976
{

	// Fields
	public static readonly MilestoneProgressView.<>c <>9; // 0x0
	public static Converter<AwardDesc, BaseItemInfo> <>9__47_0; // 0x8

	// Methods

	// RVA: 0x17F7B10 Offset: 0x17F7B10 VA: 0x17F7B10
	private static void .cctor() { }

	// RVA: 0x17F7B74 Offset: 0x17F7B74 VA: 0x17F7B74
	public void .ctor() { }

	// RVA: 0x17F7B7C Offset: 0x17F7B7C VA: 0x17F7B7C
	internal BaseItemInfo <OnClickRewardBtn>b__47_0(AwardDesc item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0 // TypeDefIndex: 14977
{

	// Fields
	public float duration; // 0x10
	public Action<uint> callback; // 0x18
	public MilestoneProgressView <>4__this; // 0x20
	public float progress; // 0x28
	public float time; // 0x2C

	// Methods

	// RVA: 0x17F4580 Offset: 0x17F4580 VA: 0x17F4580
	public void .ctor() { }

	// RVA: 0x17F7C04 Offset: 0x17F7C04 VA: 0x17F7C04
	internal void <PlayUnlockEffect>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass44_0 // TypeDefIndex: 14978
{

	// Fields
	public Action closeAction; // 0x10
	public MilestoneProgressView <>4__this; // 0x18

	// Methods

	// RVA: 0x17F5484 Offset: 0x17F5484 VA: 0x17F5484
	public void .ctor() { }

	// RVA: 0x17F80F8 Offset: 0x17F80F8 VA: 0x17F80F8
	internal void <OnReceiveStageReward>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass46_0 // TypeDefIndex: 14979
{

	// Fields
	public float duration; // 0x10
	public Action<uint> callback; // 0x18
	public MilestoneProgressView <>4__this; // 0x20
	public uint progress; // 0x28
	public float time; // 0x2C

	// Methods

	// RVA: 0x17F613C Offset: 0x17F613C VA: 0x17F613C
	public void .ctor() { }

	// RVA: 0x17F81F0 Offset: 0x17F81F0 VA: 0x17F81F0
	internal void <SetProgress>b__0() { }
}
