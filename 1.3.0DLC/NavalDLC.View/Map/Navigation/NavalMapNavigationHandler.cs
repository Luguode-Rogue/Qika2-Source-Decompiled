using System;
using System.Collections.Generic;
using System.Linq;
using SandBox.View.Map.Navigation;
using TaleWorlds.CampaignSystem;

namespace NavalDLC.View.Map.Navigation
{
	// Token: 0x02000037 RID: 55
	public class NavalMapNavigationHandler : MapNavigationHandler
	{
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x0000D246 File Offset: 0x0000B446
		// (set) Token: 0x060001AA RID: 426 RVA: 0x0000D24E File Offset: 0x0000B44E
		public ManageFleetNavigationElement ManageFleetNavigationElement { get; private set; }

		// Token: 0x060001AB RID: 427 RVA: 0x0000D257 File Offset: 0x0000B457
		protected override INavigationElement[] OnCreateElements()
		{
			this.ManageFleetNavigationElement = new ManageFleetNavigationElement(this);
			List<INavigationElement> list = base.OnCreateElements().ToList<INavigationElement>();
			list.Insert(3, this.ManageFleetNavigationElement);
			return list.ToArray();
		}
	}
}
