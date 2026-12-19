// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ResWithTimeoutFileLoader : ResFileLoader // TypeDefIndex: 39165
{

	// Fields
	protected const float DEFAULT_TIMEOUT = 5;
	private ResWithTimeoutFileLoader.TimeoutTimer m_Timeout; // 0x50

	// Methods

	// RVA: 0x7210E24 Offset: 0x7210E24 VA: 0x7210E24 Slot: 7
	protected override void OnStart(float time) { }

	// RVA: 0x7210EE0 Offset: 0x7210EE0 VA: 0x7210EE0 Slot: 5
	public override bool IsTimeout(float time) { }

	// RVA: 0x7210EC0 Offset: 0x7210EC0 VA: 0x7210EC0
	protected void ResetTimer(float time, float time_out = 5) { }

	// RVA: 0x7210FA0 Offset: 0x7210FA0 VA: 0x7210FA0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class TimeoutTimer // TypeDefIndex: 39164
{

	// Fields
	private float m_EndTime; // 0x10

	// Methods

	// RVA: 0x7210F94 Offset: 0x7210F94 VA: 0x7210F94
	public void Start(float gameTime, float timeout) { }

	// RVA: 0x7210F84 Offset: 0x7210F84 VA: 0x7210F84
	public bool IsExpired(float gameTime) { }

	// RVA: 0x7210EB8 Offset: 0x7210EB8 VA: 0x7210EB8
	public void .ctor() { }
}
