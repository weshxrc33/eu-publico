// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
public class SignalReceiver : MonoBehaviour, INotificationReceiver // TypeDefIndex: 43645
{

	// Fields
	[SerializeField]
	private SignalReceiver.EventKeyValue m_Events; // 0x20

	// Methods

	// RVA: 0x8CFAA84 Offset: 0x8CFAA84 VA: 0x8CFAA84 Slot: 4
	public void OnNotify(Playable origin, INotification notification, object context) { }

	// RVA: 0x8CFACB4 Offset: 0x8CFACB4 VA: 0x8CFACB4
	public void AddReaction(SignalAsset asset, UnityEvent reaction) { }

	// RVA: 0x8CFAF84 Offset: 0x8CFAF84 VA: 0x8CFAF84
	public int AddEmptyReaction(UnityEvent reaction) { }

	// RVA: 0x8CFAFFC Offset: 0x8CFAFFC VA: 0x8CFAFFC
	public void Remove(SignalAsset asset) { }

	// RVA: 0x8CFB194 Offset: 0x8CFB194 VA: 0x8CFB194
	public IEnumerable<SignalAsset> GetRegisteredSignals() { }

	// RVA: 0x8CFB1B0 Offset: 0x8CFB1B0 VA: 0x8CFB1B0
	public UnityEvent GetReaction(SignalAsset key) { }

	// RVA: 0x8CFB1EC Offset: 0x8CFB1EC VA: 0x8CFB1EC
	public int Count() { }

	// RVA: 0x8CFB240 Offset: 0x8CFB240 VA: 0x8CFB240
	public void ChangeSignalAtIndex(int idx, SignalAsset newKey) { }

	// RVA: 0x8CFB4CC Offset: 0x8CFB4CC VA: 0x8CFB4CC
	public void RemoveAtIndex(int idx) { }

	// RVA: 0x8CFB674 Offset: 0x8CFB674 VA: 0x8CFB674
	public void ChangeReactionAtIndex(int idx, UnityEvent reaction) { }

	// RVA: 0x8CFB73C Offset: 0x8CFB73C VA: 0x8CFB73C
	public UnityEvent GetReactionAtIndex(int idx) { }

	// RVA: 0x8CFB7FC Offset: 0x8CFB7FC VA: 0x8CFB7FC
	public SignalAsset GetSignalAssetAtIndex(int idx) { }

	// RVA: 0x8CFB8BC Offset: 0x8CFB8BC VA: 0x8CFB8BC
	private void OnEnable() { }

	// RVA: 0x8CFB8C0 Offset: 0x8CFB8C0 VA: 0x8CFB8C0
	public void .ctor() { }
}

// Dll : Unity.Timeline.dll
// Namespace: 
[Serializable]
private class EventKeyValue // TypeDefIndex: 43644
{

	// Fields
	[SerializeField]
	private List<SignalAsset> m_Signals; // 0x10
	[CustomSignalEventDrawer]
	[SerializeField]
	private List<UnityEvent> m_Events; // 0x18

	// Properties
	public List<SignalAsset> signals { get; }
	public List<UnityEvent> events { get; }

	// Methods

	// RVA: 0x8CFABF0 Offset: 0x8CFABF0 VA: 0x8CFABF0
	public bool TryGetValue(SignalAsset key, out UnityEvent value) { }

	// RVA: 0x8CFAE2C Offset: 0x8CFAE2C VA: 0x8CFAE2C
	public void Append(SignalAsset key, UnityEvent value) { }

	// RVA: 0x8CFB5D0 Offset: 0x8CFB5D0 VA: 0x8CFB5D0
	public void Remove(int idx) { }

	// RVA: 0x8CFB0C4 Offset: 0x8CFB0C4 VA: 0x8CFB0C4
	public void Remove(SignalAsset key) { }

	// RVA: 0x8CFBA14 Offset: 0x8CFBA14 VA: 0x8CFBA14
	public List<SignalAsset> get_signals() { }

	// RVA: 0x8CFBA1C Offset: 0x8CFBA1C VA: 0x8CFBA1C
	public List<UnityEvent> get_events() { }

	// RVA: 0x8CFB934 Offset: 0x8CFB934 VA: 0x8CFB934
	public void .ctor() { }
}
