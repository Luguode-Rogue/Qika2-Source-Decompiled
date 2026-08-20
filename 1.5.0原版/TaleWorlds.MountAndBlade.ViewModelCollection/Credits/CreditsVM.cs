using System;
using System.IO;
using System.Xml;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ModuleManager;
using TaleWorlds.MountAndBlade.ViewModelCollection.Input;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.Credits
{
	// Token: 0x02000083 RID: 131
	public class CreditsVM : ViewModel
	{
		// Token: 0x06000ACA RID: 2762 RVA: 0x00026729 File Offset: 0x00024929
		public CreditsVM()
		{
			this.ExitKey = InputKeyItemVM.CreateFromHotKey(HotKeyManager.GetCategory("GenericPanelGameKeyCategory").GetHotKey("Exit"), false);
			this.ExitText = new TextObject("{=exitMenuOption}Exit", null).ToString();
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x00026768 File Offset: 0x00024968
		private static CreditsItemVM CreateFromFile(string path)
		{
			CreditsItemVM result = null;
			try
			{
				if (File.Exists(path))
				{
					XmlDocument xmlDocument = new XmlDocument();
					XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
					xmlReaderSettings.IgnoreComments = true;
					using (XmlReader xmlReader = XmlReader.Create(new StreamReader(path), xmlReaderSettings))
					{
						xmlDocument.Load(xmlReader);
					}
					XmlNode xmlNode = null;
					for (int i = 0; i < xmlDocument.ChildNodes.Count; i++)
					{
						XmlNode xmlNode2 = xmlDocument.ChildNodes.Item(i);
						if (xmlNode2.NodeType == XmlNodeType.Element && xmlNode2.Name == "Credits")
						{
							xmlNode = xmlNode2;
							break;
						}
					}
					if (xmlNode != null)
					{
						result = CreditsVM.CreateItem(xmlNode);
					}
				}
			}
			catch (Exception ex)
			{
				Debug.Print("Could not load Credits xml from " + path + ". Exception: " + ex.Message, 0, Debug.DebugColor.White, 17592186044416UL);
				result = null;
			}
			return result;
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x00026860 File Offset: 0x00024A60
		public void FillFromFile(string path)
		{
			try
			{
				if (File.Exists(path))
				{
					XmlDocument xmlDocument = new XmlDocument();
					XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
					xmlReaderSettings.IgnoreComments = true;
					using (XmlReader xmlReader = XmlReader.Create(new StreamReader(path), xmlReaderSettings))
					{
						xmlDocument.Load(xmlReader);
					}
					XmlNode xmlNode = null;
					for (int i = 0; i < xmlDocument.ChildNodes.Count; i++)
					{
						XmlNode xmlNode2 = xmlDocument.ChildNodes.Item(i);
						if (xmlNode2.NodeType == XmlNodeType.Element && xmlNode2.Name == "Credits")
						{
							xmlNode = xmlNode2;
							break;
						}
					}
					if (xmlNode != null)
					{
						CreditsItemVM rootItem = CreditsVM.CreateItem(xmlNode);
						this._rootItem = rootItem;
					}
				}
			}
			catch (Exception ex)
			{
				Debug.Print("Could not load Credits xml. Exception: " + ex.Message, 0, Debug.DebugColor.White, 17592186044416UL);
			}
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x00026950 File Offset: 0x00024B50
		private static CreditsItemVM CreateItem(XmlNode node)
		{
			CreditsItemVM creditsItemVM = null;
			if (node.Name.ToLower() == "LoadFromFile".ToLower())
			{
				string value = node.Attributes["Name"].Value;
				string str = "";
				if (node.Attributes["PlatformSpecific"] != null && node.Attributes["PlatformSpecific"].Value.ToLower() == "true")
				{
					if (ApplicationPlatform.IsPlatformConsole())
					{
						str = "Console";
					}
					else
					{
						str = "PC";
					}
				}
				if (node.Attributes["ConsoleSpecific"] != null && node.Attributes["ConsoleSpecific"].Value.ToLower() == "true")
				{
					if (ApplicationPlatform.CurrentPlatform == Platform.Durango)
					{
						str = "XBox";
					}
					else if (ApplicationPlatform.CurrentPlatform == Platform.Orbis)
					{
						str = "PlayStation";
					}
					else
					{
						str = "PC";
					}
				}
				creditsItemVM = CreditsVM.CreateFromFile(ModuleHelper.GetModuleFullPath("Native") + "ModuleData/" + value + str + ".xml");
			}
			else
			{
				creditsItemVM = new CreditsItemVM();
				creditsItemVM.Type = node.Name;
				if (node.Attributes["Text"] != null)
				{
					creditsItemVM.Text = new TextObject(node.Attributes["Text"].Value, null).ToString();
				}
				else
				{
					creditsItemVM.Text = "";
				}
				foreach (object obj in node.ChildNodes)
				{
					CreditsItemVM item = CreditsVM.CreateItem((XmlNode)obj);
					creditsItemVM.Items.Add(item);
				}
			}
			return creditsItemVM;
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x00026B24 File Offset: 0x00024D24
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.ExitKey.OnFinalize();
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000ACF RID: 2767 RVA: 0x00026B37 File Offset: 0x00024D37
		// (set) Token: 0x06000AD0 RID: 2768 RVA: 0x00026B3F File Offset: 0x00024D3F
		[DataSourceProperty]
		public CreditsItemVM RootItem
		{
			get
			{
				return this._rootItem;
			}
			set
			{
				if (value != this._rootItem)
				{
					this._rootItem = value;
					base.OnPropertyChangedWithValue<CreditsItemVM>(value, "RootItem");
				}
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000AD1 RID: 2769 RVA: 0x00026B5D File Offset: 0x00024D5D
		// (set) Token: 0x06000AD2 RID: 2770 RVA: 0x00026B65 File Offset: 0x00024D65
		[DataSourceProperty]
		public InputKeyItemVM ExitKey
		{
			get
			{
				return this._exitKey;
			}
			set
			{
				if (value != this._exitKey)
				{
					this._exitKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "ExitKey");
				}
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000AD3 RID: 2771 RVA: 0x00026B83 File Offset: 0x00024D83
		// (set) Token: 0x06000AD4 RID: 2772 RVA: 0x00026B8B File Offset: 0x00024D8B
		[DataSourceProperty]
		public string ExitText
		{
			get
			{
				return this._exitText;
			}
			set
			{
				if (value != this._exitText)
				{
					this._exitText = value;
					base.OnPropertyChangedWithValue<string>(value, "ExitText");
				}
			}
		}

		// Token: 0x040004FA RID: 1274
		public CreditsItemVM _rootItem;

		// Token: 0x040004FB RID: 1275
		private InputKeyItemVM _exitKey;

		// Token: 0x040004FC RID: 1276
		private string _exitText;
	}
}
