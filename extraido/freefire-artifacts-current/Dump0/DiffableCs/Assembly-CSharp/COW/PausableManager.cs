// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PausableManager : SingletonModule<PausableManager> // TypeDefIndex: 20894
{

	// Fields
	public HashSet<IPausable> PausableSet; // 0x18

	// Methods

	// RVA: 0x32CBC08 Offset: 0x32CBC08 VA: 0x32CBC08
	public void Pause() { }

	// RVA: 0x32CBE48 Offset: 0x32CBE48 VA: 0x32CBE48
	public void Resume() { }

	// RVA: 0x32CBA04 Offset: 0x32CBA04 VA: 0x32CBA04
	public void Register(IPausable pausable) { }

	// RVA: 0x32CBB4C Offset: 0x32CBB4C VA: 0x32CBB4C
	public void UnRegister(IPausable pausable) { }

	// RVA: 0x32CC04C Offset: 0x32CC04C VA: 0x32CC04C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x32CC0A8 Offset: 0x32CC0A8 VA: 0x32CC0A8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x32CC138 Offset: 0x32CC138 VA: 0x32CC138
	public void .ctor() { }
}
