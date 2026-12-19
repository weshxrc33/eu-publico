// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCClockEntityObject : BaseAutoGenIDLevelObject // TypeDefIndex: 32756
{

	// Fields
	[SerializeField]
	protected TextMesh m_textMesh; // 0x138
	private bool m_isCountdown; // 0x140
	private StringBuilder m_Timer; // 0x148
	private UGCClockEntityObject.State m_state; // 0x150
	private int m_duration; // 0x154
	private int m_endTime; // 0x158
	private int m_lastSeconds; // 0x15C

	// Methods

	// RVA: 0x5702C1C Offset: 0x5702C1C VA: 0x5702C1C Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x5702CA4 Offset: 0x5702CA4 VA: 0x5702CA4 Slot: 64
	public override bool CreateDynamicallyForUGC(string entityID) { }

	// RVA: 0x5702D1C Offset: 0x5702D1C VA: 0x5702D1C Slot: 61
	public override void OnSyncUGCEntityProperty(long propertyIndex, UGCSimpleValue newValue) { }

	// RVA: 0x5702EC0 Offset: 0x5702EC0 VA: 0x5702EC0
	public void SetText(string value) { }

	// RVA: 0x5702FB4 Offset: 0x5702FB4 VA: 0x5702FB4
	private void Update() { }

	// RVA: 0x57030B0 Offset: 0x57030B0 VA: 0x57030B0
	private void RefreshText(int seconds) { }

	// RVA: 0x570315C Offset: 0x570315C VA: 0x570315C
	private string GetTextString(int seconds) { }

	// RVA: 0x57032D8 Offset: 0x57032D8 VA: 0x57032D8
	public void .ctor() { }

	// RVA: 0x5703350 Offset: 0x5703350 VA: 0x5703350
	public string <>iFixBaseProxy_GetObjectTag() { }

	// RVA: 0x5703358 Offset: 0x5703358 VA: 0x5703358
	public bool <>iFixBaseProxy_CreateDynamicallyForUGC(string P0) { }

	// RVA: 0x5703360 Offset: 0x5703360 VA: 0x5703360
	public void <>iFixBaseProxy_OnSyncUGCEntityProperty(long P0, UGCSimpleValue P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum State // TypeDefIndex: 32755
{

	// Fields
	public int value__; // 0x0
	public const UGCClockEntityObject.State Stop = 0;
	public const UGCClockEntityObject.State Wait = 1;
	public const UGCClockEntityObject.State Play = 2;
	public const UGCClockEntityObject.State Pause = 3;
}
