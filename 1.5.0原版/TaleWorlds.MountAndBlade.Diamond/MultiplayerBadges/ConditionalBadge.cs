using System;
using System.Collections.Generic;
using System.Xml;

namespace TaleWorlds.MountAndBlade.Diamond.MultiplayerBadges
{
	// Token: 0x0200016B RID: 363
	public class ConditionalBadge : Badge
	{
		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000A08 RID: 2568 RVA: 0x00010262 File Offset: 0x0000E462
		// (set) Token: 0x06000A09 RID: 2569 RVA: 0x0001026A File Offset: 0x0000E46A
		public IReadOnlyList<BadgeCondition> BadgeConditions { get; private set; }

		// Token: 0x06000A0A RID: 2570 RVA: 0x00010273 File Offset: 0x0000E473
		public ConditionalBadge(int index, BadgeType badgeType) : base(index, badgeType)
		{
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x00010280 File Offset: 0x0000E480
		public override void Deserialize(XmlNode node)
		{
			base.Deserialize(node);
			List<BadgeCondition> list = new List<BadgeCondition>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.Name == "Condition")
				{
					BadgeCondition item = new BadgeCondition(list.Count, xmlNode);
					list.Add(item);
				}
			}
			this.BadgeConditions = list;
		}
	}
}
