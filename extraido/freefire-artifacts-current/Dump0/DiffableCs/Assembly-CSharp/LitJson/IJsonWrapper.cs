// Dll : Assembly-CSharp.dll
// Namespace: LitJson
public interface IJsonWrapper : IList, ICollection, IEnumerable, IOrderedDictionary, IDictionary // TypeDefIndex: 1310
{

	// Properties
	public abstract bool IsArray { get; }
	public abstract bool IsBoolean { get; }
	public abstract bool IsDouble { get; }
	public abstract bool IsInt { get; }
	public abstract bool IsLong { get; }
	public abstract bool IsObject { get; }
	public abstract bool IsString { get; }

	// Methods

	//  Slot: 0
	public abstract bool get_IsArray();

	//  Slot: 1
	public abstract bool get_IsBoolean();

	//  Slot: 2
	public abstract bool get_IsDouble();

	//  Slot: 3
	public abstract bool get_IsInt();

	//  Slot: 4
	public abstract bool get_IsLong();

	//  Slot: 5
	public abstract bool get_IsObject();

	//  Slot: 6
	public abstract bool get_IsString();

	//  Slot: 7
	public abstract bool GetBoolean();

	//  Slot: 8
	public abstract double GetDouble();

	//  Slot: 9
	public abstract int GetInt();

	//  Slot: 10
	public abstract JsonType GetJsonType();

	//  Slot: 11
	public abstract long GetLong();

	//  Slot: 12
	public abstract string GetString();

	//  Slot: 13
	public abstract void SetBoolean(bool val);

	//  Slot: 14
	public abstract void SetDouble(double val);

	//  Slot: 15
	public abstract void SetInt(int val);

	//  Slot: 16
	public abstract void SetJsonType(JsonType type);

	//  Slot: 17
	public abstract void SetLong(long val);

	//  Slot: 18
	public abstract void SetString(string val);

	//  Slot: 19
	public abstract string ToJson();

	//  Slot: 20
	public abstract void ToJson(JsonWriter writer);
}
