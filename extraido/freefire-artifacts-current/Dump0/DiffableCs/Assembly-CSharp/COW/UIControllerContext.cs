// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIControllerContext : IUIModelDataChangeObserver // TypeDefIndex: 32141
{

	// Fields
	private List<NotifyBase> m_ListNotify; // 0x10
	private Action m_ProtoRequest; // 0x18
	private bool m_NotifyAfterOnNavigationShowed; // 0x20
	private uint m_ObserveFlag; // 0x24
	private List<Type> m_ListInterestedModel; // 0x28
	private Queue<uint> m_UEventData; // 0x30
	private List<EventNotify> m_ListInterestedEvent; // 0x38
	private List<UIControllerContext.EventListenerBase> m_ListEventListener; // 0x40
	private List<CustomEventListener> m_ListCustomListener; // 0x48

	// Methods

	// RVA: 0x5529744 Offset: 0x5529744 VA: 0x5529744
	public void .ctor(List<Type> models, Action protoRequest, bool notifyAfterOnNavigationShowed = false) { }

	// RVA: 0x55298BC Offset: 0x55298BC VA: 0x55298BC
	public void .ctor(List<Type> models, List<EventNotify> events) { }

	// RVA: 0x5529A28 Offset: 0x5529A28 VA: 0x5529A28
	public void StartAndListenModelNotify() { }

	// RVA: 0x5529D24 Offset: 0x5529D24 VA: 0x5529D24
	public void Listen() { }

	// RVA: 0x552A4CC Offset: 0x552A4CC VA: 0x552A4CC
	public void Destroy() { }

	// RVA: 0x552AD70 Offset: 0x552AD70 VA: 0x552AD70
	public void CheckRegister(UIBaseController controller) { }

	// RVA: 0x552ADCC Offset: 0x552ADCC VA: 0x552ADCC
	public void Notify(UIBaseController baseController, bool needUnregisterAll = false) { }

	// RVA: 0x552B60C Offset: 0x552B60C VA: 0x552B60C
	public bool NotifyAfterOnNavigationShowed() { }

	// RVA: 0x5529B58 Offset: 0x5529B58 VA: 0x5529B58
	private void ListenModel() { }

	// RVA: 0x552B66C Offset: 0x552B66C VA: 0x552B66C
	private void CheckRegisterModel(UIBaseController controller) { }

	// RVA: 0x552B064 Offset: 0x552B064 VA: 0x552B064
	private void NotifyModelChange(UIBaseController baseController, NotifyBase notifyDataBase) { }

	// RVA: 0x552A52C Offset: 0x552A52C VA: 0x552A52C
	private void UnRegisterAllModel() { }

	// RVA: 0x5529AF0 Offset: 0x5529AF0 VA: 0x5529AF0
	private void ChangeInterestedPropID(uint flag) { }

	// RVA: 0x552BBF0 Offset: 0x552BBF0 VA: 0x552BBF0 Slot: 4
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x552BD74 Offset: 0x552BD74 VA: 0x552BD74 Slot: 5
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x55289E0 Offset: 0x55289E0 VA: 0x55289E0
	internal void EnqueueCustomEvent(CustomEventListener listener, object data) { }

	// RVA: 0x552BDDC Offset: 0x552BDDC VA: 0x552BDDC
	private void CheckRegisterEvent(UIBaseController baseController) { }

	// RVA: 0x5529D8C Offset: 0x5529D8C VA: 0x5529D8C
	private void ListenEvent() { }

	// RVA: 0x552B350 Offset: 0x552B350 VA: 0x552B350
	private void NotifyEvent(UIBaseController baseController, NotifyBase notifyDataBase) { }

	// RVA: 0x552BF70 Offset: 0x552BF70 VA: 0x552BF70
	private uint GetUEventData() { }

	[IDTag(0)]
	// RVA: 0x552C01C Offset: 0x552C01C VA: 0x552C01C
	private void SetEventData(uint eventData) { }

	[IDTag(1)]
	// RVA: 0x552C110 Offset: 0x552C110 VA: 0x552C110
	private void SetEventData(uint eventData1, uint eventData2) { }

	// RVA: -1 Offset: -1
	private void GetEventDataContainerCheck<T>(Queue<T> eventData) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CF050 Offset: 0x79CF050 VA: 0x79CF050
	|-UIControllerContext.GetEventDataContainerCheck<uint>
	|
	|-RVA: 0x79CF0D4 Offset: 0x79CF0D4 VA: 0x79CF0D4
	|-UIControllerContext.GetEventDataContainerCheck<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x552C220 Offset: 0x552C220 VA: 0x552C220
	private void EventDataIsNullException() { }

	// RVA: 0x552C2B8 Offset: 0x552C2B8 VA: 0x552C2B8
	private void EventDataIsEmptyException() { }

	// RVA: 0x552A6F0 Offset: 0x552A6F0 VA: 0x552A6F0
	private void UnRegisterAllEvent() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class EventListenerBase // TypeDefIndex: 32137
{

	// Fields
	public EventID ID; // 0x10
	public UIControllerContext Context; // 0x18
	public EEventHandleType HandleType; // 0x20

	// Methods

	// RVA: 0x552C3D0 Offset: 0x552C3D0 VA: 0x552C3D0
	public void .ctor(UIControllerContext context, EventID id, EEventHandleType handleType) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class VEventListener : UIControllerContext.EventListenerBase // TypeDefIndex: 32138
{

	// Methods

	// RVA: 0x552BE40 Offset: 0x552BE40 VA: 0x552BE40
	public void .ctor(UIControllerContext context, EventID id) { }

	// RVA: 0x552C420 Offset: 0x552C420 VA: 0x552C420
	public void VEventHandler() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class UEventListener : UIControllerContext.EventListenerBase // TypeDefIndex: 32139
{

	// Methods

	// RVA: 0x552BE90 Offset: 0x552BE90 VA: 0x552BE90
	public void .ctor(UIControllerContext context, EventID id) { }

	// RVA: 0x552C560 Offset: 0x552C560 VA: 0x552C560
	public void UEventHandler(uint data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class UUEventListener : UIControllerContext.EventListenerBase // TypeDefIndex: 32140
{

	// Methods

	// RVA: 0x552BEE0 Offset: 0x552BEE0 VA: 0x552BEE0
	public void .ctor(UIControllerContext context, EventID id) { }

	// RVA: 0x552C6BC Offset: 0x552C6BC VA: 0x552C6BC
	public void UUEventHandler(uint data1, uint data2) { }
}
