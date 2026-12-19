// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class BRTutorialTaskConfig // TypeDefIndex: 25460
{

	// Fields
	public const uint InvalidPhaseId = 0;
	public const uint InvalidTaskId = 0;
	private static readonly bool UseTemporaryHardcodedConfigData; // 0x0
	private readonly IReadOnlyList<uint> m_EmptyTasks; // 0x10
	private readonly Dictionary<uint, List<uint>> m_PhaseTasks; // 0x18
	private readonly Dictionary<int, uint> m_TaskByTrigger; // 0x20
	private readonly Dictionary<uint, uint> m_TaskAgentLinks; // 0x28
	private readonly Dictionary<uint, string> m_PhaseTitles; // 0x30
	private readonly Dictionary<uint, string> m_TaskDescriptions; // 0x38
	private readonly List<uint> m_OrderedPhases; // 0x40
	private bool m_CacheInitialized; // 0x48

	// Methods

	// RVA: 0x46E50F8 Offset: 0x46E50F8 VA: 0x46E50F8
	public void Init() { }

	// RVA: 0x46E5280 Offset: 0x46E5280 VA: 0x46E5280
	public void Cleanup() { }

	// RVA: 0x46E530C Offset: 0x46E530C VA: 0x46E530C
	public IReadOnlyList<uint> GetTasks(uint phaseId) { }

	// RVA: 0x46E5B1C Offset: 0x46E5B1C VA: 0x46E5B1C
	public bool TryGetFirstPhase(out uint phaseId) { }

	// RVA: 0x46E5C00 Offset: 0x46E5C00 VA: 0x46E5C00
	public bool TryGetNextPhase(uint currentPhaseId, out uint nextPhaseId) { }

	// RVA: 0x46E5D1C Offset: 0x46E5D1C VA: 0x46E5D1C
	public bool TryGetPostLandingPhase(out uint phaseId) { }

	// RVA: 0x46E5DC8 Offset: 0x46E5DC8 VA: 0x46E5DC8
	public bool IsFirstPhase(uint phaseId) { }

	// RVA: 0x46E5E50 Offset: 0x46E5E50 VA: 0x46E5E50
	public bool IsTaskInFirstPhase(uint taskId) { }

	// RVA: 0x46E60C0 Offset: 0x46E60C0 VA: 0x46E60C0
	public string GetPhaseTitle(uint phaseId) { }

	// RVA: 0x46E61C4 Offset: 0x46E61C4 VA: 0x46E61C4
	public string GetTaskDescription(uint taskId) { }

	// RVA: 0x46E62C8 Offset: 0x46E62C8 VA: 0x46E62C8
	public bool TryMatchTrigger(EBRTutorialTaskTriggerType triggerType, out uint taskId) { }

	// RVA: 0x46E637C Offset: 0x46E637C VA: 0x46E637C
	public bool TryMatchMapMarkTask(uint markType, out uint taskId) { }

	// RVA: 0x46E6464 Offset: 0x46E6464 VA: 0x46E6464
	public bool TryGetAgentLink(uint taskId, out uint agentLink) { }

	// RVA: 0x46E5EDC Offset: 0x46E5EDC VA: 0x46E5EDC
	private bool IsTaskInPhase(uint phaseId, uint taskId) { }

	// RVA: 0x46E6534 Offset: 0x46E6534 VA: 0x46E6534
	private void TestInitConfigData() { }

	// RVA: 0x46E6E08 Offset: 0x46E6E08 VA: 0x46E6E08
	private int AddTestPhaseConfig(uint phaseId, string title, uint[] taskIds) { }

	// RVA: 0x46E6B60 Offset: 0x46E6B60 VA: 0x46E6B60
	private bool AddTestTaskConfig(uint taskId, string description, EBRTutorialTaskTriggerType triggerType) { }

	// RVA: 0x46E53EC Offset: 0x46E53EC VA: 0x46E53EC
	private void EnsureInitialized() { }

	// RVA: 0x46E521C Offset: 0x46E521C VA: 0x46E521C
	private void ClearCache() { }

	// RVA: 0x46E6A38 Offset: 0x46E6A38 VA: 0x46E6A38
	private void ClearCacheData() { }

	// RVA: 0x46E71CC Offset: 0x46E71CC VA: 0x46E71CC
	public void .ctor() { }
}
