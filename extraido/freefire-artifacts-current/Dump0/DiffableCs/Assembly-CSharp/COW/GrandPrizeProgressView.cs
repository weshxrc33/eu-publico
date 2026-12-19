// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GrandPrizeProgressView : MilestoneProgressView // TypeDefIndex: 14963
{

	// Fields
	public GameObject m_NormalGo; // 0x120
	public GameObject m_GrandPrizeGo; // 0x128
	public UILabel m_GrandPrizeNameText; // 0x130
	public Transform m_GrandPrizeStageLockEffectParent; // 0x138
	public UINetworkTextureExt m_GrandPrizeProgressTexture; // 0x140
	public UINetworkTextureExt m_GrandPrizeRedDotTexture; // 0x148
	public Transform m_GrandPrizeEffectParent; // 0x150
	public UINetworkTextureExt m_GrandPrizeRewardIconTexture; // 0x158
	public UINetworkTextureExt m_GrandPrizeShareIconTexture; // 0x160
	public UIButton m_GrandPrizeRewardBtn; // 0x168
	public UIButton m_GrandPrizeShareBtn; // 0x170
	public UINetworkTextureExt m_GrandPrizeStageBgTexture; // 0x178
	public UITable m_LockTable; // 0x180
	public GameObject m_StageLockStageGo; // 0x188
	public GameObject m_TimeLockStageGo; // 0x190
	public UILabel m_StageLockStageConditionText; // 0x198
	public UILabel m_TimeLockStageConditionText; // 0x1A0
	public UINetworkTexture m_ConditionBgTexture; // 0x1A8
	public AnimatedFillAmount m_ConditionBgFillAmount; // 0x1B0
	public AnimatedAlpha m_StageLockEffectAnimatedAlpha; // 0x1B8
	private GameObject m_StageLockEffectGo; // 0x1C0
	private GameObject m_UnlockEffect; // 0x1C8
	private UIModelBigEvent_Milestone.GrandPrizeProgressInfo.LockType m_LockType; // 0x1D0
	private string m_GrandPrizeProgressUrl; // 0x1D8
	protected Animation m_GrandPrizeAnimation; // 0x1E0

	// Methods

	// RVA: 0x17E51B0 Offset: 0x17E51B0 VA: 0x17E51B0 Slot: 6
	protected override void OnUIInit() { }

	// RVA: 0x17E5534 Offset: 0x17E5534 VA: 0x17E5534 Slot: 7
	protected override void OnUIDestroy() { }

	// RVA: 0x17E5744 Offset: 0x17E5744 VA: 0x17E5744 Slot: 8
	public override void SetData(UIModelBigEvent_Milestone.IProgressInfo info, uint useType, UIModelBigEvent_Milestone.IProgressAnimation anim) { }

	// RVA: 0x17E6524 Offset: 0x17E6524 VA: 0x17E6524 Slot: 9
	public override void PlayUnlockEffect(Action<uint> callback) { }

	// RVA: 0x17E6760 Offset: 0x17E6760 VA: 0x17E6760
	private void PlayUnlockEffectVFX(Action<uint> callback) { }

	// RVA: 0x17E6ED4 Offset: 0x17E6ED4 VA: 0x17E6ED4 Slot: 10
	protected override void SetStatus(UIModelBigEvent_Milestone.ProgressStatus status, MilestoneProgressView.ProgressStatusMode mode) { }

	// RVA: 0x17E7F94 Offset: 0x17E7F94 VA: 0x17E7F94 Slot: 13
	public override void SetProgress(uint progress, float duration, bool effect, Action<uint> callback) { }

	// RVA: 0x17E83E8 Offset: 0x17E83E8 VA: 0x17E83E8 Slot: 12
	protected override void PlayerRewardAndShareSwitchAnim() { }

	// RVA: 0x17E8924 Offset: 0x17E8924 VA: 0x17E8924
	private void Update() { }

	// RVA: 0x17E7670 Offset: 0x17E7670 VA: 0x17E7670
	private void SetGrandPrizeProgressStatus(bool bLock, UIModelBigEvent_Milestone.GrandPrizeProgressInfo.LockType lockType = 0) { }

	// RVA: 0x17E8EEC Offset: 0x17E8EEC VA: 0x17E8EEC Slot: 16
	protected override void SetShareActive(bool active) { }

	// RVA: 0x17E92BC Offset: 0x17E92BC VA: 0x17E92BC Slot: 17
	protected override void SetEffectActive(bool active) { }

	// RVA: 0x17E95D4 Offset: 0x17E95D4 VA: 0x17E95D4 Slot: 19
	protected override void SetRedDotActive(int count) { }

	// RVA: 0x17E7CF8 Offset: 0x17E7CF8 VA: 0x17E7CF8
	private void ConditionBgTextureAdapt() { }

	// RVA: 0x17E9794 Offset: 0x17E9794 VA: 0x17E9794
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x17E979C Offset: 0x17E979C VA: 0x17E979C
	private void <PlayerRewardAndShareSwitchAnim>b__32_0() { }

	// RVA: 0x17E9860 Offset: 0x17E9860 VA: 0x17E9860
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x17E9868 Offset: 0x17E9868 VA: 0x17E9868
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x17E9870 Offset: 0x17E9870 VA: 0x17E9870
	public void <>iFixBaseProxy_SetData(UIModelBigEvent_Milestone.IProgressInfo P0, uint P1, UIModelBigEvent_Milestone.IProgressAnimation P2) { }

	// RVA: 0x17E9878 Offset: 0x17E9878 VA: 0x17E9878
	public void <>iFixBaseProxy_PlayUnlockEffect(Action<uint> P0) { }

	// RVA: 0x17E9880 Offset: 0x17E9880 VA: 0x17E9880
	public void <>iFixBaseProxy_SetStatus(UIModelBigEvent_Milestone.ProgressStatus P0, MilestoneProgressView.ProgressStatusMode P1) { }

	// RVA: 0x17E9888 Offset: 0x17E9888 VA: 0x17E9888
	public void <>iFixBaseProxy_SetProgress(uint P0, float P1, bool P2, Action<uint> P3) { }

	// RVA: 0x17E9890 Offset: 0x17E9890 VA: 0x17E9890
	public void <>iFixBaseProxy_PlayerRewardAndShareSwitchAnim() { }

	// RVA: 0x17E9898 Offset: 0x17E9898 VA: 0x17E9898
	public void <>iFixBaseProxy_SetShareActive(bool P0) { }

	// RVA: 0x17E98A0 Offset: 0x17E98A0 VA: 0x17E98A0
	public void <>iFixBaseProxy_SetEffectActive(bool P0) { }

	// RVA: 0x17E98A8 Offset: 0x17E98A8 VA: 0x17E98A8
	public void <>iFixBaseProxy_SetRedDotActive(int P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 14960
{

	// Fields
	public GrandPrizeProgressView <>4__this; // 0x10
	public Action<uint> callback; // 0x18
	public float time; // 0x20
	public float duration; // 0x24

	// Methods

	// RVA: 0x17E6758 Offset: 0x17E6758 VA: 0x17E6758
	public void .ctor() { }

	// RVA: 0x17E98B0 Offset: 0x17E98B0 VA: 0x17E98B0
	internal void <PlayUnlockEffect>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 14961
{

	// Fields
	public GrandPrizeProgressView <>4__this; // 0x10
	public Action<uint> callback; // 0x18

	// Methods

	// RVA: 0x17E6B04 Offset: 0x17E6B04 VA: 0x17E6B04
	public void .ctor() { }

	// RVA: 0x17E9A8C Offset: 0x17E9A8C VA: 0x17E9A8C
	internal void <PlayUnlockEffectVFX>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass31_0 // TypeDefIndex: 14962
{

	// Fields
	public float duration; // 0x10
	public GrandPrizeProgressView <>4__this; // 0x18
	public Action<uint> callback; // 0x20
	public float time; // 0x28

	// Methods

	// RVA: 0x17E83E0 Offset: 0x17E83E0 VA: 0x17E83E0
	public void .ctor() { }

	// RVA: 0x17E9AE4 Offset: 0x17E9AE4 VA: 0x17E9AE4
	internal void <SetProgress>b__0() { }
}
