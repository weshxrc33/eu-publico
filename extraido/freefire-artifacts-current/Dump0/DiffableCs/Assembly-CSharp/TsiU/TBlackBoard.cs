// Dll : Assembly-CSharp.dll
// Namespace: TsiU
public class TBlackBoard // TypeDefIndex: 2575
{

	// Fields
	private Dictionary<string, TBlackBoard.TBlackboardItem> _items; // 0x10
	private float _curGameTime; // 0x18

	// Methods

	// RVA: 0x241B39C Offset: 0x241B39C VA: 0x241B39C
	public void .ctor() { }

	// RVA: 0x241B428 Offset: 0x241B428 VA: 0x241B428
	public void Update(float gameTime) { }

	// RVA: 0x241B430 Offset: 0x241B430 VA: 0x241B430
	public TBlackBoard.TBlackboardItem SetValue(string key, object v) { }

	// RVA: -1 Offset: -1
	public T GetValue<T>(string key, T defaultValue) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79B5F08 Offset: 0x79B5F08 VA: 0x79B5F08
	|-TBlackBoard.GetValue<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x241B540 Offset: 0x241B540 VA: 0x241B540
	public float GetLifeTime(string key) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TBlackboardItem // TypeDefIndex: 2574
{

	// Fields
	private object _value; // 0x10
	private float _life; // 0x18

	// Methods

	// RVA: 0x241B5CC Offset: 0x241B5CC VA: 0x241B5CC
	public void SetValue(object v) { }

	// RVA: -1 Offset: -1
	public T GetValue<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7A02450 Offset: 0x7A02450 VA: 0x7A02450
	|-TBlackBoard.TBlackboardItem.GetValue<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x241B5D4 Offset: 0x241B5D4 VA: 0x241B5D4
	public float GetLife() { }

	// RVA: 0x241B534 Offset: 0x241B534 VA: 0x241B534
	public void SetInfinity() { }

	// RVA: 0x241B5DC Offset: 0x241B5DC VA: 0x241B5DC
	public void SetExpiredTime(float gameTime) { }

	// RVA: 0x241B5F0 Offset: 0x241B5F0 VA: 0x241B5F0
	public bool IsExpired(float gameTime) { }

	// RVA: 0x241B52C Offset: 0x241B52C VA: 0x241B52C
	public void .ctor() { }
}
