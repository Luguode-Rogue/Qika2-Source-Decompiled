using System;
using System.Globalization;
using System.Xml;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Diamond.MultiplayerBadges
{
	// Token: 0x02000164 RID: 356
	public class Badge
	{
		// Token: 0x17000327 RID: 807
		// (get) Token: 0x060009D8 RID: 2520 RVA: 0x0000F449 File Offset: 0x0000D649
		public int Index { get; }

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x060009D9 RID: 2521 RVA: 0x0000F451 File Offset: 0x0000D651
		public BadgeType Type { get; }

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x0000F459 File Offset: 0x0000D659
		// (set) Token: 0x060009DB RID: 2523 RVA: 0x0000F461 File Offset: 0x0000D661
		public string StringId { get; private set; }

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x060009DC RID: 2524 RVA: 0x0000F46A File Offset: 0x0000D66A
		// (set) Token: 0x060009DD RID: 2525 RVA: 0x0000F472 File Offset: 0x0000D672
		public string GroupId { get; private set; }

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x060009DE RID: 2526 RVA: 0x0000F47B File Offset: 0x0000D67B
		// (set) Token: 0x060009DF RID: 2527 RVA: 0x0000F483 File Offset: 0x0000D683
		public TextObject Name { get; private set; }

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x060009E0 RID: 2528 RVA: 0x0000F48C File Offset: 0x0000D68C
		// (set) Token: 0x060009E1 RID: 2529 RVA: 0x0000F494 File Offset: 0x0000D694
		public TextObject Description { get; private set; }

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x060009E2 RID: 2530 RVA: 0x0000F49D File Offset: 0x0000D69D
		// (set) Token: 0x060009E3 RID: 2531 RVA: 0x0000F4A5 File Offset: 0x0000D6A5
		public bool IsVisibleOnlyWhenEarned { get; private set; }

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x060009E4 RID: 2532 RVA: 0x0000F4AE File Offset: 0x0000D6AE
		// (set) Token: 0x060009E5 RID: 2533 RVA: 0x0000F4B6 File Offset: 0x0000D6B6
		public DateTime PeriodStart { get; private set; }

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x060009E6 RID: 2534 RVA: 0x0000F4BF File Offset: 0x0000D6BF
		// (set) Token: 0x060009E7 RID: 2535 RVA: 0x0000F4C7 File Offset: 0x0000D6C7
		public DateTime PeriodEnd { get; private set; }

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x060009E8 RID: 2536 RVA: 0x0000F4D0 File Offset: 0x0000D6D0
		public bool IsActive
		{
			get
			{
				return DateTime.UtcNow >= this.PeriodStart && DateTime.UtcNow <= this.PeriodEnd;
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x060009E9 RID: 2537 RVA: 0x0000F4F6 File Offset: 0x0000D6F6
		public bool IsTimed
		{
			get
			{
				return this.PeriodStart > DateTime.MinValue || this.PeriodEnd < DateTime.MaxValue;
			}
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x0000F51C File Offset: 0x0000D71C
		public Badge(int index, BadgeType badgeType)
		{
			this.Index = index;
			this.Type = badgeType;
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x0000F534 File Offset: 0x0000D734
		public virtual void Deserialize(XmlNode node)
		{
			this.StringId = node.Attributes["id"].Value;
			XmlAttributeCollection attributes = node.Attributes;
			string text;
			if (attributes == null)
			{
				text = null;
			}
			else
			{
				XmlAttribute xmlAttribute = attributes["group_id"];
				text = ((xmlAttribute != null) ? xmlAttribute.Value : null);
			}
			string text2 = text;
			this.GroupId = (string.IsNullOrWhiteSpace(text2) ? null : text2);
			string value = node.Attributes["name"].Value;
			string value2 = node.Attributes["description"].Value;
			XmlAttribute xmlAttribute2 = node.Attributes["is_visible_only_when_earned"];
			this.IsVisibleOnlyWhenEarned = Convert.ToBoolean((xmlAttribute2 != null) ? xmlAttribute2.Value : null);
			XmlAttribute xmlAttribute3 = node.Attributes["period_start"];
			DateTime value3;
			this.PeriodStart = (DateTime.TryParse((xmlAttribute3 != null) ? xmlAttribute3.Value : null, CultureInfo.InvariantCulture, DateTimeStyles.None, out value3) ? DateTime.SpecifyKind(value3, DateTimeKind.Utc) : DateTime.MinValue);
			XmlAttribute xmlAttribute4 = node.Attributes["period_end"];
			DateTime value4;
			this.PeriodEnd = (DateTime.TryParse((xmlAttribute4 != null) ? xmlAttribute4.Value : null, CultureInfo.InvariantCulture, DateTimeStyles.None, out value4) ? DateTime.SpecifyKind(value4, DateTimeKind.Utc) : DateTime.MaxValue);
			this.Name = new TextObject(value, null);
			this.Description = new TextObject(value2, null);
		}
	}
}
