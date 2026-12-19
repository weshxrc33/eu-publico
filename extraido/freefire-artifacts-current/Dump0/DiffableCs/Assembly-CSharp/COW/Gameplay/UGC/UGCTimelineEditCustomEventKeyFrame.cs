// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCTimelineEditCustomEventKeyFrame : UGCTimelineEditorKeyFrame // TypeDefIndex: 33113
{

	// Fields
	public const string CUSTOMEVENT_MAP_KEY = "CustomEventMapKey";
	public const string ARGUMENT_NAME_EVENTSOURCE = "EventSource";
	public const string ARGUMENT_NAME_EVENTGUID = "EventGUID";
	public const string ARGUMENT_NAME_EVENTNAME = "EventName";
	public const string ARGUMENT_NAME_EVENTTYPE = "EventType";
	public const string ARGUMENT_NAME_RECEIVER = "Receiver";
	public const string ARGUMENT_NAME_TARGETSIDE = "TargetSide";
	public const string ARGUMENT_NAME_PARAMS = "Params";
	private CustomEventReader eventReader; // 0x30
	private List<UGCVarValueDataV2> m_ListValue; // 0x38

	// Properties
	public List<UGCVarValueDataV2> Events { get; }

	// Methods

	// RVA: 0x587CC10 Offset: 0x587CC10 VA: 0x587CC10
	public List<UGCVarValueDataV2> get_Events() { }

	// RVA: 0x587CDCC Offset: 0x587CDCC VA: 0x587CDCC Slot: 10
	public override void Create(float time) { }

	// RVA: 0x587D2A0 Offset: 0x587D2A0 VA: 0x587D2A0 Slot: 14
	public override void Serialized() { }

	// RVA: 0x587CF54 Offset: 0x587CF54 VA: 0x587CF54
	private MNMHPMOMHIP CreateEditorKeyFrameData() { }

	// RVA: 0x587E2D8 Offset: 0x587E2D8 VA: 0x587E2D8
	public void CreateCustomEvent(string eventName, string eventGUID, int eventType, string receiver, int targetSide, List<UGCVarValueDataV2> list) { }

	// RVA: 0x587ECB0 Offset: 0x587ECB0 VA: 0x587ECB0 Slot: 16
	public override long CheckValidateKeyFrame() { }

	// RVA: 0x587F008 Offset: 0x587F008 VA: 0x587F008
	public void .ctor() { }

	// RVA: 0x587F090 Offset: 0x587F090 VA: 0x587F090
	public void <>iFixBaseProxy_Create(float P0) { }

	// RVA: 0x587F204 Offset: 0x587F204 VA: 0x587F204
	public void <>iFixBaseProxy_Serialized() { }

	// RVA: 0x587F2BC Offset: 0x587F2BC VA: 0x587F2BC
	public long <>iFixBaseProxy_CheckValidateKeyFrame() { }
}
