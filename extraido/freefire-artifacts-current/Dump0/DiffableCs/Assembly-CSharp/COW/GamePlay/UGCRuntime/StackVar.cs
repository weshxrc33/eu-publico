// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class StackVar : IUGCObjectPoolItem // TypeDefIndex: 38266
{

	// Fields
	public int LayerIndex; // 0x10
	public string Name; // 0x18
	public UGCSimpleValue value; // 0x20
	public string upValueName; // 0x28
	public StackContext upStack; // 0x30
	public uint upStackGeneration; // 0x38

	// Methods

	// RVA: 0x6F3CCB4 Offset: 0x6F3CCB4 VA: 0x6F3CCB4 Slot: 3
	public override string ToString() { }

	// RVA: 0x6F3CEA4 Offset: 0x6F3CEA4 VA: 0x6F3CEA4
	public StackVar Create(int layer, string name, UGCSimpleValue value) { }

	// RVA: 0x6F3CF98 Offset: 0x6F3CF98 VA: 0x6F3CF98
	public StackVar CreateWithUpValue(int layer, string name, string upValueName, StackContext upValueStack) { }

	// RVA: 0x6F3D078 Offset: 0x6F3D078 VA: 0x6F3D078 Slot: 4
	public void Reset() { }

	// RVA: 0x6F3D144 Offset: 0x6F3D144 VA: 0x6F3D144
	private bool IsUpStackValid() { }

	// RVA: 0x6F39A04 Offset: 0x6F39A04 VA: 0x6F39A04
	public UGCSimpleValue GetCoreValue() { }

	// RVA: 0x6F3CDA0 Offset: 0x6F3CDA0 VA: 0x6F3CDA0
	public object Get() { }

	// RVA: 0x6F3D1C0 Offset: 0x6F3D1C0 VA: 0x6F3D1C0
	public bool GetBool() { }

	// RVA: 0x6F3D2C4 Offset: 0x6F3D2C4 VA: 0x6F3D2C4
	public int GetInt() { }

	// RVA: 0x6F3D3C8 Offset: 0x6F3D3C8 VA: 0x6F3D3C8
	public long GetInt64() { }

	// RVA: 0x6F3D4CC Offset: 0x6F3D4CC VA: 0x6F3D4CC
	public float GetFloat() { }

	// RVA: 0x6F3D5D0 Offset: 0x6F3D5D0 VA: 0x6F3D5D0
	public void Set(object value) { }

	// RVA: 0x6F3D6E4 Offset: 0x6F3D6E4 VA: 0x6F3D6E4
	public void SetBool(bool value) { }

	// RVA: 0x6F3D7F8 Offset: 0x6F3D7F8 VA: 0x6F3D7F8
	public void SetInt(int value) { }

	// RVA: 0x6F3D90C Offset: 0x6F3D90C VA: 0x6F3D90C
	public void SetInt64(long value) { }

	// RVA: 0x6F3DA20 Offset: 0x6F3DA20 VA: 0x6F3DA20
	public void SetFloat(float value) { }

	// RVA: 0x6F3DB34 Offset: 0x6F3DB34 VA: 0x6F3DB34
	public void SetVector2(Vector2 value) { }

	// RVA: 0x6F3DC54 Offset: 0x6F3DC54 VA: 0x6F3DC54
	public void SetVector3(Vector3 value) { }

	// RVA: 0x6F3DD90 Offset: 0x6F3DD90 VA: 0x6F3DD90
	public void SetQuaternion(Quaternion value) { }

	// RVA: 0x6F3DED8 Offset: 0x6F3DED8 VA: 0x6F3DED8
	public void .ctor() { }

	// RVA: 0x6F3DEE0 Offset: 0x6F3DEE0 VA: 0x6F3DEE0
	public string <>iFixBaseProxy_ToString() { }
}
