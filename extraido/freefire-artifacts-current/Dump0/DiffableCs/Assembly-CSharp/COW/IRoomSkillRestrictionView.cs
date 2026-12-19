// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IRoomSkillRestrictionView // TypeDefIndex: 25043
{

	// Methods

	//  Slot: 0
	public abstract void Render(RoomSkillRestriction restriction, IList<uint> visibleSkills, int totalCandidateCount, bool readOnly, bool isDirty, bool isSaving);

	//  Slot: 1
	public abstract void ShowSaveError(string message);
}
