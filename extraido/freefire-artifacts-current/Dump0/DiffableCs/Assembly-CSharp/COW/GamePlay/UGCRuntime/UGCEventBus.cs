// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCEventBus // TypeDefIndex: 38313
{

	// Fields
	private UGCRuntime ugcRuntime; // 0x10
	private EntityIndex entityIndex; // 0x18
	private Dictionary<long, List<UGCEventVariadicHandle>> registerHandlers; // 0x28
	private Dictionary<long, int> dispatchEventCountPerFrame; // 0x30
	private int dispatchEventMaxCountPerFrame; // 0x38
	private int distpatchCnt; // 0x3C
	private Dictionary<long, List<UGCEventVariadicHandle>> removedHandlers; // 0x40

	// Methods

	// RVA: 0x6F54F58 Offset: 0x6F54F58 VA: 0x6F54F58
	public UGCEventBus Create(UGCRuntime ugcRuntime, EntityIndex entityIndex) { }

	// RVA: 0x6F551FC Offset: 0x6F551FC VA: 0x6F551FC
	public void OnTick() { }

	// RVA: 0x6F552BC Offset: 0x6F552BC VA: 0x6F552BC
	public void RegisterHandler(long eventType, UGCEventVariadicHandle handler) { }

	[IDTag(0)]
	// RVA: 0x6F55590 Offset: 0x6F55590 VA: 0x6F55590
	private void DispatchHandler(long eventType, List<UGCSimpleValue> args, bool back2Pool) { }

	// RVA: 0x6F55938 Offset: 0x6F55938 VA: 0x6F55938
	private void ClearUpRemovedEvent() { }

	// RVA: 0x6F55EA4 Offset: 0x6F55EA4 VA: 0x6F55EA4
	public bool Dispatch2Server(long eventType, object[] args) { }

	// RVA: 0x6F55F48 Offset: 0x6F55F48 VA: 0x6F55F48
	public void UnRegisterHandler(long eventType, UGCEventVariadicHandle handler) { }

	// RVA: 0x6F55C84 Offset: 0x6F55C84 VA: 0x6F55C84
	private void RemoveHandler(long eventType, UGCEventVariadicHandle handler) { }

	[IDTag(5)]
	// RVA: 0x6F56268 Offset: 0x6F56268 VA: 0x6F56268
	public void DispatchHandler(long eventType, UGCLogicEntity entity, Vector2 delta) { }

	[IDTag(3)]
	// RVA: 0x6F563A0 Offset: 0x6F563A0 VA: 0x6F563A0
	public void DispatchHandler(long eventType, long propID, UGCSimpleValue propValue) { }

	[IDTag(4)]
	// RVA: 0x6F564D0 Offset: 0x6F564D0 VA: 0x6F564D0
	public void DispatchHandler(long eventType, UGCLogicEntity entity, Vector2 position, Vector2 delta) { }

	[IDTag(1)]
	// RVA: 0x6F56648 Offset: 0x6F56648 VA: 0x6F56648
	public void DispatchHandler(long eventType, object[] args) { }

	[IDTag(6)]
	// RVA: 0x6F567A8 Offset: 0x6F567A8 VA: 0x6F567A8
	internal void DispatchHandler(long eventType, List<FGKOEGNKFBE> paramsList) { }

	[IDTag(2)]
	// RVA: 0x6F56934 Offset: 0x6F56934 VA: 0x6F56934
	public void DispatchHandler(long eventType, List<UGCSimpleValue> args) { }

	// RVA: 0x6F569B4 Offset: 0x6F569B4 VA: 0x6F569B4
	public void .ctor() { }
}
