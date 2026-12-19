// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class GameMemoryObserver : MonoBehaviour // TypeDefIndex: 38875
{

	// Fields
	public static GameMemoryObserver instance; // 0x0
	private bool needLogMemory; // 0x20
	public float logAvailMemoryInterval; // 0x24
	public float logAvailMemoryTimer; // 0x28
	private int currentMemory; // 0x2C
	private int maxMemory; // 0x30
	private int minMemory; // 0x34
	private int swapMemory; // 0x38
	private int swapFrequency; // 0x3C
	private int pssMemory; // 0x40

	// Methods

	// RVA: 0x7185D80 Offset: 0x7185D80 VA: 0x7185D80
	private void Awake() { }

	// RVA: 0x7185DDC Offset: 0x7185DDC VA: 0x7185DDC
	private void Start() { }

	// RVA: 0x7185DF0 Offset: 0x7185DF0 VA: 0x7185DF0
	private void Update() { }

	// RVA: 0x7185E54 Offset: 0x7185E54 VA: 0x7185E54
	private void LogAvailMemory() { }

	// RVA: 0x7185FC8 Offset: 0x7185FC8 VA: 0x7185FC8
	public int GetMinAvailMemory() { }

	// RVA: 0x7185FD0 Offset: 0x7185FD0 VA: 0x7185FD0
	public int GetMaxAvailMemory() { }

	// RVA: 0x7185FD8 Offset: 0x7185FD8 VA: 0x7185FD8
	public int GetSwapMemory() { }

	// RVA: 0x7185FFC Offset: 0x7185FFC VA: 0x7185FFC
	public int GetSwapFrequency() { }

	// RVA: 0x7186020 Offset: 0x7186020 VA: 0x7186020
	public int GetPssMemory() { }

	// RVA: 0x7186044 Offset: 0x7186044 VA: 0x7186044
	public void StartLogMemory() { }

	// RVA: 0x71861A4 Offset: 0x71861A4 VA: 0x71861A4
	public void StopLogMemory() { }

	// RVA: 0x71861AC Offset: 0x71861AC VA: 0x71861AC
	public void .ctor() { }
}
