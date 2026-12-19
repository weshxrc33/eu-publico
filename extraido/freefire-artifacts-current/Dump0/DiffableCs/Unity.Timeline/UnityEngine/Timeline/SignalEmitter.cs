// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
[ExcludeFromPreset]
[CustomStyle("SignalEmitter")]
[Serializable]
public class SignalEmitter : Marker, INotification, INotificationOptionProvider // TypeDefIndex: 43643
{

	// Fields
	[SerializeField]
	private bool m_Retroactive; // 0x28
	[SerializeField]
	private bool m_EmitOnce; // 0x29
	[SerializeField]
	private SignalAsset m_Asset; // 0x30

	// Properties
	public bool retroactive { get; set; }
	public bool emitOnce { get; set; }
	public SignalAsset asset { get; set; }
	private PropertyName UnityEngine.Playables.INotification.id { get; }
	private NotificationFlags UnityEngine.Timeline.INotificationOptionProvider.flags { get; }

	// Methods

	// RVA: 0x8CFA934 Offset: 0x8CFA934 VA: 0x8CFA934
	public bool get_retroactive() { }

	// RVA: 0x8CFA93C Offset: 0x8CFA93C VA: 0x8CFA93C
	public void set_retroactive(bool value) { }

	// RVA: 0x8CFA944 Offset: 0x8CFA944 VA: 0x8CFA944
	public bool get_emitOnce() { }

	// RVA: 0x8CFA94C Offset: 0x8CFA94C VA: 0x8CFA94C
	public void set_emitOnce(bool value) { }

	// RVA: 0x8CFA954 Offset: 0x8CFA954 VA: 0x8CFA954
	public SignalAsset get_asset() { }

	// RVA: 0x8CFA95C Offset: 0x8CFA95C VA: 0x8CFA95C
	public void set_asset(SignalAsset value) { }

	// RVA: 0x8CFA964 Offset: 0x8CFA964 VA: 0x8CFA964 Slot: 9
	private PropertyName UnityEngine.Playables.INotification.get_id() { }

	// RVA: 0x8CFAA54 Offset: 0x8CFAA54 VA: 0x8CFAA54 Slot: 10
	private NotificationFlags UnityEngine.Timeline.INotificationOptionProvider.get_flags() { }

	// RVA: 0x8CFAA7C Offset: 0x8CFAA7C VA: 0x8CFAA7C
	public void .ctor() { }
}
