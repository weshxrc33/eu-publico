// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RoomSkillRestrictionPresenter // TypeDefIndex: 25044
{

	// Fields
	private readonly RoomSkillRestrictionEditSession m_Session; // 0x10
	private readonly List<uint> m_AllCandidates; // 0x18
	private readonly List<uint> m_VisibleCandidates; // 0x20
	private IRoomSkillRestrictionView m_View; // 0x28
	private bool m_ReadOnly; // 0x30
	private bool m_IsSaving; // 0x31

	// Properties
	public bool IsSaving { get; }
	public RoomSkillRestrictionEditSession Session { get; }

	// Methods

	// RVA: 0x458B3B8 Offset: 0x458B3B8 VA: 0x458B3B8
	public bool get_IsSaving() { }

	// RVA: 0x458B418 Offset: 0x458B418 VA: 0x458B418
	public RoomSkillRestrictionEditSession get_Session() { }

	// RVA: 0x458B478 Offset: 0x458B478 VA: 0x458B478
	public void Initialize(IRoomSkillRestrictionView view, RoomSkillRestriction source, bool readOnly) { }

	// RVA: 0x458BC84 Offset: 0x458BC84 VA: 0x458BC84
	public void SetFilter(uint tag, Predicate<uint> searchMatcher) { }

	// RVA: 0x458C110 Offset: 0x458C110 VA: 0x458C110
	public void ToggleSkill(uint skillId) { }

	// RVA: 0x458C1B4 Offset: 0x458C1B4 VA: 0x458C1B4
	public void ToggleAll() { }

	// RVA: 0x458C240 Offset: 0x458C240 VA: 0x458C240
	public bool RequestClose(Action close) { }

	// RVA: 0x458C2E0 Offset: 0x458C2E0 VA: 0x458C2E0
	public bool TryBeginSave(out RoomSkillRestriction restriction) { }

	// RVA: 0x458C414 Offset: 0x458C414 VA: 0x458C414
	public void CompleteSave(bool succeeded, string errorMessage) { }

	// RVA: 0x458C584 Offset: 0x458C584 VA: 0x458C584
	public void SetReadOnly(RoomSkillRestriction source) { }

	// RVA: 0x458BA94 Offset: 0x458BA94 VA: 0x458BA94
	private void Render() { }

	// RVA: 0x458C6B0 Offset: 0x458C6B0 VA: 0x458C6B0
	public void .ctor() { }
}
