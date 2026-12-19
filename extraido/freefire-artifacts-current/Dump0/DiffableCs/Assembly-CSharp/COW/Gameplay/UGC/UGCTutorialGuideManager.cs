// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCTutorialGuideManager // TypeDefIndex: 33232
{

	// Fields
	private const string DEFAULT_SPEAKER_LOC_KEY = "TXT_CHARACTER_RUNNER_NAME";
	private UIHudUGCTutorialDialogueController m_DialogueController; // 0x10
	private List<UGCTutorialDialogueData> m_CurrentDialogues; // 0x18
	private int m_CurrentDialogueIndex; // 0x20
	private Action m_OnAllDialoguesComplete; // 0x28
	private bool m_IsPlayingDialogues; // 0x30
	private List<UGCTutorialGuideBase> m_BlockingGuides; // 0x38
	private int m_BlockingGuideIndex; // 0x40
	private Action m_OnAllBlockingGuidesComplete; // 0x48
	private List<UGCTutorialGuideBase> m_ActiveGuides; // 0x50
	private UGCTutorialMaskData m_CurrentMaskData; // 0x58
	private UIHudUGCTutorialMaskController m_MaskController; // 0x60
	private UIHudUGCTutorialTaskHintController m_TaskHintController; // 0x68
	[CompilerGenerated]
	private Action OnDialogueSequenceStart; // 0x70
	[CompilerGenerated]
	private Action OnDialogueSequenceEnd; // 0x78

	// Properties
	public bool IsPlayingDialogues { get; }
	public bool HasActiveGuides { get; }

	// Methods

	// RVA: 0x58CDC14 Offset: 0x58CDC14 VA: 0x58CDC14
	public bool get_IsPlayingDialogues() { }

	// RVA: 0x58CDC74 Offset: 0x58CDC74 VA: 0x58CDC74
	public bool get_HasActiveGuides() { }

	[CompilerGenerated]
	// RVA: 0x58C8A0C Offset: 0x58C8A0C VA: 0x58C8A0C
	public void add_OnDialogueSequenceStart(Action value) { }

	[CompilerGenerated]
	// RVA: 0x58C9988 Offset: 0x58C9988 VA: 0x58C9988
	public void remove_OnDialogueSequenceStart(Action value) { }

	[CompilerGenerated]
	// RVA: 0x58C8AB0 Offset: 0x58C8AB0 VA: 0x58C8AB0
	public void add_OnDialogueSequenceEnd(Action value) { }

	[CompilerGenerated]
	// RVA: 0x58C9A2C Offset: 0x58C9A2C VA: 0x58C9A2C
	public void remove_OnDialogueSequenceEnd(Action value) { }

	// RVA: 0x58C8820 Offset: 0x58C8820 VA: 0x58C8820
	public void Init() { }

	// RVA: 0x58C9AD0 Offset: 0x58C9AD0 VA: 0x58C9AD0
	public void Dispose() { }

	// RVA: 0x58CA208 Offset: 0x58CA208 VA: 0x58CA208
	public void ExecuteGuides(List<UGCTutorialDialogueData> dialogues, List<UGCTutorialGuideData> guides, UGCTutorialMaskData mask, Action onAllBlockingComplete) { }

	// RVA: 0x58CEAC4 Offset: 0x58CEAC4 VA: 0x58CEAC4
	private void PrepareGuides(List<UGCTutorialGuideData> guidesData) { }

	// RVA: 0x58CF0B8 Offset: 0x58CF0B8 VA: 0x58CF0B8
	private void OnLegacyDialoguesComplete() { }

	// RVA: 0x58CF118 Offset: 0x58CF118 VA: 0x58CF118
	private void ExecuteNextBlockingGuide() { }

	// RVA: 0x58CF6AC Offset: 0x58CF6AC VA: 0x58CF6AC
	private void OnAllBlockingGuidesFinished() { }

	// RVA: 0x58CB9D8 Offset: 0x58CB9D8 VA: 0x58CB9D8
	public void ShowActiveGuides() { }

	// RVA: 0x58D012C Offset: 0x58D012C VA: 0x58D012C
	public void ReshowActiveGuides() { }

	// RVA: 0x58CB37C Offset: 0x58CB37C VA: 0x58CB37C
	public void HideAllActiveGuides() { }

	// RVA: 0x58CE280 Offset: 0x58CE280 VA: 0x58CE280
	private void DisposeBlockingGuides() { }

	// RVA: 0x58CF7C4 Offset: 0x58CF7C4 VA: 0x58CF7C4
	private void ShowActiveMask() { }

	// RVA: 0x58CE8C4 Offset: 0x58CE8C4 VA: 0x58CE8C4
	private void HideActiveMask() { }

	// RVA: 0x58CFEB8 Offset: 0x58CFEB8 VA: 0x58CFEB8
	private void LiftCommonGuideAboveActiveMask(UGCTutorialGuideBase guide) { }

	// RVA: 0x58CEE28 Offset: 0x58CEE28 VA: 0x58CEE28
	public void PlayDialogueSequence(List<UGCTutorialDialogueData> dialogues, Action onComplete) { }

	// RVA: 0x58CE09C Offset: 0x58CE09C VA: 0x58CE09C
	public void HideDialogue() { }

	// RVA: 0x58D055C Offset: 0x58D055C VA: 0x58D055C
	private void EnsureDialogueController() { }

	// RVA: 0x58CE4C4 Offset: 0x58CE4C4 VA: 0x58CE4C4
	private void CloseDialogueController() { }

	// RVA: 0x58CDD14 Offset: 0x58CDD14 VA: 0x58CDD14
	private void EnsureTaskHintController() { }

	// RVA: 0x58CE6C4 Offset: 0x58CE6C4 VA: 0x58CE6C4
	private void CloseTaskHintController() { }

	// RVA: 0x58D0D58 Offset: 0x58D0D58 VA: 0x58D0D58
	private UIBaseController OpenTutorialUI(Type controllerType) { }

	// RVA: 0x58D08E4 Offset: 0x58D08E4 VA: 0x58D08E4
	private void ShowCurrentDialogue() { }

	// RVA: 0x58D1248 Offset: 0x58D1248 VA: 0x58D1248
	private void OnSingleDialogueComplete() { }

	// RVA: 0x58D0FCC Offset: 0x58D0FCC VA: 0x58D0FCC
	private void OnAllDialoguesFinished() { }

	// RVA: 0x58C8818 Offset: 0x58C8818 VA: 0x58C8818
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x58D12F8 Offset: 0x58D12F8 VA: 0x58D12F8
	private void <ExecuteNextBlockingGuide>b__28_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 33231
{

	// Fields
	public UGCTutorialGuide_Dialogue dialogueGuide; // 0x10
	public UGCTutorialGuideManager <>4__this; // 0x18

	// Methods

	// RVA: 0x58D1308 Offset: 0x58D1308 VA: 0x58D1308
	public void .ctor() { }

	// RVA: 0x58D1310 Offset: 0x58D1310 VA: 0x58D1310
	internal void <ExecuteNextBlockingGuide>b__1() { }
}
