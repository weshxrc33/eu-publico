// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWeaponSkinNewbieRecommendWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 23872
{

	// Fields
	private UIWeaponSkinNewbieRecommendWndView m_View; // 0xF0
	private List<NewbieWeaponRecommendData> m_NewbieRecommendWeaponTypes; // 0xF8
	private List<NewbieWeaponRecommendData> m_OtherWeaponTypeShow; // 0x100
	private Dictionary<uint, UIWeaponSkinNewbieRecommendWeaponTypeItemController> m_ShowTypeToWeaponTypeItem; // 0x108
	private List<UIWeaponSkinNewbieRecommendWeaponTypeItemController> m_AllTypesCtrls; // 0x110
	private UIModelUser m_ModelUser; // 0x118
	private UIModelWeaponProficiency m_ModelWeaponProficiency; // 0x120
	private Coroutine m_InitCor; // 0x128
	private bool m_hasInit; // 0x130
	private ulong m_StartShowTime; // 0x138

	// Methods

	// RVA: 0x4173624 Offset: 0x4173624 VA: 0x4173624
	public static ResourceID GetResourceID() { }

	// RVA: 0x41736D0 Offset: 0x41736D0 VA: 0x41736D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4173B48 Offset: 0x4173B48 VA: 0x4173B48
	private void Init() { }

	// RVA: 0x4173D10 Offset: 0x4173D10 VA: 0x4173D10
	private void OnCenterChange(GameObject centeredobject) { }

	[IteratorStateMachine]
	// RVA: 0x4173FE4 Offset: 0x4173FE4 VA: 0x4173FE4
	private IEnumerator InitData() { }

	// RVA: 0x41740C0 Offset: 0x41740C0 VA: 0x41740C0
	private void RefreshNewbieRecommendPage() { }

	// RVA: 0x4174400 Offset: 0x4174400 VA: 0x4174400
	private void RefreshWeaponTypesPage() { }

	// RVA: 0x4174634 Offset: 0x4174634 VA: 0x4174634
	private void CheckGuide() { }

	// RVA: 0x41749A0 Offset: 0x41749A0 VA: 0x41749A0
	private void OnToWeaponTypesBtnClick() { }

	// RVA: 0x4174A14 Offset: 0x4174A14 VA: 0x4174A14
	private void OnToNewbieRecommendTypesBtnClick() { }

	// RVA: 0x4174A88 Offset: 0x4174A88 VA: 0x4174A88
	private void OnCloseBtnClick() { }

	// RVA: 0x4174B54 Offset: 0x4174B54 VA: 0x4174B54
	private void CloseWhenClickRecommendWeapon(uint param) { }

	// RVA: 0x4174BC0 Offset: 0x4174BC0 VA: 0x4174BC0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4174D6C Offset: 0x4174D6C VA: 0x4174D6C Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4174E58 Offset: 0x4174E58 VA: 0x4174E58 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4174EE4 Offset: 0x4174EE4 VA: 0x4174EE4
	public void .ctor() { }

	// RVA: 0x4174FC4 Offset: 0x4174FC4 VA: 0x4174FC4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4174FCC Offset: 0x4174FCC VA: 0x4174FCC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InitData>d__14 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23871
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIWeaponSkinNewbieRecommendWndController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4174094 Offset: 0x4174094 VA: 0x4174094
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4174FD4 Offset: 0x4174FD4 VA: 0x4174FD4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4174FD8 Offset: 0x4174FD8 VA: 0x4174FD8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4175170 Offset: 0x4175170 VA: 0x4175170 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4175178 Offset: 0x4175178 VA: 0x4175178 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x41751B8 Offset: 0x41751B8 VA: 0x41751B8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
