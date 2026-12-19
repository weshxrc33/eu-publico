// Dll : ECAPackage.dll
// Namespace: ECAPackage
public interface IAssetGUIDProxy // TypeDefIndex: 44045
{

	// Methods

	//  Slot: 0
	public abstract IECAAsset FindAsset(string guid);

	//  Slot: 1
	public abstract string GetAssetGUID(IECAAsset asset);
}
