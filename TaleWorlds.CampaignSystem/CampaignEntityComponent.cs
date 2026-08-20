using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x0200003B RID: 59
	public class CampaignEntityComponent : IEntityComponent
	{
		// Token: 0x060003EF RID: 1007 RVA: 0x0001F64B File Offset: 0x0001D84B
		void IEntityComponent.OnInitialize()
		{
			this.OnInitialize();
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0001F653 File Offset: 0x0001D853
		void IEntityComponent.OnFinalize()
		{
			this.OnFinalize();
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0001F65B File Offset: 0x0001D85B
		protected virtual void OnInitialize()
		{
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0001F65D File Offset: 0x0001D85D
		protected virtual void OnFinalize()
		{
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0001F65F File Offset: 0x0001D85F
		public virtual void OnTick(float realDt, float dt)
		{
		}
	}
}
