using System;
using TaleWorlds.Library;

namespace TaleWorlds.Diamond.ClientApplication
{
	// Token: 0x02000043 RID: 67
	public abstract class DiamondClientApplicationObject
	{
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x00005C50 File Offset: 0x00003E50
		public DiamondClientApplication Application
		{
			get
			{
				return this._application;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00005C58 File Offset: 0x00003E58
		public ApplicationVersion ApplicationVersion
		{
			get
			{
				return this.Application.ApplicationVersion;
			}
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00005C65 File Offset: 0x00003E65
		protected DiamondClientApplicationObject(DiamondClientApplication application)
		{
			this._application = application;
		}

		// Token: 0x040000A9 RID: 169
		private DiamondClientApplication _application;
	}
}
