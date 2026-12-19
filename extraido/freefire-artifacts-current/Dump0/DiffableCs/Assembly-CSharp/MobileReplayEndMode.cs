// Dll : Assembly-CSharp.dll
// Namespace: 
public struct MobileReplayEndMode // TypeDefIndex: 266
{

	// Fields
	private MobileReplayEndMode.ReplayEndMode m_EndMode; // 0x0
	private long m_EndTimeMS; // 0x8

	// Methods

	// RVA: 0x1FD46E8 Offset: 0x1FD46E8 VA: 0x1FD46E8
	public void SetMode(MobileReplayEndMode.ReplayEndMode mode, long timeMS) { }

	// RVA: 0x1FD4718 Offset: 0x1FD4718 VA: 0x1FD4718
	public MobileReplayEndMode.ReplayState GetReplayState(long timeMS) { }

	// RVA: 0x1FD4770 Offset: 0x1FD4770 VA: 0x1FD4770
	public void Clear() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ReplayEndMode // TypeDefIndex: 264
{

	// Fields
	public int value__; // 0x0
	public const MobileReplayEndMode.ReplayEndMode NULL = 0;
	public const MobileReplayEndMode.ReplayEndMode Normal = 1;
	public const MobileReplayEndMode.ReplayEndMode Highlight = 2;
	public const MobileReplayEndMode.ReplayEndMode Booyah = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ReplayState // TypeDefIndex: 265
{

	// Fields
	public int value__; // 0x0
	public const MobileReplayEndMode.ReplayState Running = 0;
	public const MobileReplayEndMode.ReplayState Normal = 1;
	public const MobileReplayEndMode.ReplayState Highlight = 2;
	public const MobileReplayEndMode.ReplayState Booyah = 3;
	public const MobileReplayEndMode.ReplayState End = 4;
}
