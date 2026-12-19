// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public abstract class BaseCustomSerializedObject // TypeDefIndex: 32576
{

	// Methods

	// RVA: 0x5668C8C Offset: 0x5668C8C VA: 0x5668C8C
	protected void WriteJsonVector3(ref JsonWriter writer, Vector3 vector) { }

	// RVA: 0x5668730 Offset: 0x5668730 VA: 0x5668730
	protected Vector3 ReadJsonVector3(JsonData json_data) { }

	// RVA: 0x5669A84 Offset: 0x5669A84 VA: 0x5669A84
	protected void WriteJsonVector2(ref JsonWriter writer, Vector2 vector) { }

	// RVA: 0x5669BBC Offset: 0x5669BBC VA: 0x5669BBC
	protected Vector2 ReadJsonVector2(JsonData json_data) { }

	// RVA: 0x5669D10 Offset: 0x5669D10 VA: 0x5669D10
	protected void WriteJsonQuaternion(ref JsonWriter writer, Quaternion qua) { }

	// RVA: 0x5669EB8 Offset: 0x5669EB8 VA: 0x5669EB8
	protected Quaternion ReadJsonQuaternion(JsonData json_data) { }

	// RVA: 0x5667F28 Offset: 0x5667F28 VA: 0x5667F28
	protected Vector3 ReadBinaryVector(ref BinaryReader reader) { }

	// RVA: 0x5668254 Offset: 0x5668254 VA: 0x5668254
	protected void WriteBinaryVecter(ref BinaryWriter writer, Vector3 value) { }

	// RVA: 0x566A0A8 Offset: 0x566A0A8 VA: 0x566A0A8
	protected Quaternion ReadBinaryQuaternion(ref BinaryReader reader) { }

	// RVA: 0x566A1D4 Offset: 0x566A1D4 VA: 0x566A1D4
	protected void WriteBinaryVQuaternion(ref BinaryWriter writer, Quaternion value) { }

	// RVA: 0x5669234 Offset: 0x5669234 VA: 0x5669234
	public void BinaryRead(ref BinaryReader reader) { }

	// RVA: 0x566941C Offset: 0x566941C VA: 0x566941C
	public void BinaryWrite(ref BinaryWriter writer) { }

	// RVA: 0x5669734 Offset: 0x5669734 VA: 0x5669734
	public void JsonRead(JsonData json_data) { }

	// RVA: 0x5669928 Offset: 0x5669928 VA: 0x5669928
	public void JsonWrite(ref JsonWriter writer) { }

	// RVA: 0x5668E60 Offset: 0x5668E60 VA: 0x5668E60 Slot: 4
	protected virtual void OnBinaryRead(ref BinaryReader reader) { }

	// RVA: 0x5668F20 Offset: 0x5668F20 VA: 0x5668F20 Slot: 5
	protected virtual void OnBinaryWrite(ref BinaryWriter writer) { }

	//  Slot: 6
	protected abstract void OnJsonRead(JsonData json_data);

	//  Slot: 7
	protected abstract void OnJsonWrite(ref JsonWriter writer);

	// RVA: 0x5667B50 Offset: 0x5667B50 VA: 0x5667B50
	protected void .ctor() { }
}
