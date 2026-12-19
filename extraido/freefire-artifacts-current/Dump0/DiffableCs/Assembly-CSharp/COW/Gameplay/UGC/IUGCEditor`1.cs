// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public interface IUGCEditor<T> // TypeDefIndex: 32974
{

	// Methods

	//  Slot: 0
	public abstract bool LoadProject(byte[] projectDataBytes, OJPNCONCAAP version, EditorEntityData editorEntityData);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IUGCEditor<__Il2CppFullySharedGenericType>.LoadProject
	*/

	//  Slot: 1
	public abstract bool UnloadProject();
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IUGCEditor<__Il2CppFullySharedGenericType>.UnloadProject
	*/

	//  Slot: 2
	public abstract bool Export(out byte[] projectDataBytes, out T runtimeData, ref EditorMiscData miscData);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IUGCEditor<__Il2CppFullySharedGenericType>.Export
	*/

	//  Slot: 3
	public abstract bool CheckLegality(ref EditorMiscData miscData);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-IUGCEditor<__Il2CppFullySharedGenericType>.CheckLegality
	*/
}
