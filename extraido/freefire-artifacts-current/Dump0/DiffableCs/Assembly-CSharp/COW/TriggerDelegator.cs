// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TriggerDelegator : MonoBehaviour // TypeDefIndex: 13742
{

	// Fields
	public IOnTriggerEnterExit TriggerEnterTarget; // 0x20
	public Action<Collider> OnEnter; // 0x28
	public Action<Collider> OnExit; // 0x30

	// Methods

	// RVA: 0x68F6134 Offset: 0x68F6134 VA: 0x68F6134 Slot: 4
	protected virtual bool CheckCollider(Collider other) { }

	// RVA: 0x68F656C Offset: 0x68F656C VA: 0x68F656C
	public void OnTriggerEnter(Collider other) { }

	// RVA: 0x68F660C Offset: 0x68F660C VA: 0x68F660C
	public void OnTriggerExit(Collider other) { }

	// RVA: 0x68F66AC Offset: 0x68F66AC VA: 0x68F66AC Slot: 5
	protected virtual void OnEnterTriggerChecked(Collider other) { }

	// RVA: 0x68F67D4 Offset: 0x68F67D4 VA: 0x68F67D4 Slot: 6
	protected virtual void OnExitTriggerChecked(Collider other) { }

	// RVA: 0x68F6900 Offset: 0x68F6900 VA: 0x68F6900
	public void .ctor() { }
}
