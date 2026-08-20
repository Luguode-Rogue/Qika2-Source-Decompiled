using System;

namespace TaleWorlds.CampaignSystem.Encyclopedia
{
	// Token: 0x02000184 RID: 388
	public abstract class EncyclopediaModelBase : Attribute
	{
		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06001C25 RID: 7205 RVA: 0x00090DD9 File Offset: 0x0008EFD9
		// (set) Token: 0x06001C26 RID: 7206 RVA: 0x00090DE1 File Offset: 0x0008EFE1
		public Type[] PageTargetTypes { get; private set; }

		// Token: 0x06001C27 RID: 7207 RVA: 0x00090DEA File Offset: 0x0008EFEA
		public EncyclopediaModelBase(Type[] pageTargetTypes)
		{
			this.PageTargetTypes = pageTargetTypes;
		}
	}
}
