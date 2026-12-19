// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class PausableHelperBase : MonoBehaviour, IPausable // TypeDefIndex: 20893
{

	// Methods

	//  Slot: 6
	public abstract void Pause();

	//  Slot: 7
	public abstract void Resume();

	// RVA: 0x32CB970 Offset: 0x32CB970 VA: 0x32CB970 Slot: 8
	protected virtual void Register() { }

	// RVA: 0x32CBAB8 Offset: 0x32CBAB8 VA: 0x32CBAB8 Slot: 9
	protected virtual void UnRegister() { }

	// RVA: 0x32CBC00 Offset: 0x32CBC00 VA: 0x32CBC00
	protected void .ctor() { }
}
