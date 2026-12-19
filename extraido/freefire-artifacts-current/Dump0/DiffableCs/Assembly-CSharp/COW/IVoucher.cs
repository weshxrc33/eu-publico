// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IVoucher // TypeDefIndex: 24016
{

	// Methods

	//  Slot: 0
	public abstract UIVoucherController OpenVoucherController(Transform parent);

	//  Slot: 1
	public abstract void OnVoucherItemClick(object[] data);

	//  Slot: 2
	public abstract UIVoucherItemController OpenVoucherItemController(Transform parent);
}
