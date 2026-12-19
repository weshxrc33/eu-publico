// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BigEventIntroDataManager : SingletonModule<BigEventIntroDataManager> // TypeDefIndex: 24693
{

	// Fields
	private Dictionary<int, List<BigEventIntroData>> m_Data; // 0x18

	// Methods

	// RVA: 0x44ABA00 Offset: 0x44ABA00 VA: 0x44ABA00 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44ABE38 Offset: 0x44ABE38 VA: 0x44ABE38 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44ABEC8 Offset: 0x44ABEC8 VA: 0x44ABEC8
	public BigEventIntroData GetIntroData(ELimitedEvent.EventID eventId, EBigEventIntroTiming timing) { }

	// RVA: 0x44AC048 Offset: 0x44AC048 VA: 0x44AC048
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass3_0 // TypeDefIndex: 24692
{

	// Fields
	public EBigEventIntroTiming timing; // 0x10

	// Methods

	// RVA: 0x44AC040 Offset: 0x44AC040 VA: 0x44AC040
	public void .ctor() { }

	// RVA: 0x44AC0F0 Offset: 0x44AC0F0 VA: 0x44AC0F0
	internal bool <GetIntroData>b__0(BigEventIntroData e) { }
}
