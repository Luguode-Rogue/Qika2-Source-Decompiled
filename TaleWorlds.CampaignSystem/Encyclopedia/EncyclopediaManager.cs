using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.CampaignSystem.Encyclopedia
{
	// Token: 0x0200017F RID: 383
	public class EncyclopediaManager
	{
		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06001BF6 RID: 7158 RVA: 0x00090690 File Offset: 0x0008E890
		// (set) Token: 0x06001BF7 RID: 7159 RVA: 0x00090698 File Offset: 0x0008E898
		public IViewDataTracker ViewDataTracker { get; private set; }

		// Token: 0x06001BF8 RID: 7160 RVA: 0x000906A4 File Offset: 0x0008E8A4
		public void CreateEncyclopediaPages()
		{
			this._pages = new Dictionary<Type, EncyclopediaPage>();
			this.ViewDataTracker = Campaign.Current.GetCampaignBehavior<IViewDataTracker>();
			List<Type> list = new List<Type>();
			List<Assembly> list2 = new List<Assembly>();
			Assembly assembly = typeof(EncyclopediaModelBase).Assembly;
			list2.Add(assembly);
			foreach (Assembly assembly2 in AppDomain.CurrentDomain.GetAssemblies())
			{
				AssemblyName[] referencedAssemblies = assembly2.GetReferencedAssemblies();
				for (int j = 0; j < referencedAssemblies.Length; j++)
				{
					if (referencedAssemblies[j].ToString() == assembly.GetName().ToString())
					{
						list2.Add(assembly2);
						break;
					}
				}
			}
			foreach (Assembly assembly3 in list2)
			{
				list.AddRange(assembly3.GetTypesSafe(null));
			}
			foreach (Type type in list)
			{
				if (typeof(EncyclopediaPage).IsAssignableFrom(type))
				{
					object[] customAttributesSafe = type.GetCustomAttributesSafe(typeof(OverrideEncyclopediaModel), false);
					for (int i = 0; i < customAttributesSafe.Length; i++)
					{
						OverrideEncyclopediaModel overrideEncyclopediaModel = customAttributesSafe[i] as OverrideEncyclopediaModel;
						if (overrideEncyclopediaModel != null)
						{
							EncyclopediaPage value = Activator.CreateInstance(type) as EncyclopediaPage;
							foreach (Type key in overrideEncyclopediaModel.PageTargetTypes)
							{
								this._pages.Add(key, value);
							}
						}
					}
				}
			}
			foreach (Type type2 in list)
			{
				if (typeof(EncyclopediaPage).IsAssignableFrom(type2))
				{
					object[] customAttributesSafe = type2.GetCustomAttributesSafe(typeof(EncyclopediaModel), false);
					for (int i = 0; i < customAttributesSafe.Length; i++)
					{
						EncyclopediaModel encyclopediaModel = customAttributesSafe[i] as EncyclopediaModel;
						if (encyclopediaModel != null)
						{
							EncyclopediaPage value2 = Activator.CreateInstance(type2) as EncyclopediaPage;
							foreach (Type key2 in encyclopediaModel.PageTargetTypes)
							{
								if (!this._pages.ContainsKey(key2))
								{
									this._pages.Add(key2, value2);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06001BF9 RID: 7161 RVA: 0x00090940 File Offset: 0x0008EB40
		public IEnumerable<EncyclopediaPage> GetEncyclopediaPages()
		{
			return this._pages.Values.Distinct<EncyclopediaPage>();
		}

		// Token: 0x06001BFA RID: 7162 RVA: 0x00090952 File Offset: 0x0008EB52
		public EncyclopediaPage GetPageOf(Type type)
		{
			return this._pages[type];
		}

		// Token: 0x06001BFB RID: 7163 RVA: 0x00090960 File Offset: 0x0008EB60
		public string GetIdentifier(Type type)
		{
			return this._pages[type].GetIdentifier(type);
		}

		// Token: 0x06001BFC RID: 7164 RVA: 0x00090974 File Offset: 0x0008EB74
		public void GoToLink(string pageType, string stringID)
		{
			if (this._executeLink == null || string.IsNullOrEmpty(pageType))
			{
				return;
			}
			if (pageType == "Home" || pageType == "LastPage")
			{
				this._executeLink(pageType, null);
				return;
			}
			if (pageType == "ListPage")
			{
				EncyclopediaPage arg = Campaign.Current.EncyclopediaManager.GetEncyclopediaPages().FirstOrDefault((EncyclopediaPage e) => e.HasIdentifier(stringID));
				this._executeLink(pageType, arg);
				return;
			}
			EncyclopediaPage encyclopediaPage = Campaign.Current.EncyclopediaManager.GetEncyclopediaPages().FirstOrDefault((EncyclopediaPage e) => e.HasIdentifier(pageType));
			MBObjectBase @object = encyclopediaPage.GetObject(pageType, stringID);
			if (encyclopediaPage != null && encyclopediaPage.IsValidEncyclopediaItem(@object))
			{
				this._executeLink(pageType, @object);
			}
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x00090A80 File Offset: 0x0008EC80
		public void GoToLink(string link)
		{
			int num = link.IndexOf('-');
			if (num > 0)
			{
				string pageType = link.Substring(0, num);
				string stringID = link.Substring(num + 1);
				this.GoToLink(pageType, stringID);
				return;
			}
			Debug.FailedAssert("Failed to resolve encyclopedia link: " + link, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\Encyclopedia\\EncyclopediaManager.cs", "GoToLink", 165);
		}

		// Token: 0x06001BFE RID: 7166 RVA: 0x00090AD5 File Offset: 0x0008ECD5
		public void SetLinkCallback(Action<string, object> ExecuteLink)
		{
			this._executeLink = ExecuteLink;
		}

		// Token: 0x04000955 RID: 2389
		private Dictionary<Type, EncyclopediaPage> _pages;

		// Token: 0x04000957 RID: 2391
		public const string HOME_ID = "Home";

		// Token: 0x04000958 RID: 2392
		public const string LIST_PAGE_ID = "ListPage";

		// Token: 0x04000959 RID: 2393
		public const string LAST_PAGE_ID = "LastPage";

		// Token: 0x0400095A RID: 2394
		private Action<string, object> _executeLink;
	}
}
