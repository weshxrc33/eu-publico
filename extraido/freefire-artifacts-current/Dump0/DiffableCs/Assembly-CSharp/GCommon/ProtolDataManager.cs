// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ProtolDataManager : TSingleton<ProtolDataManager> // TypeDefIndex: 39105
{

	// Fields
	private Dictionary<int, MemoryStream> m_SavedProtolData; // 0x10

	// Methods

	// RVA: -1 Offset: -1
	public T GetProtolData<T>(ProtolDataManager.EProtolType protolType) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7995B3C Offset: 0x7995B3C VA: 0x7995B3C
	|-ProtolDataManager.GetProtolData<object>
	|
	|-RVA: 0x7995E24 Offset: 0x7995E24 VA: 0x7995E24
	|-ProtolDataManager.GetProtolData<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x71E7248 Offset: 0x71E7248 VA: 0x71E7248
	public bool SaveProtolData(ProtolDataManager.EProtolType protolType, object protol) { }

	// RVA: 0x71E736C Offset: 0x71E736C VA: 0x71E736C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EProtolType // TypeDefIndex: 39104
{

	// Fields
	public byte value__; // 0x0
	public const ProtolDataManager.EProtolType None = 0;
	public const ProtolDataManager.EProtolType StoreRes = 1;
	public const ProtolDataManager.EProtolType ActivityInfoRes = 2;
	public const ProtolDataManager.EProtolType Max = 3;
}
