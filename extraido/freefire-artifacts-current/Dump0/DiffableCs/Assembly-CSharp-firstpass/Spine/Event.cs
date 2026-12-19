// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class Event // TypeDefIndex: 41897
{

	// Fields
	internal readonly EventData data; // 0x10
	internal readonly float time; // 0x18
	internal int intValue; // 0x1C
	internal float floatValue; // 0x20
	internal string stringValue; // 0x28
	internal float volume; // 0x30
	internal float balance; // 0x34

	// Properties
	public EventData Data { get; }
	public float Time { get; }
	public int Int { get; set; }
	public float Float { get; set; }
	public string String { get; set; }
	public float Volume { get; set; }
	public float Balance { get; set; }

	// Methods

	// RVA: 0x1419504 Offset: 0x1419504 VA: 0x1419504
	public EventData get_Data() { }

	// RVA: 0x141950C Offset: 0x141950C VA: 0x141950C
	public float get_Time() { }

	// RVA: 0x1419514 Offset: 0x1419514 VA: 0x1419514
	public int get_Int() { }

	// RVA: 0x141951C Offset: 0x141951C VA: 0x141951C
	public void set_Int(int value) { }

	// RVA: 0x1419524 Offset: 0x1419524 VA: 0x1419524
	public float get_Float() { }

	// RVA: 0x141952C Offset: 0x141952C VA: 0x141952C
	public void set_Float(float value) { }

	// RVA: 0x1419534 Offset: 0x1419534 VA: 0x1419534
	public string get_String() { }

	// RVA: 0x141953C Offset: 0x141953C VA: 0x141953C
	public void set_String(string value) { }

	// RVA: 0x1419544 Offset: 0x1419544 VA: 0x1419544
	public float get_Volume() { }

	// RVA: 0x141954C Offset: 0x141954C VA: 0x141954C
	public void set_Volume(float value) { }

	// RVA: 0x1419554 Offset: 0x1419554 VA: 0x1419554
	public float get_Balance() { }

	// RVA: 0x141955C Offset: 0x141955C VA: 0x141955C
	public void set_Balance(float value) { }

	// RVA: 0x1419564 Offset: 0x1419564 VA: 0x1419564
	public void .ctor(float time, EventData data) { }

	// RVA: 0x1419608 Offset: 0x1419608 VA: 0x1419608 Slot: 3
	public override string ToString() { }
}
