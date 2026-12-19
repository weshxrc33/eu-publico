// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class EventDispatcher // TypeDefIndex: 38693
{

	// Fields
	private Dictionary<int, EventDispatcher.VEventHandler> m_VEventDict; // 0x10
	private Dictionary<int, EventDispatcher.BEventHandler> m_BEventDict; // 0x18
	private Dictionary<int, EventDispatcher.UEventHandler> m_UEventDict; // 0x20
	private Dictionary<int, EventDispatcher.UlEventHandler> m_UlEventDict; // 0x28
	private Dictionary<int, EventDispatcher.FEventHandler> m_FEventDict; // 0x30
	private Dictionary<int, EventDispatcher.UUEventHandler> m_UUEventDict; // 0x38
	private Dictionary<int, EventDispatcher.IEventHandler> m_IEventDict; // 0x40
	private Dictionary<int, EventDispatcher.IIEventHandler> m_IIEventDict; // 0x48
	private Dictionary<int, EventDispatcher.SEventHandler> m_SEventDict; // 0x50
	private Dictionary<int, EventDispatcher.BtEventHandler> m_BtEventDict; // 0x58
	private Dictionary<int, EventDispatcher.UsEventHandler> m_UsEventDict; // 0x60
	private Dictionary<int, EventDispatcher.SbEventHandler> m_SbEventDict; // 0x68
	private Dictionary<int, EventDispatcher.UBEventHandler> m_UBEventDict; // 0x70
	private Dictionary<int, EventDispatcher.BUEventHandler> m_BUEventDict; // 0x78
	private Dictionary<int, EventDispatcher.IUEventHandler> m_IUEventDict; // 0x80
	private Dictionary<int, EventDispatcher.UIEventHandler> m_UIEventDict; // 0x88
	private Dictionary<int, EventDispatcher.IBEventHandler> m_IBEventDict; // 0x90
	private Dictionary<int, EventDispatcher.SBEventHandler> m_SBEventDict; // 0x98
	private Dictionary<int, EventDispatcher.BBEventHandler> m_BBEventDict; // 0xA0
	private Dictionary<int, EventDispatcher.UlBEventHandler> m_UlBEventDict; // 0xA8
	private Dictionary<int, EventDispatcher.IFEventHandler> m_IFEventDict; // 0xB0
	private Dictionary<int, EventDispatcher.FFEventHandler> m_FFEventDict; // 0xB8
	private Dictionary<int, EventDispatcher.FBEventHandler> m_FBEventDict; // 0xC0
	private Dictionary<int, EventDispatcher.SSEventHandler> m_SSEventDict; // 0xC8
	private Dictionary<int, EventDispatcher.ISEventHandler> m_ISEventDict; // 0xD0
	private Dictionary<int, EventDispatcher.SUEventHandler> m_SUEventDict; // 0xD8
	private Dictionary<int, EventDispatcher.UBtEventHandler> m_UBtEventDict; // 0xE0
	private Dictionary<int, EventDispatcher.UFEventHandler> m_UFEventDict; // 0xE8
	private Dictionary<int, EventDispatcher.UlIEventHandler> m_UlIEventDict; // 0xF0
	private Dictionary<int, EventDispatcher.SFEventHandler> m_SFEventDict; // 0xF8
	private Dictionary<int, EventDispatcher.UUlEventHandler> m_UUlEventDict; // 0x100
	private Dictionary<int, EventDispatcher.UsBEventHandler> m_UsBEventDict; // 0x108
	private Dictionary<int, EventDispatcher.BtBtEventHandler> m_BtBtEventDict; // 0x110
	private Dictionary<int, EventDispatcher.UsUsEventHandler> m_UsUsEventDict; // 0x118
	private Dictionary<int, EventDispatcher.UUsEventHandler> m_UUsEventDict; // 0x120
	private Dictionary<int, EventDispatcher.IBtEventHandler> m_IBtEventDict; // 0x128
	private Dictionary<int, EventDispatcher.FBtEventHandler> m_FBtEventDict; // 0x130
	private Dictionary<int, EventDispatcher.LUlEventHandler> m_LUlEventDict; // 0x138
	private Dictionary<int, Delegate> m_TEventDict; // 0x140

	// Methods

	// RVA: 0x7106960 Offset: 0x7106960 VA: 0x7106960
	public void .ctor() { }

	// RVA: -1 Offset: -1 Slot: 4
	public virtual void ClearTargetTypeEventHandler<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7946414 Offset: 0x7946414 VA: 0x7946414
	|-EventDispatcher.ClearTargetTypeEventHandler<object>
	|
	|-RVA: 0x7947270 Offset: 0x7947270 VA: 0x7947270
	|-EventDispatcher.ClearTargetTypeEventHandler<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	private void ClearTargetTypeHandler<T, Target>(Dictionary<int, T> handlerListDict, Action<int, Delegate> doRmove) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7948794 Offset: 0x7948794 VA: 0x7948794
	|-EventDispatcher.ClearTargetTypeHandler<object, object>
	|
	|-RVA: 0x7948B34 Offset: 0x7948B34 VA: 0x7948B34
	|-EventDispatcher.ClearTargetTypeHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	// RVA: 0x710754C Offset: 0x710754C VA: 0x710754C Slot: 5
	public virtual void DispatchVEvent(EventID eventID) { }

	// RVA: 0x71075DC Offset: 0x71075DC VA: 0x71075DC Slot: 6
	public virtual void DispatchFEvent(EventID eventID, float data) { }

	// RVA: 0x710767C Offset: 0x710767C VA: 0x710767C Slot: 7
	public virtual void DispatchBEvent(EventID eventID, bool data) { }

	// RVA: 0x7107714 Offset: 0x7107714 VA: 0x7107714 Slot: 8
	public virtual void DispatchUEvent(EventID eventID, uint data) { }

	// RVA: 0x71077AC Offset: 0x71077AC VA: 0x71077AC Slot: 9
	public virtual void DispatchUlEvent(EventID eventId, ulong data) { }

	// RVA: 0x7107844 Offset: 0x7107844 VA: 0x7107844 Slot: 10
	public virtual void DispatchUEvent(EventID eventID, uint data0, uint data1) { }

	// RVA: 0x71078EC Offset: 0x71078EC VA: 0x71078EC Slot: 11
	public virtual void DispatchIEvent(EventID eventID, int data) { }

	// RVA: 0x7107984 Offset: 0x7107984 VA: 0x7107984 Slot: 12
	public virtual void DispatchIIEvent(EventID eventID, int data0, int data1) { }

	// RVA: 0x7107A2C Offset: 0x7107A2C VA: 0x7107A2C Slot: 13
	public virtual void RegisterVEvent(EventID eventID, EventDispatcher.VEventHandler eventHandler) { }

	// RVA: 0x7107B24 Offset: 0x7107B24 VA: 0x7107B24 Slot: 14
	public virtual void RegisterFEvent(EventID eventID, EventDispatcher.FEventHandler eventHandler) { }

	// RVA: 0x7107C1C Offset: 0x7107C1C VA: 0x7107C1C Slot: 15
	public virtual void RegisterEvent(EventID eventID, EventDispatcher.BEventHandler eventHandler) { }

	// RVA: 0x7107D14 Offset: 0x7107D14 VA: 0x7107D14 Slot: 16
	public virtual void RegisterEvent(EventID eventID, EventDispatcher.UEventHandler eventHandler) { }

	// RVA: 0x7107E0C Offset: 0x7107E0C VA: 0x7107E0C Slot: 17
	public virtual void RegisterEvent(EventID eventID, EventDispatcher.UlEventHandler eventHandler) { }

	// RVA: 0x7107F04 Offset: 0x7107F04 VA: 0x7107F04 Slot: 18
	public virtual void RegisterEvent(EventID eventID, EventDispatcher.UUEventHandler eventHandler) { }

	// RVA: 0x7107FFC Offset: 0x7107FFC VA: 0x7107FFC Slot: 19
	public virtual void RegisterEvent(EventID eventID, EventDispatcher.IEventHandler eventHandler) { }

	// RVA: 0x71080F4 Offset: 0x71080F4 VA: 0x71080F4 Slot: 20
	public virtual void RegisterEvent(EventID eventID, EventDispatcher.IIEventHandler eventHandler) { }

	// RVA: 0x71081EC Offset: 0x71081EC VA: 0x71081EC Slot: 21
	public virtual void UnRegisterFEvent(EventID eventID, EventDispatcher.FEventHandler eventHandler) { }

	// RVA: 0x7108314 Offset: 0x7108314 VA: 0x7108314 Slot: 22
	public virtual void UnRegisterVEvent(EventID eventID, EventDispatcher.VEventHandler eventHandler) { }

	// RVA: 0x710843C Offset: 0x710843C VA: 0x710843C Slot: 23
	public virtual void UnRegisterEvent(EventID eventID, EventDispatcher.BEventHandler eventHandler) { }

	// RVA: 0x7108564 Offset: 0x7108564 VA: 0x7108564 Slot: 24
	public virtual void UnRegisterEvent(EventID eventID, EventDispatcher.UEventHandler eventHandler) { }

	// RVA: 0x710868C Offset: 0x710868C VA: 0x710868C Slot: 25
	public virtual void UnRegisterEvent(EventID eventID, EventDispatcher.UlEventHandler eventHandler) { }

	// RVA: 0x71087B4 Offset: 0x71087B4 VA: 0x71087B4 Slot: 26
	public virtual void UnRegisterEvent(EventID eventID, EventDispatcher.UUEventHandler eventHandler) { }

	// RVA: 0x71088DC Offset: 0x71088DC VA: 0x71088DC Slot: 27
	public virtual void UnRegisterEvent(EventID eventID, EventDispatcher.IEventHandler eventHandler) { }

	// RVA: 0x7108A04 Offset: 0x7108A04 VA: 0x7108A04 Slot: 28
	public virtual void UnRegisterEvent(EventID eventID, EventDispatcher.IIEventHandler eventHandler) { }

	// RVA: 0x7108B2C Offset: 0x7108B2C VA: 0x7108B2C Slot: 29
	public virtual void RegisterBEvent(EventID eventID, EventDispatcher.BEventHandler eventHandler) { }

	// RVA: 0x7108B98 Offset: 0x7108B98 VA: 0x7108B98 Slot: 30
	public virtual void UnRegisterBEvent(EventID eventID, EventDispatcher.BEventHandler eventHandler) { }

	// RVA: 0x7108C04 Offset: 0x7108C04 VA: 0x7108C04 Slot: 31
	public virtual void RegisterUEvent(EventID eventID, EventDispatcher.UEventHandler eventHandler) { }

	// RVA: 0x7108C70 Offset: 0x7108C70 VA: 0x7108C70 Slot: 32
	public virtual void UnRegisterUEvent(EventID eventID, EventDispatcher.UEventHandler eventHandler) { }

	// RVA: 0x7108CDC Offset: 0x7108CDC VA: 0x7108CDC Slot: 33
	public virtual void RegisterUlEvent(EventID eventID, EventDispatcher.UlEventHandler eventHandler) { }

	// RVA: 0x7108D48 Offset: 0x7108D48 VA: 0x7108D48 Slot: 34
	public virtual void UnRegisterUlEvent(EventID eventID, EventDispatcher.UlEventHandler eventHandler) { }

	// RVA: 0x7108DB4 Offset: 0x7108DB4 VA: 0x7108DB4 Slot: 35
	public virtual void RegisterIEvent(EventID eventID, EventDispatcher.IEventHandler eventHandler) { }

	// RVA: 0x7108E20 Offset: 0x7108E20 VA: 0x7108E20 Slot: 36
	public virtual void UnRegisterIEvent(EventID eventID, EventDispatcher.IEventHandler eventHandler) { }

	// RVA: 0x7108E8C Offset: 0x7108E8C VA: 0x7108E8C Slot: 37
	public virtual void RegisterUUEvent(EventID eventID, EventDispatcher.UUEventHandler eventHandler) { }

	// RVA: 0x7108EF8 Offset: 0x7108EF8 VA: 0x7108EF8 Slot: 38
	public virtual void UnRegisterUUEvent(EventID eventID, EventDispatcher.UUEventHandler eventHandler) { }

	// RVA: 0x7108F64 Offset: 0x7108F64 VA: 0x7108F64 Slot: 39
	public virtual void RegisterIIEvent(EventID eventID, EventDispatcher.IIEventHandler eventHandler) { }

	// RVA: 0x7108FD0 Offset: 0x7108FD0 VA: 0x7108FD0 Slot: 40
	public virtual void UnRegisterIIEvent(EventID eventID, EventDispatcher.IIEventHandler eventHandler) { }

	// RVA: -1 Offset: -1
	private static void RegisterHandlerInternal<TH>(Dictionary<int, TH> dict, EventID eventID, TH eventHandler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7949328 Offset: 0x7949328 VA: 0x7949328
	|-EventDispatcher.RegisterHandlerInternal<object>
	*/

	// RVA: -1 Offset: -1
	private static void UnRegisterHandlerInternal<TH>(Dictionary<int, TH> dict, EventID eventID, TH eventHandler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7949818 Offset: 0x7949818 VA: 0x7949818
	|-EventDispatcher.UnRegisterHandlerInternal<object>
	*/

	// RVA: 0x710903C Offset: 0x710903C VA: 0x710903C Slot: 41
	public virtual void DispatchSEvent(EventID eventID, string data) { }

	// RVA: 0x71090D4 Offset: 0x71090D4 VA: 0x71090D4 Slot: 42
	public virtual void DispatchBtEvent(EventID eventID, byte data) { }

	// RVA: 0x710916C Offset: 0x710916C VA: 0x710916C Slot: 43
	public virtual void DispatchUsEvent(EventID eventID, ushort data) { }

	// RVA: 0x7109204 Offset: 0x7109204 VA: 0x7109204 Slot: 44
	public virtual void DispatchSbEvent(EventID eventID, sbyte data) { }

	// RVA: 0x710929C Offset: 0x710929C VA: 0x710929C Slot: 45
	public virtual void DispatchUBEvent(EventID eventID, uint data0, bool data1) { }

	// RVA: 0x7109344 Offset: 0x7109344 VA: 0x7109344 Slot: 46
	public virtual void DispatchIUEvent(EventID eventID, int data0, uint data1) { }

	// RVA: 0x71093EC Offset: 0x71093EC VA: 0x71093EC Slot: 47
	public virtual void DispatchBUEvent(EventID eventID, bool data0, uint data1) { }

	// RVA: 0x7109494 Offset: 0x7109494 VA: 0x7109494 Slot: 48
	public virtual void DispatchUIEvent(EventID eventID, uint data0, int data1) { }

	// RVA: 0x710953C Offset: 0x710953C VA: 0x710953C Slot: 49
	public virtual void DispatchIBEvent(EventID eventID, int data0, bool data1) { }

	// RVA: 0x71095E4 Offset: 0x71095E4 VA: 0x71095E4 Slot: 50
	public virtual void DispatchSBEvent(EventID eventID, string data0, bool data1) { }

	// RVA: 0x710968C Offset: 0x710968C VA: 0x710968C Slot: 51
	public virtual void DispatchBBEvent(EventID eventID, bool data0, bool data1) { }

	// RVA: 0x7109734 Offset: 0x7109734 VA: 0x7109734 Slot: 52
	public virtual void DispatchUlBEvent(EventID eventID, ulong data0, bool data1) { }

	// RVA: 0x71097DC Offset: 0x71097DC VA: 0x71097DC Slot: 53
	public virtual void DispatchIFEvent(EventID eventID, int data0, float data1) { }

	// RVA: 0x7109884 Offset: 0x7109884 VA: 0x7109884 Slot: 54
	public virtual void DispatchFFEvent(EventID eventID, float data0, float data1) { }

	// RVA: 0x710992C Offset: 0x710992C VA: 0x710992C Slot: 55
	public virtual void DispatchFBEvent(EventID eventID, float data0, bool data1) { }

	// RVA: 0x71099D4 Offset: 0x71099D4 VA: 0x71099D4 Slot: 56
	public virtual void DispatchSSEvent(EventID eventID, string data0, string data1) { }

	// RVA: 0x7109A7C Offset: 0x7109A7C VA: 0x7109A7C Slot: 57
	public virtual void DispatchISEvent(EventID eventID, int data0, string data1) { }

	// RVA: 0x7109B24 Offset: 0x7109B24 VA: 0x7109B24 Slot: 58
	public virtual void DispatchSUEvent(EventID eventID, string data0, uint data1) { }

	// RVA: 0x7109BCC Offset: 0x7109BCC VA: 0x7109BCC Slot: 59
	public virtual void DispatchUBtEvent(EventID eventID, uint data0, byte data1) { }

	// RVA: 0x7109C74 Offset: 0x7109C74 VA: 0x7109C74 Slot: 60
	public virtual void DispatchUFEvent(EventID eventID, uint data0, float data1) { }

	// RVA: 0x7109D1C Offset: 0x7109D1C VA: 0x7109D1C Slot: 61
	public virtual void DispatchUlIEvent(EventID eventID, ulong data0, int data1) { }

	// RVA: 0x7109DC4 Offset: 0x7109DC4 VA: 0x7109DC4 Slot: 62
	public virtual void DispatchSFEvent(EventID eventID, string data0, float data1) { }

	// RVA: 0x7109E6C Offset: 0x7109E6C VA: 0x7109E6C Slot: 63
	public virtual void DispatchUUlEvent(EventID eventID, uint data0, ulong data1) { }

	// RVA: 0x7109F14 Offset: 0x7109F14 VA: 0x7109F14 Slot: 64
	public virtual void DispatchUsBEvent(EventID eventID, ushort data0, bool data1) { }

	// RVA: 0x7109FBC Offset: 0x7109FBC VA: 0x7109FBC Slot: 65
	public virtual void DispatchBtBtEvent(EventID eventID, byte data0, byte data1) { }

	// RVA: 0x710A064 Offset: 0x710A064 VA: 0x710A064 Slot: 66
	public virtual void DispatchUsUsEvent(EventID eventID, ushort data0, ushort data1) { }

	// RVA: 0x710A10C Offset: 0x710A10C VA: 0x710A10C Slot: 67
	public virtual void DispatchUUsEvent(EventID eventID, uint data0, ushort data1) { }

	// RVA: 0x710A1B4 Offset: 0x710A1B4 VA: 0x710A1B4 Slot: 68
	public virtual void DispatchIBtEvent(EventID eventID, int data0, byte data1) { }

	// RVA: 0x710A25C Offset: 0x710A25C VA: 0x710A25C Slot: 69
	public virtual void DispatchFBtEvent(EventID eventID, float data0, byte data1) { }

	// RVA: 0x710A304 Offset: 0x710A304 VA: 0x710A304 Slot: 70
	public virtual void DispatchLUlEvent(EventID eventID, long data0, ulong data1) { }

	// RVA: 0x710A3AC Offset: 0x710A3AC VA: 0x710A3AC Slot: 71
	public virtual void RegisterSEvent(EventID eventID, EventDispatcher.SEventHandler eventHandler) { }

	// RVA: 0x710A418 Offset: 0x710A418 VA: 0x710A418 Slot: 72
	public virtual void UnRegisterSEvent(EventID eventID, EventDispatcher.SEventHandler eventHandler) { }

	// RVA: 0x710A484 Offset: 0x710A484 VA: 0x710A484 Slot: 73
	public virtual void RegisterBtEvent(EventID eventID, EventDispatcher.BtEventHandler eventHandler) { }

	// RVA: 0x710A4F0 Offset: 0x710A4F0 VA: 0x710A4F0 Slot: 74
	public virtual void UnRegisterBtEvent(EventID eventID, EventDispatcher.BtEventHandler eventHandler) { }

	// RVA: 0x710A55C Offset: 0x710A55C VA: 0x710A55C Slot: 75
	public virtual void RegisterUsEvent(EventID eventID, EventDispatcher.UsEventHandler eventHandler) { }

	// RVA: 0x710A5C8 Offset: 0x710A5C8 VA: 0x710A5C8 Slot: 76
	public virtual void UnRegisterUsEvent(EventID eventID, EventDispatcher.UsEventHandler eventHandler) { }

	// RVA: 0x710A634 Offset: 0x710A634 VA: 0x710A634 Slot: 77
	public virtual void RegisterSbEvent(EventID eventID, EventDispatcher.SbEventHandler eventHandler) { }

	// RVA: 0x710A6A0 Offset: 0x710A6A0 VA: 0x710A6A0 Slot: 78
	public virtual void UnRegisterSbEvent(EventID eventID, EventDispatcher.SbEventHandler eventHandler) { }

	// RVA: 0x710A70C Offset: 0x710A70C VA: 0x710A70C Slot: 79
	public virtual void RegisterUBEvent(EventID eventID, EventDispatcher.UBEventHandler eventHandler) { }

	// RVA: 0x710A778 Offset: 0x710A778 VA: 0x710A778 Slot: 80
	public virtual void UnRegisterUBEvent(EventID eventID, EventDispatcher.UBEventHandler eventHandler) { }

	// RVA: 0x710A7E4 Offset: 0x710A7E4 VA: 0x710A7E4 Slot: 81
	public virtual void RegisterIUEvent(EventID eventID, EventDispatcher.IUEventHandler eventHandler) { }

	// RVA: 0x710A850 Offset: 0x710A850 VA: 0x710A850 Slot: 82
	public virtual void UnRegisterIUEvent(EventID eventID, EventDispatcher.IUEventHandler eventHandler) { }

	// RVA: 0x710A8BC Offset: 0x710A8BC VA: 0x710A8BC Slot: 83
	public virtual void RegisterBUEvent(EventID eventID, EventDispatcher.BUEventHandler eventHandler) { }

	// RVA: 0x710A928 Offset: 0x710A928 VA: 0x710A928 Slot: 84
	public virtual void UnRegisterBUEvent(EventID eventID, EventDispatcher.BUEventHandler eventHandler) { }

	// RVA: 0x710A994 Offset: 0x710A994 VA: 0x710A994 Slot: 85
	public virtual void RegisterUIEvent(EventID eventID, EventDispatcher.UIEventHandler eventHandler) { }

	// RVA: 0x710AA00 Offset: 0x710AA00 VA: 0x710AA00 Slot: 86
	public virtual void UnRegisterUIEvent(EventID eventID, EventDispatcher.UIEventHandler eventHandler) { }

	// RVA: 0x710AA6C Offset: 0x710AA6C VA: 0x710AA6C Slot: 87
	public virtual void RegisterIBEvent(EventID eventID, EventDispatcher.IBEventHandler eventHandler) { }

	// RVA: 0x710AAD8 Offset: 0x710AAD8 VA: 0x710AAD8 Slot: 88
	public virtual void UnRegisterIBEvent(EventID eventID, EventDispatcher.IBEventHandler eventHandler) { }

	// RVA: 0x710AB44 Offset: 0x710AB44 VA: 0x710AB44 Slot: 89
	public virtual void RegisterSBEvent(EventID eventID, EventDispatcher.SBEventHandler eventHandler) { }

	// RVA: 0x710ABB0 Offset: 0x710ABB0 VA: 0x710ABB0 Slot: 90
	public virtual void UnRegisterSBEvent(EventID eventID, EventDispatcher.SBEventHandler eventHandler) { }

	// RVA: 0x710AC1C Offset: 0x710AC1C VA: 0x710AC1C Slot: 91
	public virtual void RegisterBBEvent(EventID eventID, EventDispatcher.BBEventHandler eventHandler) { }

	// RVA: 0x710AC88 Offset: 0x710AC88 VA: 0x710AC88 Slot: 92
	public virtual void UnRegisterBBEvent(EventID eventID, EventDispatcher.BBEventHandler eventHandler) { }

	// RVA: 0x710ACF4 Offset: 0x710ACF4 VA: 0x710ACF4 Slot: 93
	public virtual void RegisterUlBEvent(EventID eventID, EventDispatcher.UlBEventHandler eventHandler) { }

	// RVA: 0x710AD60 Offset: 0x710AD60 VA: 0x710AD60 Slot: 94
	public virtual void UnRegisterUlBEvent(EventID eventID, EventDispatcher.UlBEventHandler eventHandler) { }

	// RVA: 0x710ADCC Offset: 0x710ADCC VA: 0x710ADCC Slot: 95
	public virtual void RegisterIFEvent(EventID eventID, EventDispatcher.IFEventHandler eventHandler) { }

	// RVA: 0x710AE38 Offset: 0x710AE38 VA: 0x710AE38 Slot: 96
	public virtual void UnRegisterIFEvent(EventID eventID, EventDispatcher.IFEventHandler eventHandler) { }

	// RVA: 0x710AEA4 Offset: 0x710AEA4 VA: 0x710AEA4 Slot: 97
	public virtual void RegisterFFEvent(EventID eventID, EventDispatcher.FFEventHandler eventHandler) { }

	// RVA: 0x710AF10 Offset: 0x710AF10 VA: 0x710AF10 Slot: 98
	public virtual void UnRegisterFFEvent(EventID eventID, EventDispatcher.FFEventHandler eventHandler) { }

	// RVA: 0x710AF7C Offset: 0x710AF7C VA: 0x710AF7C Slot: 99
	public virtual void RegisterFBEvent(EventID eventID, EventDispatcher.FBEventHandler eventHandler) { }

	// RVA: 0x710AFE8 Offset: 0x710AFE8 VA: 0x710AFE8 Slot: 100
	public virtual void UnRegisterFBEvent(EventID eventID, EventDispatcher.FBEventHandler eventHandler) { }

	// RVA: 0x710B054 Offset: 0x710B054 VA: 0x710B054 Slot: 101
	public virtual void RegisterSSEvent(EventID eventID, EventDispatcher.SSEventHandler eventHandler) { }

	// RVA: 0x710B0C0 Offset: 0x710B0C0 VA: 0x710B0C0 Slot: 102
	public virtual void UnRegisterSSEvent(EventID eventID, EventDispatcher.SSEventHandler eventHandler) { }

	// RVA: 0x710B12C Offset: 0x710B12C VA: 0x710B12C Slot: 103
	public virtual void RegisterISEvent(EventID eventID, EventDispatcher.ISEventHandler eventHandler) { }

	// RVA: 0x710B198 Offset: 0x710B198 VA: 0x710B198 Slot: 104
	public virtual void UnRegisterISEvent(EventID eventID, EventDispatcher.ISEventHandler eventHandler) { }

	// RVA: 0x710B204 Offset: 0x710B204 VA: 0x710B204 Slot: 105
	public virtual void RegisterSUEvent(EventID eventID, EventDispatcher.SUEventHandler eventHandler) { }

	// RVA: 0x710B270 Offset: 0x710B270 VA: 0x710B270 Slot: 106
	public virtual void UnRegisterSUEvent(EventID eventID, EventDispatcher.SUEventHandler eventHandler) { }

	// RVA: 0x710B2DC Offset: 0x710B2DC VA: 0x710B2DC Slot: 107
	public virtual void RegisterUBtEvent(EventID eventID, EventDispatcher.UBtEventHandler eventHandler) { }

	// RVA: 0x710B348 Offset: 0x710B348 VA: 0x710B348 Slot: 108
	public virtual void UnRegisterUBtEvent(EventID eventID, EventDispatcher.UBtEventHandler eventHandler) { }

	// RVA: 0x710B3B4 Offset: 0x710B3B4 VA: 0x710B3B4 Slot: 109
	public virtual void RegisterUFEvent(EventID eventID, EventDispatcher.UFEventHandler eventHandler) { }

	// RVA: 0x710B420 Offset: 0x710B420 VA: 0x710B420 Slot: 110
	public virtual void UnRegisterUFEvent(EventID eventID, EventDispatcher.UFEventHandler eventHandler) { }

	// RVA: 0x710B48C Offset: 0x710B48C VA: 0x710B48C Slot: 111
	public virtual void RegisterUlIEvent(EventID eventID, EventDispatcher.UlIEventHandler eventHandler) { }

	// RVA: 0x710B4F8 Offset: 0x710B4F8 VA: 0x710B4F8 Slot: 112
	public virtual void UnRegisterUlIEvent(EventID eventID, EventDispatcher.UlIEventHandler eventHandler) { }

	// RVA: 0x710B564 Offset: 0x710B564 VA: 0x710B564 Slot: 113
	public virtual void RegisterSFEvent(EventID eventID, EventDispatcher.SFEventHandler eventHandler) { }

	// RVA: 0x710B5D0 Offset: 0x710B5D0 VA: 0x710B5D0 Slot: 114
	public virtual void UnRegisterSFEvent(EventID eventID, EventDispatcher.SFEventHandler eventHandler) { }

	// RVA: 0x710B63C Offset: 0x710B63C VA: 0x710B63C Slot: 115
	public virtual void RegisterUUlEvent(EventID eventID, EventDispatcher.UUlEventHandler eventHandler) { }

	// RVA: 0x710B6A8 Offset: 0x710B6A8 VA: 0x710B6A8 Slot: 116
	public virtual void UnRegisterUUlEvent(EventID eventID, EventDispatcher.UUlEventHandler eventHandler) { }

	// RVA: 0x710B714 Offset: 0x710B714 VA: 0x710B714 Slot: 117
	public virtual void RegisterUsBEvent(EventID eventID, EventDispatcher.UsBEventHandler eventHandler) { }

	// RVA: 0x710B780 Offset: 0x710B780 VA: 0x710B780 Slot: 118
	public virtual void UnRegisterUsBEvent(EventID eventID, EventDispatcher.UsBEventHandler eventHandler) { }

	// RVA: 0x710B7EC Offset: 0x710B7EC VA: 0x710B7EC Slot: 119
	public virtual void RegisterBtBtEvent(EventID eventID, EventDispatcher.BtBtEventHandler eventHandler) { }

	// RVA: 0x710B858 Offset: 0x710B858 VA: 0x710B858 Slot: 120
	public virtual void UnRegisterBtBtEvent(EventID eventID, EventDispatcher.BtBtEventHandler eventHandler) { }

	// RVA: 0x710B8C4 Offset: 0x710B8C4 VA: 0x710B8C4 Slot: 121
	public virtual void RegisterUsUsEvent(EventID eventID, EventDispatcher.UsUsEventHandler eventHandler) { }

	// RVA: 0x710B930 Offset: 0x710B930 VA: 0x710B930 Slot: 122
	public virtual void UnRegisterUsUsEvent(EventID eventID, EventDispatcher.UsUsEventHandler eventHandler) { }

	// RVA: 0x710B99C Offset: 0x710B99C VA: 0x710B99C Slot: 123
	public virtual void RegisterUUsEvent(EventID eventID, EventDispatcher.UUsEventHandler eventHandler) { }

	// RVA: 0x710BA08 Offset: 0x710BA08 VA: 0x710BA08 Slot: 124
	public virtual void UnRegisterUUsEvent(EventID eventID, EventDispatcher.UUsEventHandler eventHandler) { }

	// RVA: 0x710BA74 Offset: 0x710BA74 VA: 0x710BA74 Slot: 125
	public virtual void RegisterIBtEvent(EventID eventID, EventDispatcher.IBtEventHandler eventHandler) { }

	// RVA: 0x710BAE0 Offset: 0x710BAE0 VA: 0x710BAE0 Slot: 126
	public virtual void UnRegisterIBtEvent(EventID eventID, EventDispatcher.IBtEventHandler eventHandler) { }

	// RVA: 0x710BB4C Offset: 0x710BB4C VA: 0x710BB4C Slot: 127
	public virtual void RegisterFBtEvent(EventID eventID, EventDispatcher.FBtEventHandler eventHandler) { }

	// RVA: 0x710BBB8 Offset: 0x710BBB8 VA: 0x710BBB8 Slot: 128
	public virtual void UnRegisterFBtEvent(EventID eventID, EventDispatcher.FBtEventHandler eventHandler) { }

	// RVA: 0x710BC24 Offset: 0x710BC24 VA: 0x710BC24 Slot: 129
	public virtual void RegisterLUlEvent(EventID eventID, EventDispatcher.LUlEventHandler eventHandler) { }

	// RVA: 0x710BC90 Offset: 0x710BC90 VA: 0x710BC90 Slot: 130
	public virtual void UnRegisterLUlEvent(EventID eventID, EventDispatcher.LUlEventHandler eventHandler) { }

	// RVA: -1 Offset: -1 Slot: 131
	public virtual void DispatchTEvent<T>(EventID eventID, T ctx) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7948FBC Offset: 0x7948FBC VA: 0x7948FBC
	|-EventDispatcher.DispatchTEvent<object>
	*/

	// RVA: -1 Offset: -1 Slot: 132
	public virtual void RegisterTEvent<T>(EventID eventID, EventDispatcher.TEventHandler<T> eventHandler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7949490 Offset: 0x7949490 VA: 0x7949490
	|-EventDispatcher.RegisterTEvent<object>
	*/

	// RVA: -1 Offset: -1 Slot: 133
	public virtual void UnRegisterTEvent<T>(EventID eventID, EventDispatcher.TEventHandler<T> eventHandler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7949998 Offset: 0x7949998 VA: 0x7949998
	|-EventDispatcher.UnRegisterTEvent<object>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_0<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7941CC4 Offset: 0x7941CC4 VA: 0x7941CC4
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_0<object>
	|
	|-RVA: 0x7941DB0 Offset: 0x7941DB0 VA: 0x7941DB0
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_0<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_1<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7941E9C Offset: 0x7941E9C VA: 0x7941E9C
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_1<object>
	|
	|-RVA: 0x7941F88 Offset: 0x7941F88 VA: 0x7941F88
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_1<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_2<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79432E4 Offset: 0x79432E4 VA: 0x79432E4
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_2<object>
	|
	|-RVA: 0x79433D0 Offset: 0x79433D0 VA: 0x79433D0
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_2<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_3<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794472C Offset: 0x794472C VA: 0x794472C
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_3<object>
	|
	|-RVA: 0x7944818 Offset: 0x7944818 VA: 0x7944818
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_3<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_4<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7945904 Offset: 0x7945904 VA: 0x7945904
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_4<object>
	|
	|-RVA: 0x79459F0 Offset: 0x79459F0 VA: 0x79459F0
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_4<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_5<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7945ADC Offset: 0x7945ADC VA: 0x7945ADC
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_5<object>
	|
	|-RVA: 0x7945BC8 Offset: 0x7945BC8 VA: 0x7945BC8
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_5<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_6<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7945CB4 Offset: 0x7945CB4 VA: 0x7945CB4
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_6<object>
	|
	|-RVA: 0x7945DA0 Offset: 0x7945DA0 VA: 0x7945DA0
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_6<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_7<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7945E8C Offset: 0x7945E8C VA: 0x7945E8C
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_7<object>
	|
	|-RVA: 0x7945F78 Offset: 0x7945F78 VA: 0x7945F78
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_7<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_8<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7946064 Offset: 0x7946064 VA: 0x7946064
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_8<object>
	|
	|-RVA: 0x7946150 Offset: 0x7946150 VA: 0x7946150
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_8<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_9<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794623C Offset: 0x794623C VA: 0x794623C
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_9<object>
	|
	|-RVA: 0x7946328 Offset: 0x7946328 VA: 0x7946328
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_9<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_10<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7942074 Offset: 0x7942074 VA: 0x7942074
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_10<object>
	|
	|-RVA: 0x7942160 Offset: 0x7942160 VA: 0x7942160
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_10<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_11<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794224C Offset: 0x794224C VA: 0x794224C
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_11<object>
	|
	|-RVA: 0x7942338 Offset: 0x7942338 VA: 0x7942338
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_11<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_12<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7942424 Offset: 0x7942424 VA: 0x7942424
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_12<object>
	|
	|-RVA: 0x7942510 Offset: 0x7942510 VA: 0x7942510
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_12<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_13<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79425FC Offset: 0x79425FC VA: 0x79425FC
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_13<object>
	|
	|-RVA: 0x79426E8 Offset: 0x79426E8 VA: 0x79426E8
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_13<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_14<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79427D4 Offset: 0x79427D4 VA: 0x79427D4
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_14<object>
	|
	|-RVA: 0x79428C0 Offset: 0x79428C0 VA: 0x79428C0
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_14<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_15<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79429AC Offset: 0x79429AC VA: 0x79429AC
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_15<object>
	|
	|-RVA: 0x7942A98 Offset: 0x7942A98 VA: 0x7942A98
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_15<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_16<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7942B84 Offset: 0x7942B84 VA: 0x7942B84
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_16<object>
	|
	|-RVA: 0x7942C70 Offset: 0x7942C70 VA: 0x7942C70
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_16<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_17<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7942D5C Offset: 0x7942D5C VA: 0x7942D5C
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_17<object>
	|
	|-RVA: 0x7942E48 Offset: 0x7942E48 VA: 0x7942E48
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_17<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_18<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7942F34 Offset: 0x7942F34 VA: 0x7942F34
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_18<object>
	|
	|-RVA: 0x7943020 Offset: 0x7943020 VA: 0x7943020
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_18<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_19<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794310C Offset: 0x794310C VA: 0x794310C
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_19<object>
	|
	|-RVA: 0x79431F8 Offset: 0x79431F8 VA: 0x79431F8
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_19<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_20<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79434BC Offset: 0x79434BC VA: 0x79434BC
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_20<object>
	|
	|-RVA: 0x79435A8 Offset: 0x79435A8 VA: 0x79435A8
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_20<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_21<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7943694 Offset: 0x7943694 VA: 0x7943694
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_21<object>
	|
	|-RVA: 0x7943780 Offset: 0x7943780 VA: 0x7943780
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_21<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_22<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794386C Offset: 0x794386C VA: 0x794386C
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_22<object>
	|
	|-RVA: 0x7943958 Offset: 0x7943958 VA: 0x7943958
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_22<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_23<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7943A44 Offset: 0x7943A44 VA: 0x7943A44
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_23<object>
	|
	|-RVA: 0x7943B30 Offset: 0x7943B30 VA: 0x7943B30
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_23<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_24<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7943C1C Offset: 0x7943C1C VA: 0x7943C1C
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_24<object>
	|
	|-RVA: 0x7943D08 Offset: 0x7943D08 VA: 0x7943D08
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_24<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_25<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7943DF4 Offset: 0x7943DF4 VA: 0x7943DF4
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_25<object>
	|
	|-RVA: 0x7943EE0 Offset: 0x7943EE0 VA: 0x7943EE0
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_25<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_26<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7943FCC Offset: 0x7943FCC VA: 0x7943FCC
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_26<object>
	|
	|-RVA: 0x79440B8 Offset: 0x79440B8 VA: 0x79440B8
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_26<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_27<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79441A4 Offset: 0x79441A4 VA: 0x79441A4
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_27<object>
	|
	|-RVA: 0x7944290 Offset: 0x7944290 VA: 0x7944290
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_27<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_28<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794437C Offset: 0x794437C VA: 0x794437C
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_28<object>
	|
	|-RVA: 0x7944468 Offset: 0x7944468 VA: 0x7944468
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_28<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_29<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7944554 Offset: 0x7944554 VA: 0x7944554
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_29<object>
	|
	|-RVA: 0x7944640 Offset: 0x7944640 VA: 0x7944640
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_29<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_30<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7944904 Offset: 0x7944904 VA: 0x7944904
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_30<object>
	|
	|-RVA: 0x79449F0 Offset: 0x79449F0 VA: 0x79449F0
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_30<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_31<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7944ADC Offset: 0x7944ADC VA: 0x7944ADC
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_31<object>
	|
	|-RVA: 0x7944BC8 Offset: 0x7944BC8 VA: 0x7944BC8
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_31<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_32<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7944CB4 Offset: 0x7944CB4 VA: 0x7944CB4
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_32<object>
	|
	|-RVA: 0x7944DA0 Offset: 0x7944DA0 VA: 0x7944DA0
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_32<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_33<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7944E8C Offset: 0x7944E8C VA: 0x7944E8C
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_33<object>
	|
	|-RVA: 0x7944F78 Offset: 0x7944F78 VA: 0x7944F78
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_33<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_34<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7945064 Offset: 0x7945064 VA: 0x7945064
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_34<object>
	|
	|-RVA: 0x7945150 Offset: 0x7945150 VA: 0x7945150
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_34<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_35<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794523C Offset: 0x794523C VA: 0x794523C
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_35<object>
	|
	|-RVA: 0x7945328 Offset: 0x7945328 VA: 0x7945328
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_35<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_36<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7945414 Offset: 0x7945414 VA: 0x7945414
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_36<object>
	|
	|-RVA: 0x7945500 Offset: 0x7945500 VA: 0x7945500
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_36<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_37<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79455EC Offset: 0x79455EC VA: 0x79455EC
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_37<object>
	|
	|-RVA: 0x79456D8 Offset: 0x79456D8 VA: 0x79456D8
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_37<__Il2CppFullySharedGenericType>
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void <ClearTargetTypeEventHandler>b__79_38<T>(int id, Delegate handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79457C4 Offset: 0x79457C4 VA: 0x79457C4
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_38<object>
	|
	|-RVA: 0x7945864 Offset: 0x7945864 VA: 0x7945864
	|-EventDispatcher.<ClearTargetTypeEventHandler>b__79_38<__Il2CppFullySharedGenericType>
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class VEventHandler : MulticastDelegate // TypeDefIndex: 38654
{

	// Methods

	// RVA: 0x710BD54 Offset: 0x710BD54 VA: 0x710BD54
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710BDF4 Offset: 0x710BDF4 VA: 0x710BDF4 Slot: 13
	public virtual void Invoke();

	// RVA: 0x710BE08 Offset: 0x710BE08 VA: 0x710BE08 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x710BE60 Offset: 0x710BE60 VA: 0x710BE60 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class BEventHandler : MulticastDelegate // TypeDefIndex: 38655
{

	// Methods

	// RVA: 0x710BEDC Offset: 0x710BEDC VA: 0x710BEDC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710BF80 Offset: 0x710BF80 VA: 0x710BF80 Slot: 13
	public virtual void Invoke(bool data);

	// RVA: 0x710BF94 Offset: 0x710BF94 VA: 0x710BF94 Slot: 14
	public virtual IAsyncResult BeginInvoke(bool data, AsyncCallback callback, object object);

	// RVA: 0x710C050 Offset: 0x710C050 VA: 0x710C050 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class UEventHandler : MulticastDelegate // TypeDefIndex: 38656
{

	// Methods

	// RVA: 0x710C0CC Offset: 0x710C0CC VA: 0x710C0CC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710C170 Offset: 0x710C170 VA: 0x710C170 Slot: 13
	public virtual void Invoke(uint data);

	// RVA: 0x710C184 Offset: 0x710C184 VA: 0x710C184 Slot: 14
	public virtual IAsyncResult BeginInvoke(uint data, AsyncCallback callback, object object);

	// RVA: 0x710C240 Offset: 0x710C240 VA: 0x710C240 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class UlEventHandler : MulticastDelegate // TypeDefIndex: 38657
{

	// Methods

	// RVA: 0x710C2BC Offset: 0x710C2BC VA: 0x710C2BC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710C360 Offset: 0x710C360 VA: 0x710C360 Slot: 13
	public virtual void Invoke(ulong data);

	// RVA: 0x710C374 Offset: 0x710C374 VA: 0x710C374 Slot: 14
	public virtual IAsyncResult BeginInvoke(ulong data, AsyncCallback callback, object object);

	// RVA: 0x710C430 Offset: 0x710C430 VA: 0x710C430 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class FEventHandler : MulticastDelegate // TypeDefIndex: 38658
{

	// Methods

	// RVA: 0x710C4A4 Offset: 0x710C4A4 VA: 0x710C4A4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710C548 Offset: 0x710C548 VA: 0x710C548 Slot: 13
	public virtual void Invoke(float data);

	// RVA: 0x710C55C Offset: 0x710C55C VA: 0x710C55C Slot: 14
	public virtual IAsyncResult BeginInvoke(float data, AsyncCallback callback, object object);

	// RVA: 0x710C618 Offset: 0x710C618 VA: 0x710C618 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class UUEventHandler : MulticastDelegate // TypeDefIndex: 38659
{

	// Methods

	// RVA: 0x710C6A4 Offset: 0x710C6A4 VA: 0x710C6A4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710C748 Offset: 0x710C748 VA: 0x710C748 Slot: 13
	public virtual void Invoke(uint data0, uint data1);

	// RVA: 0x710C75C Offset: 0x710C75C VA: 0x710C75C Slot: 14
	public virtual IAsyncResult BeginInvoke(uint data0, uint data1, AsyncCallback callback, object object);

	// RVA: 0x710C828 Offset: 0x710C828 VA: 0x710C828 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class IEventHandler : MulticastDelegate // TypeDefIndex: 38660
{

	// Methods

	// RVA: 0x710C8A4 Offset: 0x710C8A4 VA: 0x710C8A4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710C948 Offset: 0x710C948 VA: 0x710C948 Slot: 13
	public virtual void Invoke(int data);

	// RVA: 0x710C95C Offset: 0x710C95C VA: 0x710C95C Slot: 14
	public virtual IAsyncResult BeginInvoke(int data, AsyncCallback callback, object object);

	// RVA: 0x710CA18 Offset: 0x710CA18 VA: 0x710CA18 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class IIEventHandler : MulticastDelegate // TypeDefIndex: 38661
{

	// Methods

	// RVA: 0x710CAA4 Offset: 0x710CAA4 VA: 0x710CAA4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710CB48 Offset: 0x710CB48 VA: 0x710CB48 Slot: 13
	public virtual void Invoke(int data0, int data1);

	// RVA: 0x710CB5C Offset: 0x710CB5C VA: 0x710CB5C Slot: 14
	public virtual IAsyncResult BeginInvoke(int data0, int data1, AsyncCallback callback, object object);

	// RVA: 0x710CC28 Offset: 0x710CC28 VA: 0x710CC28 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class SEventHandler : MulticastDelegate // TypeDefIndex: 38662
{

	// Methods

	// RVA: 0x710CCE8 Offset: 0x710CCE8 VA: 0x710CCE8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710CD9C Offset: 0x710CD9C VA: 0x710CD9C Slot: 13
	public virtual void Invoke(string data);

	// RVA: 0x710CDB0 Offset: 0x710CDB0 VA: 0x710CDB0 Slot: 14
	public virtual IAsyncResult BeginInvoke(string data, AsyncCallback callback, object object);

	// RVA: 0x710CE00 Offset: 0x710CE00 VA: 0x710CE00 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class BtEventHandler : MulticastDelegate // TypeDefIndex: 38663
{

	// Methods

	// RVA: 0x710CE7C Offset: 0x710CE7C VA: 0x710CE7C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710CF20 Offset: 0x710CF20 VA: 0x710CF20 Slot: 13
	public virtual void Invoke(byte data);

	// RVA: 0x710CF34 Offset: 0x710CF34 VA: 0x710CF34 Slot: 14
	public virtual IAsyncResult BeginInvoke(byte data, AsyncCallback callback, object object);

	// RVA: 0x710CFF0 Offset: 0x710CFF0 VA: 0x710CFF0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class UsEventHandler : MulticastDelegate // TypeDefIndex: 38664
{

	// Methods

	// RVA: 0x710D06C Offset: 0x710D06C VA: 0x710D06C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710D110 Offset: 0x710D110 VA: 0x710D110 Slot: 13
	public virtual void Invoke(ushort data);

	// RVA: 0x710D124 Offset: 0x710D124 VA: 0x710D124 Slot: 14
	public virtual IAsyncResult BeginInvoke(ushort data, AsyncCallback callback, object object);

	// RVA: 0x710D1E0 Offset: 0x710D1E0 VA: 0x710D1E0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class SbEventHandler : MulticastDelegate // TypeDefIndex: 38665
{

	// Methods

	// RVA: 0x710D25C Offset: 0x710D25C VA: 0x710D25C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710D300 Offset: 0x710D300 VA: 0x710D300 Slot: 13
	public virtual void Invoke(sbyte data);

	// RVA: 0x710D314 Offset: 0x710D314 VA: 0x710D314 Slot: 14
	public virtual IAsyncResult BeginInvoke(sbyte data, AsyncCallback callback, object object);

	// RVA: 0x710D3D0 Offset: 0x710D3D0 VA: 0x710D3D0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class UBEventHandler : MulticastDelegate // TypeDefIndex: 38666
{

	// Methods

	// RVA: 0x710D45C Offset: 0x710D45C VA: 0x710D45C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710D500 Offset: 0x710D500 VA: 0x710D500 Slot: 13
	public virtual void Invoke(uint data0, bool data1);

	// RVA: 0x710D514 Offset: 0x710D514 VA: 0x710D514 Slot: 14
	public virtual IAsyncResult BeginInvoke(uint data0, bool data1, AsyncCallback callback, object object);

	// RVA: 0x710D5F8 Offset: 0x710D5F8 VA: 0x710D5F8 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class BUEventHandler : MulticastDelegate // TypeDefIndex: 38667
{

	// Methods

	// RVA: 0x710D684 Offset: 0x710D684 VA: 0x710D684
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710D728 Offset: 0x710D728 VA: 0x710D728 Slot: 13
	public virtual void Invoke(bool data0, uint data1);

	// RVA: 0x710D73C Offset: 0x710D73C VA: 0x710D73C Slot: 14
	public virtual IAsyncResult BeginInvoke(bool data0, uint data1, AsyncCallback callback, object object);

	// RVA: 0x710D820 Offset: 0x710D820 VA: 0x710D820 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class IUEventHandler : MulticastDelegate // TypeDefIndex: 38668
{

	// Methods

	// RVA: 0x710D8AC Offset: 0x710D8AC VA: 0x710D8AC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710D950 Offset: 0x710D950 VA: 0x710D950 Slot: 13
	public virtual void Invoke(int data0, uint data1);

	// RVA: 0x710D964 Offset: 0x710D964 VA: 0x710D964 Slot: 14
	public virtual IAsyncResult BeginInvoke(int data0, uint data1, AsyncCallback callback, object object);

	// RVA: 0x710DA44 Offset: 0x710DA44 VA: 0x710DA44 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class UIEventHandler : MulticastDelegate // TypeDefIndex: 38669
{

	// Methods

	// RVA: 0x710DAD0 Offset: 0x710DAD0 VA: 0x710DAD0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710DB74 Offset: 0x710DB74 VA: 0x710DB74 Slot: 13
	public virtual void Invoke(uint data0, int data1);

	// RVA: 0x710DB88 Offset: 0x710DB88 VA: 0x710DB88 Slot: 14
	public virtual IAsyncResult BeginInvoke(uint data0, int data1, AsyncCallback callback, object object);

	// RVA: 0x710DC68 Offset: 0x710DC68 VA: 0x710DC68 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class IBEventHandler : MulticastDelegate // TypeDefIndex: 38670
{

	// Methods

	// RVA: 0x710DCF4 Offset: 0x710DCF4 VA: 0x710DCF4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710DD98 Offset: 0x710DD98 VA: 0x710DD98 Slot: 13
	public virtual void Invoke(int data0, bool data1);

	// RVA: 0x710DDAC Offset: 0x710DDAC VA: 0x710DDAC Slot: 14
	public virtual IAsyncResult BeginInvoke(int data0, bool data1, AsyncCallback callback, object object);

	// RVA: 0x710DE90 Offset: 0x710DE90 VA: 0x710DE90 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class SBEventHandler : MulticastDelegate // TypeDefIndex: 38671
{

	// Methods

	// RVA: 0x710DF70 Offset: 0x710DF70 VA: 0x710DF70
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710E02C Offset: 0x710E02C VA: 0x710E02C Slot: 13
	public virtual void Invoke(string data0, bool data1);

	// RVA: 0x710E040 Offset: 0x710E040 VA: 0x710E040 Slot: 14
	public virtual IAsyncResult BeginInvoke(string data0, bool data1, AsyncCallback callback, object object);

	// RVA: 0x710E104 Offset: 0x710E104 VA: 0x710E104 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class BBEventHandler : MulticastDelegate // TypeDefIndex: 38672
{

	// Methods

	// RVA: 0x710E190 Offset: 0x710E190 VA: 0x710E190
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710E234 Offset: 0x710E234 VA: 0x710E234 Slot: 13
	public virtual void Invoke(bool data0, bool data1);

	// RVA: 0x710E248 Offset: 0x710E248 VA: 0x710E248 Slot: 14
	public virtual IAsyncResult BeginInvoke(bool data0, bool data1, AsyncCallback callback, object object);

	// RVA: 0x710E318 Offset: 0x710E318 VA: 0x710E318 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class UlBEventHandler : MulticastDelegate // TypeDefIndex: 38673
{

	// Methods

	// RVA: 0x710E3A4 Offset: 0x710E3A4 VA: 0x710E3A4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710E448 Offset: 0x710E448 VA: 0x710E448 Slot: 13
	public virtual void Invoke(ulong data0, bool data1);

	// RVA: 0x710E45C Offset: 0x710E45C VA: 0x710E45C Slot: 14
	public virtual IAsyncResult BeginInvoke(ulong data0, bool data1, AsyncCallback callback, object object);

	// RVA: 0x710E540 Offset: 0x710E540 VA: 0x710E540 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class IFEventHandler : MulticastDelegate // TypeDefIndex: 38674
{

	// Methods

	// RVA: 0x710E5CC Offset: 0x710E5CC VA: 0x710E5CC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710E670 Offset: 0x710E670 VA: 0x710E670 Slot: 13
	public virtual void Invoke(int data0, float data1);

	// RVA: 0x710E684 Offset: 0x710E684 VA: 0x710E684 Slot: 14
	public virtual IAsyncResult BeginInvoke(int data0, float data1, AsyncCallback callback, object object);

	// RVA: 0x710E768 Offset: 0x710E768 VA: 0x710E768 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class FFEventHandler : MulticastDelegate // TypeDefIndex: 38675
{

	// Methods

	// RVA: 0x710E7E4 Offset: 0x710E7E4 VA: 0x710E7E4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710E888 Offset: 0x710E888 VA: 0x710E888 Slot: 13
	public virtual void Invoke(float data0, float data1);

	// RVA: 0x710E89C Offset: 0x710E89C VA: 0x710E89C Slot: 14
	public virtual IAsyncResult BeginInvoke(float data0, float data1, AsyncCallback callback, object object);

	// RVA: 0x710E968 Offset: 0x710E968 VA: 0x710E968 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class FBEventHandler : MulticastDelegate // TypeDefIndex: 38676
{

	// Methods

	// RVA: 0x710E9F4 Offset: 0x710E9F4 VA: 0x710E9F4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710EA98 Offset: 0x710EA98 VA: 0x710EA98 Slot: 13
	public virtual void Invoke(float data0, bool data1);

	// RVA: 0x710EAAC Offset: 0x710EAAC VA: 0x710EAAC Slot: 14
	public virtual IAsyncResult BeginInvoke(float data0, bool data1, AsyncCallback callback, object object);

	// RVA: 0x710EB90 Offset: 0x710EB90 VA: 0x710EB90 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class SSEventHandler : MulticastDelegate // TypeDefIndex: 38677
{

	// Methods

	// RVA: 0x710EC88 Offset: 0x710EC88 VA: 0x710EC88
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710ED44 Offset: 0x710ED44 VA: 0x710ED44 Slot: 13
	public virtual void Invoke(string data0, string data1);

	// RVA: 0x710ED58 Offset: 0x710ED58 VA: 0x710ED58 Slot: 14
	public virtual IAsyncResult BeginInvoke(string data0, string data1, AsyncCallback callback, object object);

	// RVA: 0x710EDB4 Offset: 0x710EDB4 VA: 0x710EDB4 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class ISEventHandler : MulticastDelegate // TypeDefIndex: 38678
{

	// Methods

	// RVA: 0x710EE74 Offset: 0x710EE74 VA: 0x710EE74
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710EF18 Offset: 0x710EF18 VA: 0x710EF18 Slot: 13
	public virtual void Invoke(int data0, string data1);

	// RVA: 0x710EF2C Offset: 0x710EF2C VA: 0x710EF2C Slot: 14
	public virtual IAsyncResult BeginInvoke(int data0, string data1, AsyncCallback callback, object object);

	// RVA: 0x710EFEC Offset: 0x710EFEC VA: 0x710EFEC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class SUEventHandler : MulticastDelegate // TypeDefIndex: 38679
{

	// Methods

	// RVA: 0x710F0CC Offset: 0x710F0CC VA: 0x710F0CC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710F188 Offset: 0x710F188 VA: 0x710F188 Slot: 13
	public virtual void Invoke(string data0, uint data1);

	// RVA: 0x710F19C Offset: 0x710F19C VA: 0x710F19C Slot: 14
	public virtual IAsyncResult BeginInvoke(string data0, uint data1, AsyncCallback callback, object object);

	// RVA: 0x710F260 Offset: 0x710F260 VA: 0x710F260 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class UBtEventHandler : MulticastDelegate // TypeDefIndex: 38680
{

	// Methods

	// RVA: 0x710F2EC Offset: 0x710F2EC VA: 0x710F2EC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710F390 Offset: 0x710F390 VA: 0x710F390 Slot: 13
	public virtual void Invoke(uint data0, byte data1);

	// RVA: 0x710F3A4 Offset: 0x710F3A4 VA: 0x710F3A4 Slot: 14
	public virtual IAsyncResult BeginInvoke(uint data0, byte data1, AsyncCallback callback, object object);

	// RVA: 0x710F488 Offset: 0x710F488 VA: 0x710F488 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class UFEventHandler : MulticastDelegate // TypeDefIndex: 38681
{

	// Methods

	// RVA: 0x710F514 Offset: 0x710F514 VA: 0x710F514
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710F5B8 Offset: 0x710F5B8 VA: 0x710F5B8 Slot: 13
	public virtual void Invoke(uint data0, float data1);

	// RVA: 0x710F5CC Offset: 0x710F5CC VA: 0x710F5CC Slot: 14
	public virtual IAsyncResult BeginInvoke(uint data0, float data1, AsyncCallback callback, object object);

	// RVA: 0x710F6B0 Offset: 0x710F6B0 VA: 0x710F6B0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class UlIEventHandler : MulticastDelegate // TypeDefIndex: 38682
{

	// Methods

	// RVA: 0x710F73C Offset: 0x710F73C VA: 0x710F73C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710F7E0 Offset: 0x710F7E0 VA: 0x710F7E0 Slot: 13
	public virtual void Invoke(ulong data0, int data1);

	// RVA: 0x710F7F4 Offset: 0x710F7F4 VA: 0x710F7F4 Slot: 14
	public virtual IAsyncResult BeginInvoke(ulong data0, int data1, AsyncCallback callback, object object);

	// RVA: 0x710F8D8 Offset: 0x710F8D8 VA: 0x710F8D8 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class SFEventHandler : MulticastDelegate // TypeDefIndex: 38683
{

	// Methods

	// RVA: 0x710F9B8 Offset: 0x710F9B8 VA: 0x710F9B8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710FA74 Offset: 0x710FA74 VA: 0x710FA74 Slot: 13
	public virtual void Invoke(string data0, float data1);

	// RVA: 0x710FA88 Offset: 0x710FA88 VA: 0x710FA88 Slot: 14
	public virtual IAsyncResult BeginInvoke(string data0, float data1, AsyncCallback callback, object object);

	// RVA: 0x710FB4C Offset: 0x710FB4C VA: 0x710FB4C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class UUlEventHandler : MulticastDelegate // TypeDefIndex: 38684
{

	// Methods

	// RVA: 0x710FBD8 Offset: 0x710FBD8 VA: 0x710FBD8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710FC7C Offset: 0x710FC7C VA: 0x710FC7C Slot: 13
	public virtual void Invoke(uint data0, ulong data1);

	// RVA: 0x710FC90 Offset: 0x710FC90 VA: 0x710FC90 Slot: 14
	public virtual IAsyncResult BeginInvoke(uint data0, ulong data1, AsyncCallback callback, object object);

	// RVA: 0x710FD74 Offset: 0x710FD74 VA: 0x710FD74 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class UsBEventHandler : MulticastDelegate // TypeDefIndex: 38685
{

	// Methods

	// RVA: 0x710FE00 Offset: 0x710FE00 VA: 0x710FE00
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x710FEA4 Offset: 0x710FEA4 VA: 0x710FEA4 Slot: 13
	public virtual void Invoke(ushort data0, bool data1);

	// RVA: 0x710FEB8 Offset: 0x710FEB8 VA: 0x710FEB8 Slot: 14
	public virtual IAsyncResult BeginInvoke(ushort data0, bool data1, AsyncCallback callback, object object);

	// RVA: 0x710FF9C Offset: 0x710FF9C VA: 0x710FF9C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class BtBtEventHandler : MulticastDelegate // TypeDefIndex: 38686
{

	// Methods

	// RVA: 0x7110028 Offset: 0x7110028 VA: 0x7110028
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x71100CC Offset: 0x71100CC VA: 0x71100CC Slot: 13
	public virtual void Invoke(byte data0, byte data1);

	// RVA: 0x71100E0 Offset: 0x71100E0 VA: 0x71100E0 Slot: 14
	public virtual IAsyncResult BeginInvoke(byte data0, byte data1, AsyncCallback callback, object object);

	// RVA: 0x71101B0 Offset: 0x71101B0 VA: 0x71101B0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class UsUsEventHandler : MulticastDelegate // TypeDefIndex: 38687
{

	// Methods

	// RVA: 0x711023C Offset: 0x711023C VA: 0x711023C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x71102E0 Offset: 0x71102E0 VA: 0x71102E0 Slot: 13
	public virtual void Invoke(ushort data0, ushort data1);

	// RVA: 0x71102F4 Offset: 0x71102F4 VA: 0x71102F4 Slot: 14
	public virtual IAsyncResult BeginInvoke(ushort data0, ushort data1, AsyncCallback callback, object object);

	// RVA: 0x71103C4 Offset: 0x71103C4 VA: 0x71103C4 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class UUsEventHandler : MulticastDelegate // TypeDefIndex: 38688
{

	// Methods

	// RVA: 0x7110450 Offset: 0x7110450 VA: 0x7110450
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x71104F4 Offset: 0x71104F4 VA: 0x71104F4 Slot: 13
	public virtual void Invoke(uint data0, ushort data1);

	// RVA: 0x7110508 Offset: 0x7110508 VA: 0x7110508 Slot: 14
	public virtual IAsyncResult BeginInvoke(uint data0, ushort data1, AsyncCallback callback, object object);

	// RVA: 0x71105EC Offset: 0x71105EC VA: 0x71105EC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class IBtEventHandler : MulticastDelegate // TypeDefIndex: 38689
{

	// Methods

	// RVA: 0x7110678 Offset: 0x7110678 VA: 0x7110678
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x711071C Offset: 0x711071C VA: 0x711071C Slot: 13
	public virtual void Invoke(int data0, byte data1);

	// RVA: 0x7110730 Offset: 0x7110730 VA: 0x7110730 Slot: 14
	public virtual IAsyncResult BeginInvoke(int data0, byte data1, AsyncCallback callback, object object);

	// RVA: 0x7110814 Offset: 0x7110814 VA: 0x7110814 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class FBtEventHandler : MulticastDelegate // TypeDefIndex: 38690
{

	// Methods

	// RVA: 0x71108A0 Offset: 0x71108A0 VA: 0x71108A0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7110944 Offset: 0x7110944 VA: 0x7110944 Slot: 13
	public virtual void Invoke(float data0, byte data1);

	// RVA: 0x7110958 Offset: 0x7110958 VA: 0x7110958 Slot: 14
	public virtual IAsyncResult BeginInvoke(float data0, byte data1, AsyncCallback callback, object object);

	// RVA: 0x7110A3C Offset: 0x7110A3C VA: 0x7110A3C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class LUlEventHandler : MulticastDelegate // TypeDefIndex: 38691
{

	// Methods

	// RVA: 0x7110AC8 Offset: 0x7110AC8 VA: 0x7110AC8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7110B6C Offset: 0x7110B6C VA: 0x7110B6C Slot: 13
	public virtual void Invoke(long data0, ulong data1);

	// RVA: 0x7110B80 Offset: 0x7110B80 VA: 0x7110B80 Slot: 14
	public virtual IAsyncResult BeginInvoke(long data0, ulong data1, AsyncCallback callback, object object);

	// RVA: 0x7110C60 Offset: 0x7110C60 VA: 0x7110C60 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class TEventHandler<T> : MulticastDelegate // TypeDefIndex: 38692
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860B7BC Offset: 0x860B7BC VA: 0x860B7BC
	|-EventDispatcher.TEventHandler<object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual void Invoke(T ctx);
	/* GenericInstMethod :
	|
	|-RVA: 0x860B8E0 Offset: 0x860B8E0 VA: 0x860B8E0
	|-EventDispatcher.TEventHandler<object>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual IAsyncResult BeginInvoke(T ctx, AsyncCallback callback, object object);
	/* GenericInstMethod :
	|
	|-RVA: 0x860B8F4 Offset: 0x860B8F4 VA: 0x860B8F4
	|-EventDispatcher.TEventHandler<object>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
	/* GenericInstMethod :
	|
	|-RVA: 0x860B944 Offset: 0x860B944 VA: 0x860B944
	|-EventDispatcher.TEventHandler<object>.EndInvoke
	*/
}
