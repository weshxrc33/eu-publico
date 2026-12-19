// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
[Serializable]
public class GrassInst : BaseCustomSerializedObject // TypeDefIndex: 32578
{

	// Fields
	public byte m_spriteID; // 0x10
	public byte m_isHide; // 0x11
	public Vector3 m_pos; // 0x14
	public uint[] m_NormalAndRotation; // 0x20
	public byte m_regionID; // 0x28

	// Methods

	// RVA: 0x566A398 Offset: 0x566A398 VA: 0x566A398
	public static void GetNormalValue(uint[] normal_and_rotation, ref Vector3 normal) { }

	// RVA: 0x566A454 Offset: 0x566A454 VA: 0x566A454
	public static void GetScaleValue(uint[] normal_and_rotation, ref float scale) { }

	// RVA: 0x566A4DC Offset: 0x566A4DC VA: 0x566A4DC
	public static void GetRotationW(uint[] normal_and_rotation, ref float rotation_w) { }

	// RVA: 0x566A564 Offset: 0x566A564 VA: 0x566A564
	public static void ChangeRotationW(ref uint[] normal_and_rotation, float rotation_w) { }

	// RVA: 0x566A618 Offset: 0x566A618 VA: 0x566A618
	public static void SplitNormalAndRotation(uint[] normal_and_rotation, ref Vector3 normal, ref Quaternion rotation) { }

	// RVA: 0x566A740 Offset: 0x566A740 VA: 0x566A740
	public static void CompressNormalAndRotation(Vector3 normal, Quaternion rotation, float scale, ref uint[] normal_and_rotation) { }

	// RVA: 0x566A8EC Offset: 0x566A8EC VA: 0x566A8EC Slot: 4
	protected override void OnBinaryRead(ref BinaryReader reader) { }

	// RVA: 0x566AAF8 Offset: 0x566AAF8 VA: 0x566AAF8 Slot: 5
	protected override void OnBinaryWrite(ref BinaryWriter writer) { }

	// RVA: 0x566AD1C Offset: 0x566AD1C VA: 0x566AD1C Slot: 6
	protected override void OnJsonRead(JsonData json_data) { }

	// RVA: 0x566AF7C Offset: 0x566AF7C VA: 0x566AF7C
	public void OnFEJsonRead(JsonData json_data) { }

	// RVA: 0x566B21C Offset: 0x566B21C VA: 0x566B21C Slot: 7
	protected override void OnJsonWrite(ref JsonWriter writer) { }

	// RVA: 0x566B4B8 Offset: 0x566B4B8 VA: 0x566B4B8
	public void .ctor() { }

	// RVA: 0x566B528 Offset: 0x566B528 VA: 0x566B528
	public void <>iFixBaseProxy_OnBinaryRead(ref BinaryReader P0) { }

	// RVA: 0x566B584 Offset: 0x566B584 VA: 0x566B584
	public void <>iFixBaseProxy_OnBinaryWrite(ref BinaryWriter P0) { }
}
