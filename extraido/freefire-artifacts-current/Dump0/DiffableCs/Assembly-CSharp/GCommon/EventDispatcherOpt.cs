// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class EventDispatcherOpt : EventDispatcher // TypeDefIndex: 38696
{

	// Fields
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.VEventHandler>> m_VEventDict; // 0x148
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.BEventHandler>> m_BEventDict; // 0x150
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.UEventHandler>> m_UEventDict; // 0x158
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.UlEventHandler>> m_UlEventDict; // 0x160
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.FEventHandler>> m_FEventDict; // 0x168
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.UUEventHandler>> m_UUEventDict; // 0x170
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.IEventHandler>> m_IEventDict; // 0x178
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.IIEventHandler>> m_IIEventDict; // 0x180
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.SEventHandler>> m_SEventDict; // 0x188
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.BtEventHandler>> m_BtEventDict; // 0x190
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.UsEventHandler>> m_UsEventDict; // 0x198
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.SbEventHandler>> m_SbEventDict; // 0x1A0
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.UBEventHandler>> m_UBEventDict; // 0x1A8
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.BUEventHandler>> m_BUEventDict; // 0x1B0
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.IUEventHandler>> m_IUEventDict; // 0x1B8
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.UIEventHandler>> m_UIEventDict; // 0x1C0
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.IBEventHandler>> m_IBEventDict; // 0x1C8
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.SBEventHandler>> m_SBEventDict; // 0x1D0
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.BBEventHandler>> m_BBEventDict; // 0x1D8
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.UlBEventHandler>> m_UlBEventDict; // 0x1E0
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.IFEventHandler>> m_IFEventDict; // 0x1E8
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.FFEventHandler>> m_FFEventDict; // 0x1F0
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.FBEventHandler>> m_FBEventDict; // 0x1F8
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.SSEventHandler>> m_SSEventDict; // 0x200
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.ISEventHandler>> m_ISEventDict; // 0x208
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.SUEventHandler>> m_SUEventDict; // 0x210
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.UBtEventHandler>> m_UBtEventDict; // 0x218
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.UFEventHandler>> m_UFEventDict; // 0x220
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.UlIEventHandler>> m_UlIEventDict; // 0x228
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.SFEventHandler>> m_SFEventDict; // 0x230
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.UUlEventHandler>> m_UUlEventDict; // 0x238
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.UsBEventHandler>> m_UsBEventDict; // 0x240
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.BtBtEventHandler>> m_BtBtEventDict; // 0x248
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.UsUsEventHandler>> m_UsUsEventDict; // 0x250
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.UUsEventHandler>> m_UUsEventDict; // 0x258
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.IBtEventHandler>> m_IBtEventDict; // 0x260
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.FBtEventHandler>> m_FBtEventDict; // 0x268
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<EventDispatcher.LUlEventHandler>> m_LUlEventDict; // 0x270
	private Dictionary<int, EventDispatcherOpt.EventHandlerContainers<Delegate>> m_TEventDict; // 0x278

	// Methods

	// RVA: 0x7110C6C Offset: 0x7110C6C VA: 0x7110C6C
	public void .ctor() { }

	// RVA: -1 Offset: -1 Slot: 4
	public override void ClearTargetTypeEventHandler<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7949A90 Offset: 0x7949A90 VA: 0x7949A90
	|-EventDispatcherOpt.ClearTargetTypeEventHandler<object>
	|
	|-RVA: 0x794A3F0 Offset: 0x794A3F0 VA: 0x794A3F0
	|-EventDispatcherOpt.ClearTargetTypeEventHandler<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	private void ClearTargetTypeHandler<T, Target>(Dictionary<int, EventDispatcherOpt.EventHandlerContainers<T>> handlerDontainersDic) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794B070 Offset: 0x794B070 VA: 0x794B070
	|-EventDispatcherOpt.ClearTargetTypeHandler<object, object>
	|
	|-RVA: 0x794B5F4 Offset: 0x794B5F4 VA: 0x794B5F4
	|-EventDispatcherOpt.ClearTargetTypeHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	private EventDispatcherOpt.EventHandlerContainers<T> GetHandlerContainerInternal<T>(Dictionary<int, EventDispatcherOpt.EventHandlerContainers<T>> dic, EventID eventID) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794C45C Offset: 0x794C45C VA: 0x794C45C
	|-EventDispatcherOpt.GetHandlerContainerInternal<object>
	|
	|-RVA: 0x794C524 Offset: 0x794C524 VA: 0x794C524
	|-EventDispatcherOpt.GetHandlerContainerInternal<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x7111854 Offset: 0x7111854 VA: 0x7111854 Slot: 5
	public override void DispatchVEvent(EventID eventID) { }

	// RVA: 0x7111B58 Offset: 0x7111B58 VA: 0x7111B58 Slot: 6
	public override void DispatchFEvent(EventID eventID, float data) { }

	// RVA: 0x7111E6C Offset: 0x7111E6C VA: 0x7111E6C Slot: 7
	public override void DispatchBEvent(EventID eventID, bool data) { }

	// RVA: 0x7112178 Offset: 0x7112178 VA: 0x7112178 Slot: 8
	public override void DispatchUEvent(EventID eventID, uint data) { }

	// RVA: 0x7112484 Offset: 0x7112484 VA: 0x7112484 Slot: 9
	public override void DispatchUlEvent(EventID eventID, ulong data) { }

	// RVA: 0x7112790 Offset: 0x7112790 VA: 0x7112790 Slot: 10
	public override void DispatchUEvent(EventID eventID, uint data0, uint data1) { }

	// RVA: 0x7112AA8 Offset: 0x7112AA8 VA: 0x7112AA8 Slot: 11
	public override void DispatchIEvent(EventID eventID, int data) { }

	// RVA: 0x7112DB4 Offset: 0x7112DB4 VA: 0x7112DB4 Slot: 12
	public override void DispatchIIEvent(EventID eventID, int data0, int data1) { }

	// RVA: -1 Offset: -1
	private void RegisterInternal<T>(Dictionary<int, EventDispatcherOpt.EventHandlerContainers<T>> dic, EventID eventID, T eventHandler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794C694 Offset: 0x794C694 VA: 0x794C694
	|-EventDispatcherOpt.RegisterInternal<object>
	|
	|-RVA: 0x794C84C Offset: 0x794C84C VA: 0x794C84C
	|-EventDispatcherOpt.RegisterInternal<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x71130CC Offset: 0x71130CC VA: 0x71130CC Slot: 14
	public override void RegisterFEvent(EventID eventID, EventDispatcher.FEventHandler eventHandler) { }

	// RVA: 0x7113140 Offset: 0x7113140 VA: 0x7113140 Slot: 13
	public override void RegisterVEvent(EventID eventID, EventDispatcher.VEventHandler eventHandler) { }

	// RVA: 0x71131B4 Offset: 0x71131B4 VA: 0x71131B4 Slot: 15
	public override void RegisterEvent(EventID eventID, EventDispatcher.BEventHandler eventHandler) { }

	// RVA: 0x7113228 Offset: 0x7113228 VA: 0x7113228 Slot: 16
	public override void RegisterEvent(EventID eventID, EventDispatcher.UEventHandler eventHandler) { }

	// RVA: 0x711329C Offset: 0x711329C VA: 0x711329C Slot: 18
	public override void RegisterEvent(EventID eventID, EventDispatcher.UUEventHandler eventHandler) { }

	// RVA: 0x7113310 Offset: 0x7113310 VA: 0x7113310 Slot: 19
	public override void RegisterEvent(EventID eventID, EventDispatcher.IEventHandler eventHandler) { }

	// RVA: 0x7113384 Offset: 0x7113384 VA: 0x7113384 Slot: 20
	public override void RegisterEvent(EventID eventID, EventDispatcher.IIEventHandler eventHandler) { }

	// RVA: 0x71133F8 Offset: 0x71133F8 VA: 0x71133F8 Slot: 17
	public override void RegisterEvent(EventID eventID, EventDispatcher.UlEventHandler eventHandler) { }

	// RVA: -1 Offset: -1
	private void UnRegisterInternal<T>(Dictionary<int, EventDispatcherOpt.EventHandlerContainers<T>> dic, EventID eventID, T eventHandler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794CF94 Offset: 0x794CF94 VA: 0x794CF94
	|-EventDispatcherOpt.UnRegisterInternal<object>
	|
	|-RVA: 0x794D064 Offset: 0x794D064 VA: 0x794D064
	|-EventDispatcherOpt.UnRegisterInternal<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x711346C Offset: 0x711346C VA: 0x711346C Slot: 21
	public override void UnRegisterFEvent(EventID eventID, EventDispatcher.FEventHandler eventHandler) { }

	// RVA: 0x71134E0 Offset: 0x71134E0 VA: 0x71134E0 Slot: 22
	public override void UnRegisterVEvent(EventID eventID, EventDispatcher.VEventHandler eventHandler) { }

	// RVA: 0x7113554 Offset: 0x7113554 VA: 0x7113554 Slot: 23
	public override void UnRegisterEvent(EventID eventID, EventDispatcher.BEventHandler eventHandler) { }

	// RVA: 0x71135C8 Offset: 0x71135C8 VA: 0x71135C8 Slot: 24
	public override void UnRegisterEvent(EventID eventID, EventDispatcher.UEventHandler eventHandler) { }

	// RVA: 0x711363C Offset: 0x711363C VA: 0x711363C Slot: 26
	public override void UnRegisterEvent(EventID eventID, EventDispatcher.UUEventHandler eventHandler) { }

	// RVA: 0x71136B0 Offset: 0x71136B0 VA: 0x71136B0 Slot: 27
	public override void UnRegisterEvent(EventID eventID, EventDispatcher.IEventHandler eventHandler) { }

	// RVA: 0x7113724 Offset: 0x7113724 VA: 0x7113724 Slot: 28
	public override void UnRegisterEvent(EventID eventID, EventDispatcher.IIEventHandler eventHandler) { }

	// RVA: 0x7113798 Offset: 0x7113798 VA: 0x7113798 Slot: 25
	public override void UnRegisterEvent(EventID eventID, EventDispatcher.UlEventHandler eventHandler) { }

	// RVA: 0x711380C Offset: 0x711380C VA: 0x711380C Slot: 29
	public override void RegisterBEvent(EventID eventID, EventDispatcher.BEventHandler eventHandler) { }

	// RVA: 0x7113880 Offset: 0x7113880 VA: 0x7113880 Slot: 30
	public override void UnRegisterBEvent(EventID eventID, EventDispatcher.BEventHandler eventHandler) { }

	// RVA: 0x71138F4 Offset: 0x71138F4 VA: 0x71138F4 Slot: 31
	public override void RegisterUEvent(EventID eventID, EventDispatcher.UEventHandler eventHandler) { }

	// RVA: 0x7113968 Offset: 0x7113968 VA: 0x7113968 Slot: 32
	public override void UnRegisterUEvent(EventID eventID, EventDispatcher.UEventHandler eventHandler) { }

	// RVA: 0x71139DC Offset: 0x71139DC VA: 0x71139DC Slot: 33
	public override void RegisterUlEvent(EventID eventID, EventDispatcher.UlEventHandler eventHandler) { }

	// RVA: 0x7113A50 Offset: 0x7113A50 VA: 0x7113A50 Slot: 34
	public override void UnRegisterUlEvent(EventID eventID, EventDispatcher.UlEventHandler eventHandler) { }

	// RVA: 0x7113AC4 Offset: 0x7113AC4 VA: 0x7113AC4 Slot: 35
	public override void RegisterIEvent(EventID eventID, EventDispatcher.IEventHandler eventHandler) { }

	// RVA: 0x7113B38 Offset: 0x7113B38 VA: 0x7113B38 Slot: 36
	public override void UnRegisterIEvent(EventID eventID, EventDispatcher.IEventHandler eventHandler) { }

	// RVA: 0x7113BAC Offset: 0x7113BAC VA: 0x7113BAC Slot: 37
	public override void RegisterUUEvent(EventID eventID, EventDispatcher.UUEventHandler eventHandler) { }

	// RVA: 0x7113C20 Offset: 0x7113C20 VA: 0x7113C20 Slot: 38
	public override void UnRegisterUUEvent(EventID eventID, EventDispatcher.UUEventHandler eventHandler) { }

	// RVA: 0x7113C94 Offset: 0x7113C94 VA: 0x7113C94 Slot: 39
	public override void RegisterIIEvent(EventID eventID, EventDispatcher.IIEventHandler eventHandler) { }

	// RVA: 0x7113D08 Offset: 0x7113D08 VA: 0x7113D08 Slot: 40
	public override void UnRegisterIIEvent(EventID eventID, EventDispatcher.IIEventHandler eventHandler) { }

	// RVA: 0x7113D7C Offset: 0x7113D7C VA: 0x7113D7C Slot: 41
	public override void DispatchSEvent(EventID eventID, string data) { }

	// RVA: 0x7114088 Offset: 0x7114088 VA: 0x7114088 Slot: 42
	public override void DispatchBtEvent(EventID eventID, byte data) { }

	// RVA: 0x7114394 Offset: 0x7114394 VA: 0x7114394 Slot: 43
	public override void DispatchUsEvent(EventID eventID, ushort data) { }

	// RVA: 0x71146A0 Offset: 0x71146A0 VA: 0x71146A0 Slot: 44
	public override void DispatchSbEvent(EventID eventID, sbyte data) { }

	// RVA: 0x71149AC Offset: 0x71149AC VA: 0x71149AC Slot: 45
	public override void DispatchUBEvent(EventID eventID, uint data0, bool data1) { }

	// RVA: 0x7114CC4 Offset: 0x7114CC4 VA: 0x7114CC4 Slot: 46
	public override void DispatchIUEvent(EventID eventID, int data0, uint data1) { }

	// RVA: 0x7114FDC Offset: 0x7114FDC VA: 0x7114FDC Slot: 47
	public override void DispatchBUEvent(EventID eventID, bool data0, uint data1) { }

	// RVA: 0x71152F4 Offset: 0x71152F4 VA: 0x71152F4 Slot: 48
	public override void DispatchUIEvent(EventID eventID, uint data0, int data1) { }

	// RVA: 0x711560C Offset: 0x711560C VA: 0x711560C Slot: 49
	public override void DispatchIBEvent(EventID eventID, int data0, bool data1) { }

	// RVA: 0x7115924 Offset: 0x7115924 VA: 0x7115924 Slot: 50
	public override void DispatchSBEvent(EventID eventID, string data0, bool data1) { }

	// RVA: 0x7115C3C Offset: 0x7115C3C VA: 0x7115C3C Slot: 51
	public override void DispatchBBEvent(EventID eventID, bool data0, bool data1) { }

	// RVA: 0x7115F54 Offset: 0x7115F54 VA: 0x7115F54 Slot: 52
	public override void DispatchUlBEvent(EventID eventID, ulong data0, bool data1) { }

	// RVA: 0x711626C Offset: 0x711626C VA: 0x711626C Slot: 53
	public override void DispatchIFEvent(EventID eventID, int data0, float data1) { }

	// RVA: 0x7116588 Offset: 0x7116588 VA: 0x7116588 Slot: 54
	public override void DispatchFFEvent(EventID eventID, float data0, float data1) { }

	// RVA: 0x71168A4 Offset: 0x71168A4 VA: 0x71168A4 Slot: 55
	public override void DispatchFBEvent(EventID eventID, float data0, bool data1) { }

	// RVA: 0x7116BC0 Offset: 0x7116BC0 VA: 0x7116BC0 Slot: 56
	public override void DispatchSSEvent(EventID eventID, string data0, string data1) { }

	// RVA: 0x7116ED8 Offset: 0x7116ED8 VA: 0x7116ED8 Slot: 57
	public override void DispatchISEvent(EventID eventID, int data0, string data1) { }

	// RVA: 0x71171F0 Offset: 0x71171F0 VA: 0x71171F0 Slot: 58
	public override void DispatchSUEvent(EventID eventID, string data0, uint data1) { }

	// RVA: 0x7117508 Offset: 0x7117508 VA: 0x7117508 Slot: 59
	public override void DispatchUBtEvent(EventID eventID, uint data0, byte data1) { }

	// RVA: 0x7117820 Offset: 0x7117820 VA: 0x7117820 Slot: 60
	public override void DispatchUFEvent(EventID eventID, uint data0, float data1) { }

	// RVA: 0x7117B3C Offset: 0x7117B3C VA: 0x7117B3C Slot: 61
	public override void DispatchUlIEvent(EventID eventID, ulong data0, int data1) { }

	// RVA: 0x7117E54 Offset: 0x7117E54 VA: 0x7117E54 Slot: 62
	public override void DispatchSFEvent(EventID eventID, string data0, float data1) { }

	// RVA: 0x7118170 Offset: 0x7118170 VA: 0x7118170 Slot: 63
	public override void DispatchUUlEvent(EventID eventID, uint data0, ulong data1) { }

	// RVA: 0x7118488 Offset: 0x7118488 VA: 0x7118488 Slot: 64
	public override void DispatchUsBEvent(EventID eventID, ushort data0, bool data1) { }

	// RVA: 0x71187A0 Offset: 0x71187A0 VA: 0x71187A0 Slot: 65
	public override void DispatchBtBtEvent(EventID eventID, byte data0, byte data1) { }

	// RVA: 0x7118AB8 Offset: 0x7118AB8 VA: 0x7118AB8 Slot: 66
	public override void DispatchUsUsEvent(EventID eventID, ushort data0, ushort data1) { }

	// RVA: 0x7118DD0 Offset: 0x7118DD0 VA: 0x7118DD0 Slot: 67
	public override void DispatchUUsEvent(EventID eventID, uint data0, ushort data1) { }

	// RVA: 0x71190E8 Offset: 0x71190E8 VA: 0x71190E8 Slot: 68
	public override void DispatchIBtEvent(EventID eventID, int data0, byte data1) { }

	// RVA: 0x7119400 Offset: 0x7119400 VA: 0x7119400 Slot: 69
	public override void DispatchFBtEvent(EventID eventID, float data0, byte data1) { }

	// RVA: 0x711971C Offset: 0x711971C VA: 0x711971C Slot: 70
	public override void DispatchLUlEvent(EventID eventID, long data0, ulong data1) { }

	// RVA: 0x7119A34 Offset: 0x7119A34 VA: 0x7119A34 Slot: 71
	public override void RegisterSEvent(EventID eventID, EventDispatcher.SEventHandler eventHandler) { }

	// RVA: 0x7119AA8 Offset: 0x7119AA8 VA: 0x7119AA8 Slot: 72
	public override void UnRegisterSEvent(EventID eventID, EventDispatcher.SEventHandler eventHandler) { }

	// RVA: 0x7119B1C Offset: 0x7119B1C VA: 0x7119B1C Slot: 73
	public override void RegisterBtEvent(EventID eventID, EventDispatcher.BtEventHandler eventHandler) { }

	// RVA: 0x7119B90 Offset: 0x7119B90 VA: 0x7119B90 Slot: 74
	public override void UnRegisterBtEvent(EventID eventID, EventDispatcher.BtEventHandler eventHandler) { }

	// RVA: 0x7119C04 Offset: 0x7119C04 VA: 0x7119C04 Slot: 75
	public override void RegisterUsEvent(EventID eventID, EventDispatcher.UsEventHandler eventHandler) { }

	// RVA: 0x7119C78 Offset: 0x7119C78 VA: 0x7119C78 Slot: 76
	public override void UnRegisterUsEvent(EventID eventID, EventDispatcher.UsEventHandler eventHandler) { }

	// RVA: 0x7119CEC Offset: 0x7119CEC VA: 0x7119CEC Slot: 77
	public override void RegisterSbEvent(EventID eventID, EventDispatcher.SbEventHandler eventHandler) { }

	// RVA: 0x7119D60 Offset: 0x7119D60 VA: 0x7119D60 Slot: 78
	public override void UnRegisterSbEvent(EventID eventID, EventDispatcher.SbEventHandler eventHandler) { }

	// RVA: 0x7119DD4 Offset: 0x7119DD4 VA: 0x7119DD4 Slot: 79
	public override void RegisterUBEvent(EventID eventID, EventDispatcher.UBEventHandler eventHandler) { }

	// RVA: 0x7119E48 Offset: 0x7119E48 VA: 0x7119E48 Slot: 80
	public override void UnRegisterUBEvent(EventID eventID, EventDispatcher.UBEventHandler eventHandler) { }

	// RVA: 0x7119EBC Offset: 0x7119EBC VA: 0x7119EBC Slot: 81
	public override void RegisterIUEvent(EventID eventID, EventDispatcher.IUEventHandler eventHandler) { }

	// RVA: 0x7119F30 Offset: 0x7119F30 VA: 0x7119F30 Slot: 82
	public override void UnRegisterIUEvent(EventID eventID, EventDispatcher.IUEventHandler eventHandler) { }

	// RVA: 0x7119FA4 Offset: 0x7119FA4 VA: 0x7119FA4 Slot: 83
	public override void RegisterBUEvent(EventID eventID, EventDispatcher.BUEventHandler eventHandler) { }

	// RVA: 0x711A018 Offset: 0x711A018 VA: 0x711A018 Slot: 84
	public override void UnRegisterBUEvent(EventID eventID, EventDispatcher.BUEventHandler eventHandler) { }

	// RVA: 0x711A08C Offset: 0x711A08C VA: 0x711A08C Slot: 85
	public override void RegisterUIEvent(EventID eventID, EventDispatcher.UIEventHandler eventHandler) { }

	// RVA: 0x711A100 Offset: 0x711A100 VA: 0x711A100 Slot: 86
	public override void UnRegisterUIEvent(EventID eventID, EventDispatcher.UIEventHandler eventHandler) { }

	// RVA: 0x711A174 Offset: 0x711A174 VA: 0x711A174 Slot: 87
	public override void RegisterIBEvent(EventID eventID, EventDispatcher.IBEventHandler eventHandler) { }

	// RVA: 0x711A1E8 Offset: 0x711A1E8 VA: 0x711A1E8 Slot: 88
	public override void UnRegisterIBEvent(EventID eventID, EventDispatcher.IBEventHandler eventHandler) { }

	// RVA: 0x711A25C Offset: 0x711A25C VA: 0x711A25C Slot: 89
	public override void RegisterSBEvent(EventID eventID, EventDispatcher.SBEventHandler eventHandler) { }

	// RVA: 0x711A2D0 Offset: 0x711A2D0 VA: 0x711A2D0 Slot: 90
	public override void UnRegisterSBEvent(EventID eventID, EventDispatcher.SBEventHandler eventHandler) { }

	// RVA: 0x711A344 Offset: 0x711A344 VA: 0x711A344 Slot: 91
	public override void RegisterBBEvent(EventID eventID, EventDispatcher.BBEventHandler eventHandler) { }

	// RVA: 0x711A3B8 Offset: 0x711A3B8 VA: 0x711A3B8 Slot: 92
	public override void UnRegisterBBEvent(EventID eventID, EventDispatcher.BBEventHandler eventHandler) { }

	// RVA: 0x711A42C Offset: 0x711A42C VA: 0x711A42C Slot: 93
	public override void RegisterUlBEvent(EventID eventID, EventDispatcher.UlBEventHandler eventHandler) { }

	// RVA: 0x711A4A0 Offset: 0x711A4A0 VA: 0x711A4A0 Slot: 94
	public override void UnRegisterUlBEvent(EventID eventID, EventDispatcher.UlBEventHandler eventHandler) { }

	// RVA: 0x711A514 Offset: 0x711A514 VA: 0x711A514 Slot: 95
	public override void RegisterIFEvent(EventID eventID, EventDispatcher.IFEventHandler eventHandler) { }

	// RVA: 0x711A588 Offset: 0x711A588 VA: 0x711A588 Slot: 96
	public override void UnRegisterIFEvent(EventID eventID, EventDispatcher.IFEventHandler eventHandler) { }

	// RVA: 0x711A5FC Offset: 0x711A5FC VA: 0x711A5FC Slot: 97
	public override void RegisterFFEvent(EventID eventID, EventDispatcher.FFEventHandler eventHandler) { }

	// RVA: 0x711A670 Offset: 0x711A670 VA: 0x711A670 Slot: 98
	public override void UnRegisterFFEvent(EventID eventID, EventDispatcher.FFEventHandler eventHandler) { }

	// RVA: 0x711A6E4 Offset: 0x711A6E4 VA: 0x711A6E4 Slot: 99
	public override void RegisterFBEvent(EventID eventID, EventDispatcher.FBEventHandler eventHandler) { }

	// RVA: 0x711A758 Offset: 0x711A758 VA: 0x711A758 Slot: 100
	public override void UnRegisterFBEvent(EventID eventID, EventDispatcher.FBEventHandler eventHandler) { }

	// RVA: 0x711A7CC Offset: 0x711A7CC VA: 0x711A7CC Slot: 101
	public override void RegisterSSEvent(EventID eventID, EventDispatcher.SSEventHandler eventHandler) { }

	// RVA: 0x711A840 Offset: 0x711A840 VA: 0x711A840 Slot: 102
	public override void UnRegisterSSEvent(EventID eventID, EventDispatcher.SSEventHandler eventHandler) { }

	// RVA: 0x711A8B4 Offset: 0x711A8B4 VA: 0x711A8B4 Slot: 103
	public override void RegisterISEvent(EventID eventID, EventDispatcher.ISEventHandler eventHandler) { }

	// RVA: 0x711A928 Offset: 0x711A928 VA: 0x711A928 Slot: 104
	public override void UnRegisterISEvent(EventID eventID, EventDispatcher.ISEventHandler eventHandler) { }

	// RVA: 0x711A99C Offset: 0x711A99C VA: 0x711A99C Slot: 105
	public override void RegisterSUEvent(EventID eventID, EventDispatcher.SUEventHandler eventHandler) { }

	// RVA: 0x711AA10 Offset: 0x711AA10 VA: 0x711AA10 Slot: 106
	public override void UnRegisterSUEvent(EventID eventID, EventDispatcher.SUEventHandler eventHandler) { }

	// RVA: 0x711AA84 Offset: 0x711AA84 VA: 0x711AA84 Slot: 107
	public override void RegisterUBtEvent(EventID eventID, EventDispatcher.UBtEventHandler eventHandler) { }

	// RVA: 0x711AAF8 Offset: 0x711AAF8 VA: 0x711AAF8 Slot: 108
	public override void UnRegisterUBtEvent(EventID eventID, EventDispatcher.UBtEventHandler eventHandler) { }

	// RVA: 0x711AB6C Offset: 0x711AB6C VA: 0x711AB6C Slot: 109
	public override void RegisterUFEvent(EventID eventID, EventDispatcher.UFEventHandler eventHandler) { }

	// RVA: 0x711ABE0 Offset: 0x711ABE0 VA: 0x711ABE0 Slot: 110
	public override void UnRegisterUFEvent(EventID eventID, EventDispatcher.UFEventHandler eventHandler) { }

	// RVA: 0x711AC54 Offset: 0x711AC54 VA: 0x711AC54 Slot: 111
	public override void RegisterUlIEvent(EventID eventID, EventDispatcher.UlIEventHandler eventHandler) { }

	// RVA: 0x711ACC8 Offset: 0x711ACC8 VA: 0x711ACC8 Slot: 112
	public override void UnRegisterUlIEvent(EventID eventID, EventDispatcher.UlIEventHandler eventHandler) { }

	// RVA: 0x711AD3C Offset: 0x711AD3C VA: 0x711AD3C Slot: 113
	public override void RegisterSFEvent(EventID eventID, EventDispatcher.SFEventHandler eventHandler) { }

	// RVA: 0x711ADB0 Offset: 0x711ADB0 VA: 0x711ADB0 Slot: 114
	public override void UnRegisterSFEvent(EventID eventID, EventDispatcher.SFEventHandler eventHandler) { }

	// RVA: 0x711AE24 Offset: 0x711AE24 VA: 0x711AE24 Slot: 115
	public override void RegisterUUlEvent(EventID eventID, EventDispatcher.UUlEventHandler eventHandler) { }

	// RVA: 0x711AE98 Offset: 0x711AE98 VA: 0x711AE98 Slot: 116
	public override void UnRegisterUUlEvent(EventID eventID, EventDispatcher.UUlEventHandler eventHandler) { }

	// RVA: 0x711AF0C Offset: 0x711AF0C VA: 0x711AF0C Slot: 117
	public override void RegisterUsBEvent(EventID eventID, EventDispatcher.UsBEventHandler eventHandler) { }

	// RVA: 0x711AF80 Offset: 0x711AF80 VA: 0x711AF80 Slot: 118
	public override void UnRegisterUsBEvent(EventID eventID, EventDispatcher.UsBEventHandler eventHandler) { }

	// RVA: 0x711AFF4 Offset: 0x711AFF4 VA: 0x711AFF4 Slot: 119
	public override void RegisterBtBtEvent(EventID eventID, EventDispatcher.BtBtEventHandler eventHandler) { }

	// RVA: 0x711B068 Offset: 0x711B068 VA: 0x711B068 Slot: 120
	public override void UnRegisterBtBtEvent(EventID eventID, EventDispatcher.BtBtEventHandler eventHandler) { }

	// RVA: 0x711B0DC Offset: 0x711B0DC VA: 0x711B0DC Slot: 121
	public override void RegisterUsUsEvent(EventID eventID, EventDispatcher.UsUsEventHandler eventHandler) { }

	// RVA: 0x711B150 Offset: 0x711B150 VA: 0x711B150 Slot: 122
	public override void UnRegisterUsUsEvent(EventID eventID, EventDispatcher.UsUsEventHandler eventHandler) { }

	// RVA: 0x711B1C4 Offset: 0x711B1C4 VA: 0x711B1C4 Slot: 123
	public override void RegisterUUsEvent(EventID eventID, EventDispatcher.UUsEventHandler eventHandler) { }

	// RVA: 0x711B238 Offset: 0x711B238 VA: 0x711B238 Slot: 124
	public override void UnRegisterUUsEvent(EventID eventID, EventDispatcher.UUsEventHandler eventHandler) { }

	// RVA: 0x711B2AC Offset: 0x711B2AC VA: 0x711B2AC Slot: 125
	public override void RegisterIBtEvent(EventID eventID, EventDispatcher.IBtEventHandler eventHandler) { }

	// RVA: 0x711B320 Offset: 0x711B320 VA: 0x711B320 Slot: 126
	public override void UnRegisterIBtEvent(EventID eventID, EventDispatcher.IBtEventHandler eventHandler) { }

	// RVA: 0x711B394 Offset: 0x711B394 VA: 0x711B394 Slot: 127
	public override void RegisterFBtEvent(EventID eventID, EventDispatcher.FBtEventHandler eventHandler) { }

	// RVA: 0x711B408 Offset: 0x711B408 VA: 0x711B408 Slot: 128
	public override void UnRegisterFBtEvent(EventID eventID, EventDispatcher.FBtEventHandler eventHandler) { }

	// RVA: 0x711B47C Offset: 0x711B47C VA: 0x711B47C Slot: 129
	public override void RegisterLUlEvent(EventID eventID, EventDispatcher.LUlEventHandler eventHandler) { }

	// RVA: 0x711B4F0 Offset: 0x711B4F0 VA: 0x711B4F0 Slot: 130
	public override void UnRegisterLUlEvent(EventID eventID, EventDispatcher.LUlEventHandler eventHandler) { }

	// RVA: -1 Offset: -1 Slot: 131
	public override void DispatchTEvent<T>(EventID eventID, T ctx) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794BE8C Offset: 0x794BE8C VA: 0x794BE8C
	|-EventDispatcherOpt.DispatchTEvent<object>
	*/

	// RVA: -1 Offset: -1 Slot: 132
	public override void RegisterTEvent<T>(EventID eventID, EventDispatcher.TEventHandler<T> eventHandler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794CBF4 Offset: 0x794CBF4 VA: 0x794CBF4
	|-EventDispatcherOpt.RegisterTEvent<object>
	*/

	// RVA: -1 Offset: -1 Slot: 133
	public override void UnRegisterTEvent<T>(EventID eventID, EventDispatcher.TEventHandler<T> eventHandler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794D2DC Offset: 0x794D2DC VA: 0x794D2DC
	|-EventDispatcherOpt.UnRegisterTEvent<object>
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PendingHandler<T> // TypeDefIndex: 38694
{

	// Fields
	public T handler; // 0x0
	public bool isPending; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B1C58 Offset: 0x84B1C58 VA: 0x84B1C58
	|-EventDispatcherOpt.PendingHandler<object>..ctor
	|
	|-RVA: 0x84B1C60 Offset: 0x84B1C60 VA: 0x84B1C60
	|-EventDispatcherOpt.PendingHandler<__Il2CppFullySharedGenericType>..ctor
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class EventHandlerContainers<T> // TypeDefIndex: 38695
{

	// Fields
	public List<T> handlers; // 0x0
	public List<EventDispatcherOpt.PendingHandler<T>> pendings; // 0x0
	private int processingDepth; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	private void Pending(T handler, bool isPending) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80735E0 Offset: 0x80735E0 VA: 0x80735E0
	|-EventDispatcherOpt.EventHandlerContainers<object>.Pending
	|
	|-RVA: 0x8073CFC Offset: 0x8073CFC VA: 0x8073CFC
	|-EventDispatcherOpt.EventHandlerContainers<__Il2CppFullySharedGenericType>.Pending
	*/

	// RVA: -1 Offset: -1
	public void Add(T handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8073808 Offset: 0x8073808 VA: 0x8073808
	|-EventDispatcherOpt.EventHandlerContainers<object>.Add
	|
	|-RVA: 0x807405C Offset: 0x807405C VA: 0x807405C
	|-EventDispatcherOpt.EventHandlerContainers<__Il2CppFullySharedGenericType>.Add
	*/

	// RVA: -1 Offset: -1
	public void Remove(T handler) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80739B8 Offset: 0x80739B8 VA: 0x80739B8
	|-EventDispatcherOpt.EventHandlerContainers<object>.Remove
	|
	|-RVA: 0x80743B8 Offset: 0x80743B8 VA: 0x80743B8
	|-EventDispatcherOpt.EventHandlerContainers<__Il2CppFullySharedGenericType>.Remove
	*/

	// RVA: -1 Offset: -1
	public void PreProcess() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8073A58 Offset: 0x8073A58 VA: 0x8073A58
	|-EventDispatcherOpt.EventHandlerContainers<object>.PreProcess
	|
	|-RVA: 0x8074620 Offset: 0x8074620 VA: 0x8074620
	|-EventDispatcherOpt.EventHandlerContainers<__Il2CppFullySharedGenericType>.PreProcess
	*/

	// RVA: -1 Offset: -1
	public void PostProcess() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8073A68 Offset: 0x8073A68 VA: 0x8073A68
	|-EventDispatcherOpt.EventHandlerContainers<object>.PostProcess
	|
	|-RVA: 0x8074630 Offset: 0x8074630 VA: 0x8074630
	|-EventDispatcherOpt.EventHandlerContainers<__Il2CppFullySharedGenericType>.PostProcess
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8073CF4 Offset: 0x8073CF4 VA: 0x8073CF4
	|-EventDispatcherOpt.EventHandlerContainers<object>..ctor
	|
	|-RVA: 0x8074B28 Offset: 0x8074B28 VA: 0x8074B28
	|-EventDispatcherOpt.EventHandlerContainers<__Il2CppFullySharedGenericType>..ctor
	*/
}
