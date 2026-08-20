using System;
using System.Xml;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000125 RID: 293
	internal class ItemInnerData
	{
		// Token: 0x17000229 RID: 553
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x00008721 File Offset: 0x00006921
		// (set) Token: 0x0600068F RID: 1679 RVA: 0x00008729 File Offset: 0x00006929
		internal string TypeId { get; private set; }

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x00008732 File Offset: 0x00006932
		// (set) Token: 0x06000691 RID: 1681 RVA: 0x0000873A File Offset: 0x0000693A
		internal ItemType Type { get; private set; }

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000692 RID: 1682 RVA: 0x00008743 File Offset: 0x00006943
		// (set) Token: 0x06000693 RID: 1683 RVA: 0x0000874B File Offset: 0x0000694B
		internal int Price { get; private set; }

		// Token: 0x06000694 RID: 1684 RVA: 0x00008754 File Offset: 0x00006954
		internal void Deserialize(XmlNode node)
		{
			this.TypeId = node.Attributes["id"].Value;
			this.Price = ((node.Attributes["value"] != null) ? int.Parse(node.Attributes["value"].Value) : 0);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.Name == "flags")
				{
					foreach (object obj2 in xmlNode.ChildNodes)
					{
						XmlNode xmlNode2 = (XmlNode)obj2;
						if (xmlNode2.Name == "flag" && xmlNode2.Attributes["name"].Value == "type")
						{
							string value = xmlNode2.Attributes["value"].Value;
							this.Type = (ItemType)Enum.Parse(typeof(ItemType), value, true);
						}
					}
				}
			}
		}
	}
}
