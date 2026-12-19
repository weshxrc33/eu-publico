// Dll : Assembly-CSharp.dll
// Namespace: UMA.Simple
public class AsyncLoadReq : IGetSetIndex // TypeDefIndex: 1175
{

	// Fields
	[CompilerGenerated]
	private int <Index>k__BackingField; // 0x10
	public bool IsSlot; // 0x14
	public int Hash; // 0x18
	public int Param; // 0x1C
	public uint Ticket; // 0x20
	public bool Cache; // 0x24
	public Action<uint, Object, AsyncLoadReq> Callback; // 0x28
	public Action<Object, uint> CallbackAssetTicket; // 0x30
	public Action<Object, uint, int> CallbackAssetTicketParam; // 0x38

	// Properties
	public int Index { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1BC4740 Offset: 0x1BC4740 VA: 0x1BC4740 Slot: 4
	public int get_Index() { }

	[CompilerGenerated]
	// RVA: 0x1BC4748 Offset: 0x1BC4748 VA: 0x1BC4748 Slot: 5
	public void set_Index(int value) { }

	// RVA: 0x1BC4750 Offset: 0x1BC4750 VA: 0x1BC4750
	public void OnAsyncCallback(uint ticket, bool success, Object asset) { }

	// RVA: 0x1BC4780 Offset: 0x1BC4780 VA: 0x1BC4780
	public void InvokeCallback(Object t) { }

	// RVA: 0x1BC47E8 Offset: 0x1BC47E8 VA: 0x1BC47E8 Slot: 3
	public override string ToString() { }

	// RVA: 0x1BC49F8 Offset: 0x1BC49F8 VA: 0x1BC49F8
	public void .ctor() { }
}
