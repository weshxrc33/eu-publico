// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchCourseController : UIBaseController // TypeDefIndex: 16342
{

	// Fields
	protected UICupMatchCourseView m_View; // 0xB0
	protected int m_CupMatchKey; // 0xB8
	protected UIModelCupMatch m_ModelCupMatch; // 0xC0
	private List<Transform> m_CourseTrans; // 0xC8
	protected List<CupMatchCourseItem> m_CourseItems; // 0xD0
	protected List<GameObject> m_LineEffects; // 0xD8
	private Dictionary<int, List<int>> m_RoundColumnIndexDict; // 0xE0

	// Methods

	// RVA: 0x1D4D88C Offset: 0x1D4D88C VA: 0x1D4D88C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D4D930 Offset: 0x1D4D930 VA: 0x1D4D930 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D4DD44 Offset: 0x1D4DD44 VA: 0x1D4DD44
	private void InitDict() { }

	// RVA: 0x1D4E520 Offset: 0x1D4E520 VA: 0x1D4E520
	private void InitCourseTrans() { }

	// RVA: 0x1D4ECAC Offset: 0x1D4ECAC VA: 0x1D4ECAC
	private void CreateCourseItem() { }

	// RVA: 0x1D4F154 Offset: 0x1D4F154 VA: 0x1D4F154 Slot: 56
	public virtual void SetData(int cupMatchKey) { }

	// RVA: 0x1D4FA14 Offset: 0x1D4FA14 VA: 0x1D4FA14
	public void PlayAnim() { }

	// RVA: 0x1D4F1C0 Offset: 0x1D4F1C0 VA: 0x1D4F1C0
	public void RefreshCourse() { }

	// RVA: 0x1D4FEA8 Offset: 0x1D4FEA8 VA: 0x1D4FEA8
	private void ShowLineEffect() { }

	// RVA: 0x1D4FBD0 Offset: 0x1D4FBD0 VA: 0x1D4FBD0
	private void ShowNextCourseInfo() { }

	// RVA: 0x1D50020 Offset: 0x1D50020 VA: 0x1D50020
	protected bool NeedShowNextCourseInfo() { }

	// RVA: 0x1D500EC Offset: 0x1D500EC VA: 0x1D500EC
	protected List<int> GetNextCourseIndexList() { }

	// RVA: 0x1D5037C Offset: 0x1D5037C VA: 0x1D5037C Slot: 57
	protected virtual void OnRefreshCouse() { }

	// RVA: 0x1D5030C Offset: 0x1D5030C VA: 0x1D5030C
	protected bool IsSelfCouseIndex(int index) { }

	// RVA: 0x1D4F8A4 Offset: 0x1D4F8A4 VA: 0x1D4F8A4
	private void RefreshCupMatchIcon() { }

	// RVA: 0x1D4FAA8 Offset: 0x1D4FAA8 VA: 0x1D4FAA8
	private bool IsRoundColumnItem(int round, int index) { }

	// RVA: 0x1D503D0 Offset: 0x1D503D0 VA: 0x1D503D0
	public void .ctor() { }

	// RVA: 0x1D5057C Offset: 0x1D5057C VA: 0x1D5057C
	public void <>iFixBaseProxy_OnUIInit() { }
}
