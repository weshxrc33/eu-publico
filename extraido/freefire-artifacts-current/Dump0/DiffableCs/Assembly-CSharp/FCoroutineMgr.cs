// Dll : Assembly-CSharp.dll
// Namespace: 
public class FCoroutineMgr // TypeDefIndex: 893
{

	// Fields
	private List<FCoroutine> Coroutines; // 0x10
	private List<FCoroutine> WaitingList; // 0x18
	private List<int> RmvList; // 0x20

	// Methods

	// RVA: 0x1580B54 Offset: 0x1580B54 VA: 0x1580B54
	public void StartCoroutine(IEnumerator inEnu) { }

	// RVA: 0x1580D8C Offset: 0x1580D8C VA: 0x1580D8C
	public void FinishImmdiateFCoroutine(IEnumerator inEnu) { }

	// RVA: 0x1580E70 Offset: 0x1580E70 VA: 0x1580E70
	public void StopCoroutine(IEnumerator inEnu) { }

	// RVA: 0x1580FAC Offset: 0x1580FAC VA: 0x1580FAC
	private static bool SafeMoveNext(IEnumerator enu) { }

	// RVA: 0x158112C Offset: 0x158112C VA: 0x158112C
	public void Update() { }

	// RVA: 0x1581424 Offset: 0x1581424 VA: 0x1581424
	public void .ctor() { }
}
