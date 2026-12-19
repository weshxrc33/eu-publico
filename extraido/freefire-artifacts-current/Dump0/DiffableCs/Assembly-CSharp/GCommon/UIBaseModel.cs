// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public abstract class UIBaseModel // TypeDefIndex: 39323
{

	// Fields
	public static bool ObserverCheck; // 0x0
	public static bool SceneChangeCalledInLoadAndRun; // 0x1
	public static bool SceneChangeRemoveUIObserver; // 0x2
	private List<IUIModelDataChangeObserver> m_Observers; // 0x10
	private int m_NotityCount; // 0x18

	// Methods

	// RVA: 0x72CBCC8 Offset: 0x72CBCC8 VA: 0x72CBCC8 Slot: 4
	public virtual void Init() { }

	// RVA: 0x72C5F34 Offset: 0x72C5F34 VA: 0x72C5F34
	public void RegisterDataChangedNotification(IUIModelDataChangeObserver observer) { }

	// RVA: 0x72C6350 Offset: 0x72C6350 VA: 0x72C6350
	public void UnRegisterDataChangedNotification(IUIModelDataChangeObserver observer) { }

	// RVA: 0x72CBCCC Offset: 0x72CBCCC VA: 0x72CBCCC Slot: 5
	public virtual void NotifyDataChanged(uint propID, object[] param) { }

	//  Slot: 6
	public abstract uint GetModelType();

	// RVA: 0x72CC120 Offset: 0x72CC120 VA: 0x72CC120 Slot: 7
	public virtual void LoginOffline() { }

	// RVA: 0x72CC124 Offset: 0x72CC124 VA: 0x72CC124 Slot: 8
	public virtual void Login(object[] data) { }

	// RVA: 0x72CC128 Offset: 0x72CC128 VA: 0x72CC128 Slot: 9
	public virtual void Logout(object[] data) { }

	// RVA: 0x72CC12C Offset: 0x72CC12C VA: 0x72CC12C Slot: 10
	public virtual void SceneChange(object[] data) { }

	// RVA: 0x72CC2AC Offset: 0x72CC2AC VA: 0x72CC2AC
	public void Cleanup() { }

	// RVA: 0x72CC2EC Offset: 0x72CC2EC VA: 0x72CC2EC Slot: 11
	protected virtual void OnCleanup() { }

	// RVA: 0x72CC2F0 Offset: 0x72CC2F0 VA: 0x72CC2F0 Slot: 12
	protected virtual void OnSceneChange(object[] data) { }

	// RVA: 0x72CC2F4 Offset: 0x72CC2F4 VA: 0x72CC2F4 Slot: 13
	public virtual void ClearCache() { }

	// RVA: 0x72CC2F8 Offset: 0x72CC2F8 VA: 0x72CC2F8
	public bool HasObserver(IUIModelDataChangeObserver observer) { }

	// RVA: 0x72CC380 Offset: 0x72CC380 VA: 0x72CC380
	protected void .ctor() { }
}
