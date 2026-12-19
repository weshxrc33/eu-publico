// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UIModelManager : SingletonModule<UIModelManager> // TypeDefIndex: 39389
{

	// Fields
	private Dictionary<Type, UIBaseModel> m_UIModels; // 0x18
	private List<UIBaseModel> m_ModelLists; // 0x20

	// Methods

	// RVA: -1 Offset: -1
	public T GetModel<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E022C Offset: 0x79E022C VA: 0x79E022C
	|-UIModelManager.GetModel<object>
	*/

	// RVA: 0x72EE9BC Offset: 0x72EE9BC VA: 0x72EE9BC
	public UIBaseModel GetModel(Type modelType) { }

	// RVA: 0x72EEB54 Offset: 0x72EEB54 VA: 0x72EEB54
	public bool HasModel(Type modelType) { }

	// RVA: 0x72EEBC4 Offset: 0x72EEBC4 VA: 0x72EEBC4
	public List<Type> GetObservedModelType(IUIModelDataChangeObserver observer) { }

	// RVA: 0x72EF0F0 Offset: 0x72EF0F0 VA: 0x72EF0F0 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x72EF0F4 Offset: 0x72EF0F4 VA: 0x72EF0F4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x72EF430 Offset: 0x72EF430 VA: 0x72EF430
	public void ClearCache() { }

	// RVA: 0x72EF744 Offset: 0x72EF744 VA: 0x72EF744
	public void LoginOffline() { }

	// RVA: 0x72EFA4C Offset: 0x72EFA4C VA: 0x72EFA4C
	public void UserLogin(object[] data) { }

	// RVA: 0x72EFD68 Offset: 0x72EFD68 VA: 0x72EFD68
	public void UserLogout(object[] data) { }

	// RVA: 0x72F0084 Offset: 0x72F0084 VA: 0x72F0084
	public void SceneChange(object[] data) { }

	// RVA: 0x72EEFCC Offset: 0x72EEFCC VA: 0x72EEFCC
	private IEnumerable<UIBaseModel> GetModels() { }

	// RVA: 0x72F03A0 Offset: 0x72F03A0 VA: 0x72F03A0
	public void .ctor() { }
}
