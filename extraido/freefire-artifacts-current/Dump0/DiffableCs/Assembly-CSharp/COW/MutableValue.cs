// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MutableValue : IMutableValue // TypeDefIndex: 14213
{

	// Fields
	private MutableValueBase mImpl; // 0x10

	// Properties
	public EUGCMutableValueType ValueType { get; }

	// Methods

	// RVA: 0x77C4148 Offset: 0x77C4148 VA: 0x77C4148
	public EUGCMutableValueType get_ValueType() { }

	// RVA: 0x77BE4D4 Offset: 0x77BE4D4 VA: 0x77BE4D4
	public void .ctor() { }

	// RVA: 0x77C422C Offset: 0x77C422C VA: 0x77C422C
	public void .ctor(EUGCMutableValueType valueType) { }

	// RVA: 0x77BEEDC Offset: 0x77BEEDC VA: 0x77BEEDC
	public void .ctor(bool value) { }

	// RVA: 0x77BEF24 Offset: 0x77BEF24 VA: 0x77BEF24
	public void .ctor(int value) { }

	// RVA: 0x77BEFBC Offset: 0x77BEFBC VA: 0x77BEFBC
	public void .ctor(long value) { }

	// RVA: 0x77BEF6C Offset: 0x77BEF6C VA: 0x77BEF6C
	public void .ctor(float value) { }

	// RVA: 0x77BF004 Offset: 0x77BF004 VA: 0x77BF004
	public void .ctor(string value) { }

	// RVA: 0x77BF04C Offset: 0x77BF04C VA: 0x77BF04C
	public void .ctor(Vector2 value) { }

	// RVA: 0x77BF0A4 Offset: 0x77BF0A4 VA: 0x77BF0A4
	public void .ctor(Vector3 value) { }

	// RVA: 0x77BF10C Offset: 0x77BF10C VA: 0x77BF10C
	public void .ctor(Quaternion value) { }

	// RVA: 0x77C4268 Offset: 0x77C4268 VA: 0x77C4268
	private static MutableValueBase CreateImpl(EUGCMutableValueType valueType) { }

	// RVA: 0x77B98F8 Offset: 0x77B98F8 VA: 0x77B98F8 Slot: 4
	public EUGCMutableValueType GetValueType() { }

	[IDTag(9)]
	// RVA: 0x77C473C Offset: 0x77C473C VA: 0x77C473C
	public void SetValue(EUGCMutableValueType valueType, string value) { }

	[IDTag(10)]
	// RVA: 0x77C4AE8 Offset: 0x77C4AE8 VA: 0x77C4AE8
	public void SetValue(ODCPFJOCICM entityRepValue) { }

	[IDTag(0)]
	// RVA: 0x77B8CBC Offset: 0x77B8CBC VA: 0x77B8CBC
	public void SetValue(MutableValue value) { }

	[IDTag(1)]
	// RVA: 0x77BB47C Offset: 0x77BB47C VA: 0x77BB47C Slot: 5
	public void SetValue(bool value) { }

	[IDTag(2)]
	// RVA: 0x77BB690 Offset: 0x77BB690 VA: 0x77BB690 Slot: 6
	public void SetValue(int value) { }

	[IDTag(11)]
	// RVA: 0x77C4F3C Offset: 0x77C4F3C VA: 0x77C4F3C
	public void SetValue(uint value) { }

	[IDTag(3)]
	// RVA: 0x77BBAB8 Offset: 0x77BBAB8 VA: 0x77BBAB8 Slot: 7
	public void SetValue(long value) { }

	[IDTag(4)]
	// RVA: 0x77BB8A4 Offset: 0x77BB8A4 VA: 0x77BB8A4 Slot: 8
	public void SetValue(float value) { }

	[IDTag(5)]
	// RVA: 0x77BBCD8 Offset: 0x77BBCD8 VA: 0x77BBCD8 Slot: 9
	public void SetValue(string value) { }

	[IDTag(6)]
	// RVA: 0x77BBF2C Offset: 0x77BBF2C VA: 0x77BBF2C Slot: 10
	public void SetValue(Vector2 value) { }

	[IDTag(7)]
	// RVA: 0x77BC1B8 Offset: 0x77BC1B8 VA: 0x77BC1B8 Slot: 11
	public void SetValue(Vector3 value) { }

	[IDTag(8)]
	// RVA: 0x77BC478 Offset: 0x77BC478 VA: 0x77BC478 Slot: 12
	public void SetValue(Quaternion value) { }

	// RVA: 0x77B99DC Offset: 0x77B99DC VA: 0x77B99DC
	public bool GetBool() { }

	// RVA: 0x77B9BBC Offset: 0x77B9BBC VA: 0x77B9BBC
	public int GetInt() { }

	// RVA: 0x77B9D94 Offset: 0x77B9D94 VA: 0x77B9D94
	public long GetInt64() { }

	// RVA: 0x77B9F6C Offset: 0x77B9F6C VA: 0x77B9F6C
	public float GetFloat() { }

	// RVA: 0x77BA144 Offset: 0x77BA144 VA: 0x77BA144
	public string GetString() { }

	// RVA: 0x77BA358 Offset: 0x77BA358 VA: 0x77BA358
	public Vector2 GetVector2() { }

	// RVA: 0x77BA568 Offset: 0x77BA568 VA: 0x77BA568
	public Vector3 GetVector3() { }

	// RVA: 0x77BA780 Offset: 0x77BA780 VA: 0x77BA780
	public Quaternion GetQuaternion() { }

	// RVA: 0x77BAA6C Offset: 0x77BAA6C VA: 0x77BAA6C
	public MutableValue Clone() { }

	// RVA: 0x77C542C Offset: 0x77C542C VA: 0x77C542C Slot: 3
	public override string ToString() { }

	// RVA: 0x77C5574 Offset: 0x77C5574 VA: 0x77C5574 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x77C58EC Offset: 0x77C58EC VA: 0x77C58EC
	public string <>iFixBaseProxy_ToString() { }

	// RVA: 0x77C58F4 Offset: 0x77C58F4 VA: 0x77C58F4
	public bool <>iFixBaseProxy_Equals(object P0) { }
}
