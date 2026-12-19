// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudUGCTutorialRestrictionBaseController : UIBaseController // TypeDefIndex: 18832
{

	// Fields
	private const uint RESTRICTION_VIS_NORMAL = 1;
	private const uint RESTRICTION_VIS_TUTORIAL = 2;
	private Dictionary<string, List<UIHudUGCTutorialRestrictionBaseController.TutorialRestrictionEntry>> m_RestrictionEntries; // 0xB0

	// Methods

	// RVA: 0x290E3D4 Offset: 0x290E3D4 VA: 0x290E3D4
	protected void InitRestrictionSystem() { }

	[IDTag(5)]
	// RVA: 0x290E4FC Offset: 0x290E4FC VA: 0x290E4FC
	protected void RegisterRestrictionEntry(string type, GameObject go) { }

	// RVA: 0x290EAF0 Offset: 0x290EAF0 VA: 0x290EAF0
	protected void RegisterRestrictionController(string type, uint visibilityFlag = 268435456) { }

	[IDTag(2)]
	// RVA: 0x290ED3C Offset: 0x290ED3C VA: 0x290ED3C
	protected void RegisterRestrictionEntry(string type, UIButton btn) { }

	[IDTag(1)]
	// RVA: 0x290EF70 Offset: 0x290EF70 VA: 0x290EF70
	protected void RegisterRestrictionEntry(string type, UIButton btn, bool keepCurrentVisible) { }

	[IDTag(4)]
	// RVA: 0x290F0CC Offset: 0x290F0CC VA: 0x290F0CC
	protected void RegisterRestrictionEntry(string type, UIScrollView sv) { }

	[IDTag(3)]
	// RVA: 0x290F294 Offset: 0x290F294 VA: 0x290F294
	protected void RegisterRestrictionEntry(string type, UIInput input) { }

	// RVA: 0x290F45C Offset: 0x290F45C VA: 0x290F45C
	protected void ClearRestrictionEntries(string type) { }

	[IDTag(0)]
	// RVA: 0x290E8A8 Offset: 0x290E8A8 VA: 0x290E8A8
	private void RegisterRestrictionEntry(string type, UIHudUGCTutorialRestrictionBaseController.TutorialRestrictionEntry entry) { }

	// RVA: 0x290F514 Offset: 0x290F514 VA: 0x290F514
	protected void SetRestrictionNormalVisible(string type, bool visible) { }

	// RVA: 0x290F66C Offset: 0x290F66C VA: 0x290F66C
	private void ApplyRestrictionEntry(UIHudUGCTutorialRestrictionBaseController.TutorialRestrictionEntry entry) { }

	// RVA: 0x290F9C8 Offset: 0x290F9C8 VA: 0x290F9C8 Slot: 56
	protected virtual UGCTutorialRestrictionManager GetRestrictionManager() { }

	// RVA: 0x290FADC Offset: 0x290FADC VA: 0x290FADC
	private void OnTutorialRestrictionChanged() { }

	// RVA: 0x290FB3C Offset: 0x290FB3C VA: 0x290FB3C
	protected void ApplyTutorialRestrictions() { }

	// RVA: 0x290FECC Offset: 0x290FECC VA: 0x290FECC Slot: 57
	protected virtual void OnAfterTutorialRestrictionApplied() { }

	// RVA: 0x290FF28 Offset: 0x290FF28 VA: 0x290FF28
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class TutorialRestrictionEntry // TypeDefIndex: 18831
{

	// Fields
	public GameObject target; // 0x10
	public UIBaseController controller; // 0x18
	public uint controllerVisibilityFlag; // 0x20
	public UIButton button; // 0x28
	public UIToggleButton toggleButton; // 0x30
	public UIScrollView scrollView; // 0x38
	public UIInput input; // 0x40
	public BitArrayBoolean visibleFlag; // 0x48
	public bool enabled; // 0x50

	// Methods

	// RVA: 0x290E5BC Offset: 0x290E5BC VA: 0x290E5BC
	public void .ctor(GameObject go) { }

	// RVA: 0x290EBB4 Offset: 0x290EBB4 VA: 0x290EBB4
	public void .ctor(UIBaseController ctrl, uint visibilityFlag) { }

	// RVA: 0x290EDFC Offset: 0x290EDFC VA: 0x290EDFC
	public void .ctor(UIButton btn) { }

	// RVA: 0x290F18C Offset: 0x290F18C VA: 0x290F18C
	public void .ctor(UIScrollView sv) { }

	// RVA: 0x290F354 Offset: 0x290F354 VA: 0x290F354
	public void .ctor(UIInput uiInput) { }
}
