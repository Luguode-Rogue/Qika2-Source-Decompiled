using System;
using System.Collections.Generic;
using System.Xml;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Diamond.MultiplayerBadges
{
	// Token: 0x02000168 RID: 360
	public class BadgeCondition
	{
		// Token: 0x17000332 RID: 818
		// (get) Token: 0x060009EC RID: 2540 RVA: 0x0000F67E File Offset: 0x0000D87E
		// (set) Token: 0x060009ED RID: 2541 RVA: 0x0000F686 File Offset: 0x0000D886
		public ConditionType Type { get; private set; }

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x060009EE RID: 2542 RVA: 0x0000F68F File Offset: 0x0000D88F
		// (set) Token: 0x060009EF RID: 2543 RVA: 0x0000F697 File Offset: 0x0000D897
		public ConditionGroupType GroupType { get; private set; }

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x060009F0 RID: 2544 RVA: 0x0000F6A0 File Offset: 0x0000D8A0
		// (set) Token: 0x060009F1 RID: 2545 RVA: 0x0000F6A8 File Offset: 0x0000D8A8
		public TextObject Description { get; private set; }

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x060009F2 RID: 2546 RVA: 0x0000F6B1 File Offset: 0x0000D8B1
		// (set) Token: 0x060009F3 RID: 2547 RVA: 0x0000F6B9 File Offset: 0x0000D8B9
		public string StringId { get; private set; }

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x060009F4 RID: 2548 RVA: 0x0000F6C2 File Offset: 0x0000D8C2
		// (set) Token: 0x060009F5 RID: 2549 RVA: 0x0000F6CA File Offset: 0x0000D8CA
		public IReadOnlyDictionary<string, string> Parameters { get; private set; }

		// Token: 0x060009F6 RID: 2550 RVA: 0x0000F6D4 File Offset: 0x0000D8D4
		public BadgeCondition(int index, XmlNode node)
		{
			XmlAttributeCollection attributes = node.Attributes;
			ConditionType type;
			if (!Enum.TryParse<ConditionType>((attributes != null) ? attributes["type"].Value : null, true, out type))
			{
				type = ConditionType.Custom;
				Debug.FailedAssert("No 'type' was provided for a condition", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Diamond\\MultiplayerBadges\\BadgeCondition.cs", ".ctor", 47);
			}
			this.Type = type;
			ConditionGroupType groupType = ConditionGroupType.Any;
			XmlAttributeCollection attributes2 = node.Attributes;
			bool flag;
			if (attributes2 == null)
			{
				flag = (null != null);
			}
			else
			{
				XmlAttribute xmlAttribute = attributes2["group_type"];
				flag = (((xmlAttribute != null) ? xmlAttribute.Value : null) != null);
			}
			if (flag && !Enum.TryParse<ConditionGroupType>(node.Attributes["group_type"].Value, true, out groupType))
			{
				Debug.FailedAssert("Provided 'group_type' was wrong for a condition", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Diamond\\MultiplayerBadges\\BadgeCondition.cs", ".ctor", 54);
			}
			this.GroupType = groupType;
			XmlAttributeCollection attributes3 = node.Attributes;
			this.Description = new TextObject((attributes3 != null) ? attributes3["description"].Value : null, null);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.Name == "Parameter")
				{
					string key = xmlNode.Attributes["name"].Value.Trim();
					string value = xmlNode.Attributes["value"].Value.Trim();
					dictionary[key] = value;
				}
			}
			this.Parameters = dictionary;
			XmlAttributeCollection attributes4 = node.Attributes;
			string stringId;
			if (attributes4 == null)
			{
				stringId = null;
			}
			else
			{
				XmlAttribute xmlAttribute2 = attributes4["id"];
				stringId = ((xmlAttribute2 != null) ? xmlAttribute2.Value : null);
			}
			this.StringId = stringId;
			string str;
			if (this.StringId == null && this.Parameters.TryGetValue("property", out str))
			{
				this.StringId = str + ((this.GroupType == ConditionGroupType.Party) ? ".Party" : ((this.GroupType == ConditionGroupType.Solo) ? ".Solo" : ""));
			}
			if (this.StringId == null)
			{
				this.StringId = "condition." + index;
			}
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x0000F8FC File Offset: 0x0000DAFC
		public bool Check(string value)
		{
			ConditionType type = this.Type;
			if (type != ConditionType.PlayerData)
			{
				return false;
			}
			string b;
			if (!this.Parameters.TryGetValue("value", out b))
			{
				Debug.FailedAssert("Given condition doesn't have a value parameter", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Diamond\\MultiplayerBadges\\BadgeCondition.cs", "Check", 94);
				return false;
			}
			return value == b;
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x0000F94C File Offset: 0x0000DB4C
		public bool Check(int value)
		{
			ConditionType type = this.Type;
			if (type - ConditionType.PlayerDataNumeric > 2)
			{
				return false;
			}
			string s;
			if (this.Parameters.TryGetValue("value", out s))
			{
				int num;
				if (!int.TryParse(s, out num))
				{
					Debug.FailedAssert("Given condition value parameter is not valid number", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Diamond\\MultiplayerBadges\\BadgeCondition.cs", "Check", 115);
					return false;
				}
				return value == num;
			}
			else
			{
				string s2;
				bool flag = this.Parameters.TryGetValue("min_value", out s2);
				string s3;
				bool flag2 = this.Parameters.TryGetValue("max_value", out s3);
				int minValue = int.MinValue;
				int maxValue = int.MaxValue;
				if (flag && !int.TryParse(s2, out minValue))
				{
					Debug.FailedAssert("Given condition min_value parameter is not valid number", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Diamond\\MultiplayerBadges\\BadgeCondition.cs", "Check", 129);
					return false;
				}
				if (flag2 && !int.TryParse(s3, out maxValue))
				{
					Debug.FailedAssert("Given condition max_value parameter is not valid number", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Diamond\\MultiplayerBadges\\BadgeCondition.cs", "Check", 134);
					return false;
				}
				return (flag || flag2) && value >= minValue && value <= maxValue;
			}
		}
	}
}
