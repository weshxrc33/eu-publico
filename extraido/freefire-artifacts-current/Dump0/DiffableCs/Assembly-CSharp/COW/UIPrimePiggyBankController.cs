// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPrimePiggyBankController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23039
{

	// Fields
	private UIPrimePiggyBankView m_View; // 0xB0
	private UIModelPrime m_ModelPrime; // 0xB8
	private readonly List<UIPrimePiggyBankProgressItemController> m_NodeItems; // 0xC0
	private bool m_PendingUnlockCheck; // 0xC8
	private HashSet<uint> m_PendingUnlockAnimNodeIds; // 0xD0
	private SkeletonAnimation m_WaggorSpine; // 0xD8
	private float m_WaggorReactionEndTime; // 0xE0
	private const string WAGGOR_ANIM_ENTRY = "PiggyBank_Penguin_Entry";
	private const string WAGGOR_ANIM_IDLE = "PiggyBank_Penguin_Idle";
	private const string WAGGOR_ANIM_HAPPY = "PiggyBank_Penguin_Happy";
	private const string WAGGOR_ANIM_CELEBRATE = "PiggyBank_Penguin_Celebrate";
	private const string WAGGOR_ANIM_TALK = "PiggyBank_Penguin_Talk";
	private const float CURRENT_PRIME_DIAMOND_FX_DURATION = 2;
	private Coroutine m_DiamondFxAnim; // 0xE8
	private const float LIGHT_GUANGZI_FX_DELAY = 0.3;
	private const float LIGHT_GUANGZI_FX_LEAD_TIME = 0.8;
	private const float LIGHT_GUANGZI_FX_TAIL_TIME = 0.4;
	private const float LIGHT_GUANGZI_FX_DURATION = 1.2;
	private GameObject m_LightGuangziFx; // 0xF0
	private Vector3 m_ClaimFlyFromPos; // 0xF8
	private bool m_HasClaimFlyFromPos; // 0x104
	private const float PROGRESS_GROW_DURATION = 6;
	private const float PROGRESS_GROW_START_DELAY = 0.5;
	private Coroutine m_ProgressAnim; // 0x108
	private uint m_ProgressAnimTarget; // 0x110
	private readonly List<float> m_NodeFillValues; // 0x118
	private const string JAR_POUR_CLIP_PREFIX = "UIFX_UIPrimePiggyBank_zhuanshi_";
	private const int JAR_OVERFLOW_CLIP_TIER = 6;
	private const float JAR_POUR_FALLBACK_SEC = 1;
	private Coroutine m_JarAnim; // 0x120
	private int m_JarAnimTargetTier; // 0x128
	private const float WAGGOR_TIPS_TRIGGER_HOLD = 13;
	private bool m_WaggorTipsRunning; // 0x12C
	private int m_WaggorTipsPos; // 0x130
	private float m_WaggorTipsTimer; // 0x134
	private Nullable<UIPrimePiggyBankController.WaggorTipReason> m_TriggerReason; // 0x138
	private float m_TriggerTimer; // 0x140
	private int m_TriggerStoredGained; // 0x144
	private PiggyBankNodeData m_TriggerClickedNode; // 0x148
	private readonly UIPrimePiggyBankController.WaggorTipReason[] WAGGOR_TIPS_REASONS; // 0x150

	// Methods

	// RVA: 0x3D89C88 Offset: 0x3D89C88 VA: 0x3D89C88
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D89D3C Offset: 0x3D89D3C VA: 0x3D89D3C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D8A1AC Offset: 0x3D8A1AC VA: 0x3D8A1AC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D8A304 Offset: 0x3D8A304 VA: 0x3D8A304
	private void Update() { }

	// RVA: 0x3D8A524 Offset: 0x3D8A524 VA: 0x3D8A524 Slot: 39
	public override void Show() { }

	// RVA: 0x3D8ABCC Offset: 0x3D8ABCC VA: 0x3D8ABCC Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3D8B0E8 Offset: 0x3D8B0E8 VA: 0x3D8B0E8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3D8A140 Offset: 0x3D8A140 VA: 0x3D8A140
	private void RefreshAll() { }

	// RVA: 0x3D8B174 Offset: 0x3D8B174 VA: 0x3D8B174
	private void RefreshVisual(bool afterClaim = false) { }

	// RVA: 0x3D8B4B4 Offset: 0x3D8B4B4 VA: 0x3D8B4B4
	private void RefreshJar(bool claim = false) { }

	// RVA: 0x3D8C258 Offset: 0x3D8C258 VA: 0x3D8C258
	private void SettleDiamondTier(int tier) { }

	// RVA: 0x3D8C2C4 Offset: 0x3D8C2C4 VA: 0x3D8C2C4
	private void SetDiamondStaticLayers(int tier) { }

	// RVA: 0x3D8A7F0 Offset: 0x3D8A7F0 VA: 0x3D8A7F0
	private void StopJarAnim() { }

	[IteratorStateMachine]
	// RVA: 0x3D8C190 Offset: 0x3D8C190 VA: 0x3D8C190
	private IEnumerator AnimateJarTier(int fromTier) { }

	// RVA: 0x3D8C42C Offset: 0x3D8C42C VA: 0x3D8C42C
	private string JarPourClipName(int tier) { }

	// RVA: 0x3D8C508 Offset: 0x3D8C508 VA: 0x3D8C508
	private float GetJarPourClipLength(string clipName) { }

	// RVA: 0x3D8BD10 Offset: 0x3D8BD10 VA: 0x3D8BD10
	private void BuildOrUpdateNodes(List<PiggyBankNodeData> nodes, List<Transform> posList) { }

	// RVA: 0x3D8C678 Offset: 0x3D8C678 VA: 0x3D8C678
	private bool ShouldPlayUnlockAnim(PiggyBankNodeData node) { }

	// RVA: 0x3D8AA38 Offset: 0x3D8AA38 VA: 0x3D8AA38
	private void ResetNodeTransientFx() { }

	// RVA: 0x3D8B688 Offset: 0x3D8B688 VA: 0x3D8B688
	private List<Transform> GetStepPositions(int nodeCount) { }

	// RVA: 0x3D8C8E4 Offset: 0x3D8C8E4 VA: 0x3D8C8E4
	public void OnClickReceiveNode(int nodeIndex, Vector3 fromPos) { }

	// RVA: 0x3D8AE30 Offset: 0x3D8AE30 VA: 0x3D8AE30
	private void OnClaimResult(int gained) { }

	// RVA: 0x3D8B00C Offset: 0x3D8B00C VA: 0x3D8B00C
	private void OnNodeUnlock() { }

	// RVA: 0x3D8B084 Offset: 0x3D8B084 VA: 0x3D8B084
	private void OnSpendChange() { }

	// RVA: 0x3D8A6DC Offset: 0x3D8A6DC VA: 0x3D8A6DC
	private void PlayEnterAnim() { }

	// RVA: 0x3D8CD90 Offset: 0x3D8CD90 VA: 0x3D8CD90
	private void PlayWaggorReaction(string anim) { }

	// RVA: 0x3D8D0D0 Offset: 0x3D8D0D0 VA: 0x3D8D0D0
	private void PlayWaggorTalk() { }

	// RVA: 0x3D8CA94 Offset: 0x3D8CA94 VA: 0x3D8CA94
	private void PlayClaimInjectAnim(int gainedPrimeDiamond) { }

	// RVA: 0x3D8D044 Offset: 0x3D8D044 VA: 0x3D8D044
	private void PlayFullCelebrate() { }

	// RVA: 0x3D8CC90 Offset: 0x3D8CC90 VA: 0x3D8CC90
	private void PlayCurrentPrimeDiamondFx() { }

	// RVA: 0x3D8A960 Offset: 0x3D8A960 VA: 0x3D8A960
	private void StopDiamondFx() { }

	[IteratorStateMachine]
	// RVA: 0x3D8D220 Offset: 0x3D8D220 VA: 0x3D8D220
	private IEnumerator ShowCurrentPrimeDiamondFx() { }

	// RVA: 0x3D8D2FC Offset: 0x3D8D2FC VA: 0x3D8D2FC
	private void PlayLightGuangziFx() { }

	// RVA: 0x3D8BB5C Offset: 0x3D8BB5C VA: 0x3D8BB5C
	private void UpdateProgressBar(uint curSpend) { }

	// RVA: 0x3D8A768 Offset: 0x3D8A768 VA: 0x3D8A768
	private void StopProgressAnim() { }

	[IteratorStateMachine]
	// RVA: 0x3D8D7C8 Offset: 0x3D8D7C8 VA: 0x3D8D7C8
	private IEnumerator AnimateProgress() { }

	// RVA: 0x3D8D590 Offset: 0x3D8D590 VA: 0x3D8D590
	private float SpendToFill(uint spend) { }

	// RVA: 0x3D8B7FC Offset: 0x3D8B7FC VA: 0x3D8B7FC
	private void RebuildNodeFillValues(List<Transform> posList, int nodeCount) { }

	// RVA: 0x3D8D8A4 Offset: 0x3D8D8A4 VA: 0x3D8D8A4
	private float LocalXInBarFrame(Transform barParent, Transform t) { }

	// RVA: 0x3D8DA0C Offset: 0x3D8DA0C VA: 0x3D8DA0C
	private int FirstNodeAbove(float fill) { }

	// RVA: 0x3D8DAFC Offset: 0x3D8DAFC VA: 0x3D8DAFC
	private void PlayProgressReachNodeFx(int nodeIndex) { }

	// RVA: 0x3D8DDB0 Offset: 0x3D8DDB0 VA: 0x3D8DDB0
	private WaggorTip BuildTip(UIPrimePiggyBankController.WaggorTipReason reason) { }

	// RVA: 0x3D8B3E0 Offset: 0x3D8B3E0 VA: 0x3D8B3E0
	private void StartWaggorTips() { }

	// RVA: 0x3D8A45C Offset: 0x3D8A45C VA: 0x3D8A45C
	private void ShowNextWaggorTips() { }

	// RVA: 0x3D8CF08 Offset: 0x3D8CF08 VA: 0x3D8CF08
	private void ShowTriggerTip(UIPrimePiggyBankController.WaggorTipReason reason) { }

	// RVA: 0x3D8E5C0 Offset: 0x3D8E5C0 VA: 0x3D8E5C0
	private void ApplyTip(WaggorTip tip) { }

	// RVA: 0x3D8E790 Offset: 0x3D8E790 VA: 0x3D8E790
	private void OnClickPrimeDiamondBtn() { }

	// RVA: 0x3D8E840 Offset: 0x3D8E840 VA: 0x3D8E840
	private void OnClickPrimeDiamondTipsMask() { }

	// RVA: 0x3D8E8F0 Offset: 0x3D8E8F0 VA: 0x3D8E8F0
	private void OnClickWaggorGoto() { }

	// RVA: 0x3D8EA5C Offset: 0x3D8EA5C VA: 0x3D8EA5C
	private PiggyBankNodeData FindNode(int index) { }

	// RVA: 0x3D8EB78 Offset: 0x3D8EB78 VA: 0x3D8EB78
	public void .ctor() { }

	// RVA: 0x3D8ECEC Offset: 0x3D8ECEC VA: 0x3D8ECEC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D8ECF4 Offset: 0x3D8ECF4 VA: 0x3D8ECF4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3D8ECFC Offset: 0x3D8ECFC VA: 0x3D8ECFC
	public void <>iFixBaseProxy_Show() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum WaggorTipReason // TypeDefIndex: 23035
{

	// Fields
	public int value__; // 0x0
	public const UIPrimePiggyBankController.WaggorTipReason Usage = 0;
	public const UIPrimePiggyBankController.WaggorTipReason HasClaimable = 1;
	public const UIPrimePiggyBankController.WaggorTipReason JarFull = 2;
	public const UIPrimePiggyBankController.WaggorTipReason LevelLocked = 3;
	public const UIPrimePiggyBankController.WaggorTipReason Stored = 4;
	public const UIPrimePiggyBankController.WaggorTipReason NewUnlock = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AnimateJarTier>d__54 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23036
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPrimePiggyBankController <>4__this; // 0x20
	public int fromTier; // 0x28
	private int <tier>5__2; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3D8C400 Offset: 0x3D8C400 VA: 0x3D8C400
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3D8ED04 Offset: 0x3D8ED04 VA: 0x3D8ED04 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3D8ED08 Offset: 0x3D8ED08 VA: 0x3D8ED08 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3D8F160 Offset: 0x3D8F160 VA: 0x3D8F160 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3D8F168 Offset: 0x3D8F168 VA: 0x3D8F168 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3D8F1A8 Offset: 0x3D8F1A8 VA: 0x3D8F1A8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AnimateProgress>d__76 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23037
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPrimePiggyBankController <>4__this; // 0x20
	private float <curFill>5__2; // 0x28
	private int <nextNode>5__3; // 0x2C
	private float <speed>5__4; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3D8D878 Offset: 0x3D8D878 VA: 0x3D8D878
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3D8F1B0 Offset: 0x3D8F1B0 VA: 0x3D8F1B0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3D8F1B4 Offset: 0x3D8F1B4 VA: 0x3D8F1B4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3D8F47C Offset: 0x3D8F47C VA: 0x3D8F47C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3D8F484 Offset: 0x3D8F484 VA: 0x3D8F484 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3D8F4C4 Offset: 0x3D8F4C4 VA: 0x3D8F4C4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowCurrentPrimeDiamondFx>d__72 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23038
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPrimePiggyBankController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3D8D2D0 Offset: 0x3D8D2D0 VA: 0x3D8D2D0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3D8F4CC Offset: 0x3D8F4CC VA: 0x3D8F4CC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3D8F4D0 Offset: 0x3D8F4D0 VA: 0x3D8F4D0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3D8F628 Offset: 0x3D8F628 VA: 0x3D8F628 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3D8F630 Offset: 0x3D8F630 VA: 0x3D8F630 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3D8F670 Offset: 0x3D8F670 VA: 0x3D8F670 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
