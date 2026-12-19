// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CycleProgressView : MilestoneProgressView // TypeDefIndex: 14959
{

	// Fields
	public UINetworkTextureExt mCycleRedDotTexture; // 0x120
	public UILabel mCycleRedDotLabel; // 0x128
	private GameObject m_UnlockEffect; // 0x130

	// Methods

	// RVA: 0x17E1428 Offset: 0x17E1428 VA: 0x17E1428 Slot: 8
	public override void SetData(UIModelBigEvent_Milestone.IProgressInfo info, uint useType, UIModelBigEvent_Milestone.IProgressAnimation anim) { }

	// RVA: 0x17E2028 Offset: 0x17E2028 VA: 0x17E2028 Slot: 9
	public override void PlayUnlockEffect(Action<uint> callback) { }

	// RVA: 0x17E27D4 Offset: 0x17E27D4 VA: 0x17E27D4 Slot: 11
	public override void OnReceiveStageReward(ExchangeChangeData rewards, Action closeAction) { }

	// RVA: 0x17E2A14 Offset: 0x17E2A14 VA: 0x17E2A14 Slot: 10
	protected override void SetStatus(UIModelBigEvent_Milestone.ProgressStatus status, MilestoneProgressView.ProgressStatusMode mode) { }

	// RVA: 0x17E2DFC Offset: 0x17E2DFC VA: 0x17E2DFC Slot: 13
	public override void SetProgress(uint progress, float duration, bool effect, Action<uint> callback) { }

	// RVA: 0x17E332C Offset: 0x17E332C VA: 0x17E332C
	private void PlayProgress(uint progress, float duration, Action<uint> callback) { }

	// RVA: 0x17E38C4 Offset: 0x17E38C4 VA: 0x17E38C4 Slot: 19
	protected override void SetRedDotActive(int count) { }

	// RVA: 0x17E3B28 Offset: 0x17E3B28 VA: 0x17E3B28 Slot: 14
	protected override void OnClickRewardBtn() { }

	// RVA: 0x17E4850 Offset: 0x17E4850 VA: 0x17E4850
	public void .ctor() { }

	// RVA: 0x17E4858 Offset: 0x17E4858 VA: 0x17E4858
	public void <>iFixBaseProxy_SetData(UIModelBigEvent_Milestone.IProgressInfo P0, uint P1, UIModelBigEvent_Milestone.IProgressAnimation P2) { }

	// RVA: 0x17E4860 Offset: 0x17E4860 VA: 0x17E4860
	public void <>iFixBaseProxy_PlayUnlockEffect(Action<uint> P0) { }

	// RVA: 0x17E4868 Offset: 0x17E4868 VA: 0x17E4868
	public void <>iFixBaseProxy_OnReceiveStageReward(ExchangeChangeData P0, Action P1) { }

	// RVA: 0x17E4870 Offset: 0x17E4870 VA: 0x17E4870
	public void <>iFixBaseProxy_SetStatus(UIModelBigEvent_Milestone.ProgressStatus P0, MilestoneProgressView.ProgressStatusMode P1) { }

	// RVA: 0x17E4878 Offset: 0x17E4878 VA: 0x17E4878
	public void <>iFixBaseProxy_SetProgress(uint P0, float P1, bool P2, Action<uint> P3) { }

	// RVA: 0x17E4880 Offset: 0x17E4880 VA: 0x17E4880
	public void <>iFixBaseProxy_SetRedDotActive(int P0) { }

	// RVA: 0x17E4888 Offset: 0x17E4888 VA: 0x17E4888
	public void <>iFixBaseProxy_OnClickRewardBtn() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14954
{

	// Fields
	public static readonly CycleProgressView.<>c <>9; // 0x0
	public static Converter<AwardDesc, BaseItemInfo> <>9__10_0; // 0x8

	// Methods

	// RVA: 0x17E4890 Offset: 0x17E4890 VA: 0x17E4890
	private static void .cctor() { }

	// RVA: 0x17E48F4 Offset: 0x17E48F4 VA: 0x17E48F4
	public void .ctor() { }

	// RVA: 0x17E48FC Offset: 0x17E48FC VA: 0x17E48FC
	internal BaseItemInfo <OnClickRewardBtn>b__10_0(AwardDesc item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass4_0 // TypeDefIndex: 14955
{

	// Fields
	public CycleProgressView <>4__this; // 0x10
	public Action<uint> callback; // 0x18

	// Methods

	// RVA: 0x17E2404 Offset: 0x17E2404 VA: 0x17E2404
	public void .ctor() { }

	// RVA: 0x17E4984 Offset: 0x17E4984 VA: 0x17E4984
	internal void <PlayUnlockEffect>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 14956
{

	// Fields
	public Action closeAction; // 0x10
	public CycleProgressView <>4__this; // 0x18

	// Methods

	// RVA: 0x17E2A0C Offset: 0x17E2A0C VA: 0x17E2A0C
	public void .ctor() { }

	// RVA: 0x17E4A70 Offset: 0x17E4A70 VA: 0x17E4A70
	internal void <OnReceiveStageReward>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass7_0 // TypeDefIndex: 14957
{

	// Fields
	public CycleProgressView <>4__this; // 0x10
	public uint progress; // 0x18
	public float duration; // 0x1C
	public Action<uint> callback; // 0x20

	// Methods

	// RVA: 0x17E3324 Offset: 0x17E3324 VA: 0x17E3324
	public void .ctor() { }

	// RVA: 0x17E4B68 Offset: 0x17E4B68 VA: 0x17E4B68
	internal void <SetProgress>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 14958
{

	// Fields
	public float duration; // 0x10
	public CycleProgressView <>4__this; // 0x18
	public Action<uint> callback; // 0x20
	public float time; // 0x28

	// Methods

	// RVA: 0x17E38BC Offset: 0x17E38BC VA: 0x17E38BC
	public void .ctor() { }

	// RVA: 0x17E4B94 Offset: 0x17E4B94 VA: 0x17E4B94
	internal void <PlayProgress>b__0() { }
}
