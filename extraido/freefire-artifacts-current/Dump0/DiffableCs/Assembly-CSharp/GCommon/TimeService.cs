// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class TimeService // TypeDefIndex: 38707
{

	// Fields
	private float m_GameTime; // 0x10
	private float m_LastGameTime; // 0x14
	private float m_DeltaTime; // 0x18
	private uint m_DeltaTickCount; // 0x1C
	private uint m_TickCount; // 0x20
	private uint m_RealDoLogicTickCount; // 0x24
	private bool m_UsingFixedDeltaTime; // 0x28
	private float m_FixedDeltaTime; // 0x2C

	// Properties
	public float GameTime { get; }
	public float LastGameTime { get; }
	public float FixedDeltaTime { get; }
	public float DeltaTime { get; }
	public uint DeltaTickCount { get; }
	public uint TickCount { get; }
	public uint RealDoLogicTickCount { get; }

	// Methods

	// RVA: 0x711C4BC Offset: 0x711C4BC VA: 0x711C4BC
	public float get_GameTime() { }

	// RVA: 0x711C4C4 Offset: 0x711C4C4 VA: 0x711C4C4
	public float get_LastGameTime() { }

	// RVA: 0x711C4CC Offset: 0x711C4CC VA: 0x711C4CC
	public float get_FixedDeltaTime() { }

	// RVA: 0x711C4D4 Offset: 0x711C4D4 VA: 0x711C4D4
	public float get_DeltaTime() { }

	// RVA: 0x711C4DC Offset: 0x711C4DC VA: 0x711C4DC
	public uint get_DeltaTickCount() { }

	// RVA: 0x711C4E4 Offset: 0x711C4E4 VA: 0x711C4E4
	public uint get_TickCount() { }

	// RVA: 0x711C4EC Offset: 0x711C4EC VA: 0x711C4EC
	public uint get_RealDoLogicTickCount() { }

	// RVA: 0x711C4F4 Offset: 0x711C4F4 VA: 0x711C4F4
	public void Reset() { }

	// RVA: 0x711C500 Offset: 0x711C500 VA: 0x711C500
	public void UseFixedDeltaTime(float fixedDeltaTime) { }

	// RVA: 0x711C510 Offset: 0x711C510 VA: 0x711C510
	public void UpdateTime() { }

	// RVA: 0x711C598 Offset: 0x711C598 VA: 0x711C598
	public void ClearDeltaTime() { }

	// RVA: 0x711C5A0 Offset: 0x711C5A0 VA: 0x711C5A0
	public void UpdateRealDoLogicTickCount() { }

	// RVA: 0x711C5B4 Offset: 0x711C5B4 VA: 0x711C5B4
	public void .ctor() { }
}
