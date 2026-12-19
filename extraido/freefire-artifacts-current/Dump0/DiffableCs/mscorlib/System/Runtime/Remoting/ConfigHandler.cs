// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting
internal class ConfigHandler : SmallXmlParser.IContentHandler // TypeDefIndex: 40594
{

	// Fields
	private ArrayList typeEntries; // 0x10
	private ArrayList channelInstances; // 0x18
	private ChannelData currentChannel; // 0x20
	private Stack currentProviderData; // 0x28
	private string currentClientUrl; // 0x30
	private string appName; // 0x38
	private string currentXmlPath; // 0x40
	private bool onlyDelayedChannels; // 0x48

	// Methods

	// RVA: 0x89F9450 Offset: 0x89F9450 VA: 0x89F9450
	public void .ctor(bool onlyDelayedChannels) { }

	// RVA: 0x89FD280 Offset: 0x89FD280 VA: 0x89FD280
	private void ValidatePath(string element, string[] paths) { }

	// RVA: 0x89FD37C Offset: 0x89FD37C VA: 0x89FD37C
	private bool CheckPath(string path) { }

	// RVA: 0x89FD4B0 Offset: 0x89FD4B0 VA: 0x89FD4B0 Slot: 4
	public void OnStartParsing(SmallXmlParser parser) { }

	// RVA: 0x89FD4B4 Offset: 0x89FD4B4 VA: 0x89FD4B4 Slot: 8
	public void OnProcessingInstruction(string name, string text) { }

	// RVA: 0x89FD4B8 Offset: 0x89FD4B8 VA: 0x89FD4B8 Slot: 10
	public void OnIgnorableWhitespace(string s) { }

	// RVA: 0x89FD4BC Offset: 0x89FD4BC VA: 0x89FD4BC Slot: 6
	public void OnStartElement(string name, SmallXmlParser.IAttrList attrs) { }

	// RVA: 0x89FD684 Offset: 0x89FD684 VA: 0x89FD684
	public void ParseElement(string name, SmallXmlParser.IAttrList attrs) { }

	// RVA: 0x8A004C0 Offset: 0x8A004C0 VA: 0x8A004C0 Slot: 7
	public void OnEndElement(string name) { }

	// RVA: 0x89FE658 Offset: 0x89FE658 VA: 0x89FE658
	private void ReadCustomProviderData(string name, SmallXmlParser.IAttrList attrs) { }

	// RVA: 0x89FEADC Offset: 0x89FEADC VA: 0x89FEADC
	private void ReadLifetine(SmallXmlParser.IAttrList attrs) { }

	// RVA: 0x8A0057C Offset: 0x8A0057C VA: 0x8A0057C
	private TimeSpan ParseTime(string s) { }

	// RVA: 0x89FF0D0 Offset: 0x89FF0D0 VA: 0x89FF0D0
	private void ReadChannel(SmallXmlParser.IAttrList attrs, bool isTemplate) { }

	// RVA: 0x89FF5F8 Offset: 0x89FF5F8 VA: 0x89FF5F8
	private ProviderData ReadProvider(string name, SmallXmlParser.IAttrList attrs, bool isTemplate) { }

	// RVA: 0x89FFDE4 Offset: 0x89FFDE4 VA: 0x89FFDE4
	private void ReadClientActivated(SmallXmlParser.IAttrList attrs) { }

	// RVA: 0x89FFF34 Offset: 0x89FFF34 VA: 0x89FFF34
	private void ReadServiceActivated(SmallXmlParser.IAttrList attrs) { }

	// RVA: 0x89FFAE8 Offset: 0x89FFAE8 VA: 0x89FFAE8
	private void ReadClientWellKnown(SmallXmlParser.IAttrList attrs) { }

	// RVA: 0x89FFBEC Offset: 0x89FFBEC VA: 0x89FFBEC
	private void ReadServiceWellKnown(SmallXmlParser.IAttrList attrs) { }

	// RVA: 0x8A0000C Offset: 0x8A0000C VA: 0x8A0000C
	private void ReadInteropXml(SmallXmlParser.IAttrList attrs, bool isElement) { }

	// RVA: 0x8A001E4 Offset: 0x8A001E4 VA: 0x8A001E4
	private void ReadPreload(SmallXmlParser.IAttrList attrs) { }

	// RVA: 0x8A00BBC Offset: 0x8A00BBC VA: 0x8A00BBC
	private string GetNotNull(SmallXmlParser.IAttrList attrs, string name) { }

	// RVA: 0x8A00D18 Offset: 0x8A00D18 VA: 0x8A00D18
	private string ExtractAssembly(ref string type) { }

	// RVA: 0x8A018D0 Offset: 0x8A018D0 VA: 0x8A018D0 Slot: 9
	public void OnChars(string ch) { }

	// RVA: 0x8A018D4 Offset: 0x8A018D4 VA: 0x8A018D4 Slot: 5
	public void OnEndParsing(SmallXmlParser parser) { }
}
