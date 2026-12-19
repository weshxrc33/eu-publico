// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
[CreateAssetMenu(menuName = "Spine/EventData Reference Asset", order = 100)]
public class EventDataReferenceAsset : ScriptableObject // TypeDefIndex: 41938
{

	// Fields
	private const bool QuietSkeletonData = true;
	[SerializeField]
	protected SkeletonDataAsset skeletonDataAsset; // 0x18
	[SpineEvent("", "skeletonDataAsset", true, false, false)]
	[SerializeField]
	protected string eventName; // 0x20
	private EventData eventData; // 0x28

	// Properties
	public EventData EventData { get; }

	// Methods

	// RVA: 0x143CA94 Offset: 0x143CA94 VA: 0x143CA94
	public EventData get_EventData() { }

	// RVA: 0x143CAD0 Offset: 0x143CAD0 VA: 0x143CAD0
	public void Initialize() { }

	// RVA: 0x143CCB4 Offset: 0x143CCB4 VA: 0x143CCB4
	public static EventData op_Implicit(EventDataReferenceAsset asset) { }

	// RVA: 0x143CCFC Offset: 0x143CCFC VA: 0x143CCFC
	public void .ctor() { }
}
