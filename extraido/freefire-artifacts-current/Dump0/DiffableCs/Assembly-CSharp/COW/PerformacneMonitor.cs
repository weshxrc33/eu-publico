// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PerformacneMonitor // TypeDefIndex: 32102
{

	// Fields
	private int m_latestGameAvgFPS; // 0x10
	private uint m_latestGameMatchTime; // 0x14
	private uint m_latestGameJankCount; // 0x18
	private float m_latestGameJankStutter; // 0x1C
	private int m_latestGameJitterPerMinute; // 0x20

	// Methods

	// RVA: 0x551CFEC Offset: 0x551CFEC VA: 0x551CFEC
	public void .ctor() { }

	// RVA: 0x551CFF4 Offset: 0x551CFF4 VA: 0x551CFF4
	public bool IsLatestBattleGameHighFrameRateNormal() { }

	// RVA: 0x551D1B8 Offset: 0x551D1B8 VA: 0x551D1B8
	public bool IsLatestBattleGameGraphicsQualityNormal() { }

	// RVA: 0x551D340 Offset: 0x551D340 VA: 0x551D340
	public void LogBattleGamePerformance(int globalFPS, int fps2, uint jitterCount, float stutter, uint matchTime) { }
}
