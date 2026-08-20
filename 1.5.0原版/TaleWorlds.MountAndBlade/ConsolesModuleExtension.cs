using System;
using System.Collections.Generic;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.ModuleManager;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000209 RID: 521
	public class ConsolesModuleExtension : IPlatformModuleExtension
	{
		// Token: 0x06001E60 RID: 7776 RVA: 0x000687C8 File Offset: 0x000669C8
		public ConsolesModuleExtension()
		{
			this._modulePaths = new List<string>();
		}

		// Token: 0x06001E61 RID: 7777 RVA: 0x000687DC File Offset: 0x000669DC
		public void Initialize(List<string> args)
		{
			string platformModulePaths = Utilities.GetPlatformModulePaths();
			Debug.Print("ConsolesModuleExtension::Initialize::" + platformModulePaths + "\n", 0, Debug.DebugColor.White, 17592186044416UL);
			if (platformModulePaths.Length > 0)
			{
				this._modulePaths = new List<string>(platformModulePaths.Split(new char[]
				{
					'$'
				}));
				return;
			}
			this._modulePaths = new List<string>();
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x00068841 File Offset: 0x00066A41
		public string[] GetModulePaths()
		{
			return this._modulePaths.ToArray();
		}

		// Token: 0x06001E63 RID: 7779 RVA: 0x0006884E File Offset: 0x00066A4E
		public void Destroy()
		{
		}

		// Token: 0x06001E64 RID: 7780 RVA: 0x00068850 File Offset: 0x00066A50
		public void SetLauncherMode(bool isLauncherModeActive)
		{
		}

		// Token: 0x06001E65 RID: 7781 RVA: 0x00068852 File Offset: 0x00066A52
		public bool CheckEntitlement(string title)
		{
			return true;
		}

		// Token: 0x04000A61 RID: 2657
		private List<string> _modulePaths;
	}
}
