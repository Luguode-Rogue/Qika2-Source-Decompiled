using System;
using System.Reflection;
using System.Xml;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.GameMenus
{
	// Token: 0x020000F1 RID: 241
	public class WaitMenuOption
	{
		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x0600165C RID: 5724 RVA: 0x00065DBD File Offset: 0x00063FBD
		// (set) Token: 0x0600165D RID: 5725 RVA: 0x00065DC5 File Offset: 0x00063FC5
		public int Priority { get; private set; }

		// Token: 0x0600165E RID: 5726 RVA: 0x00065DCE File Offset: 0x00063FCE
		internal WaitMenuOption()
		{
			this.Priority = 100;
			this._text = null;
			this._tooltip = "";
		}

		// Token: 0x0600165F RID: 5727 RVA: 0x00065DF0 File Offset: 0x00063FF0
		internal WaitMenuOption(string idString, TextObject text, WaitMenuOption.OnConditionDelegate condition, WaitMenuOption.OnConsequenceDelegate consequence, int priority = 100, string tooltip = "")
		{
			this._idString = idString;
			this._text = text;
			this.OnCondition = condition;
			this.OnConsequence = consequence;
			this.Priority = priority;
			this._tooltip = tooltip;
		}

		// Token: 0x06001660 RID: 5728 RVA: 0x00065E28 File Offset: 0x00064028
		public bool GetConditionsHold(Game game, MapState mapState)
		{
			if (this.OnCondition != null)
			{
				MenuCallbackArgs args = new MenuCallbackArgs(mapState, this.Text);
				return this.OnCondition(args);
			}
			return true;
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x06001661 RID: 5729 RVA: 0x00065E58 File Offset: 0x00064058
		public TextObject Text
		{
			get
			{
				return this._text;
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x06001662 RID: 5730 RVA: 0x00065E60 File Offset: 0x00064060
		public string IdString
		{
			get
			{
				return this._idString;
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x06001663 RID: 5731 RVA: 0x00065E68 File Offset: 0x00064068
		public string Tooltip
		{
			get
			{
				return this._tooltip;
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06001664 RID: 5732 RVA: 0x00065E70 File Offset: 0x00064070
		public bool IsLeave
		{
			get
			{
				return this._isLeave;
			}
		}

		// Token: 0x06001665 RID: 5733 RVA: 0x00065E78 File Offset: 0x00064078
		public void RunConsequence(Game game, MapState mapState)
		{
			if (this.OnConsequence != null)
			{
				MenuCallbackArgs args = new MenuCallbackArgs(mapState, this.Text);
				this.OnConsequence(args);
			}
		}

		// Token: 0x06001666 RID: 5734 RVA: 0x00065EA8 File Offset: 0x000640A8
		public void Deserialize(XmlNode node, Type typeOfWaitMenusCallbacks)
		{
			if (node.Attributes == null)
			{
				throw new TWXmlLoadException("node.Attributes != null");
			}
			this._idString = node.Attributes["id"].Value;
			XmlNode xmlNode = node.Attributes["text"];
			if (xmlNode != null)
			{
				this._text = new TextObject(xmlNode.InnerText, null);
			}
			if (node.Attributes["is_leave"] != null)
			{
				this._isLeave = true;
			}
			XmlNode xmlNode2 = node.Attributes["on_condition"];
			if (xmlNode2 != null)
			{
				string innerText = xmlNode2.InnerText;
				this._methodOnCondition = typeOfWaitMenusCallbacks.GetMethod(innerText);
				if (this._methodOnCondition == null)
				{
					throw new MBNotFoundException("Can not find WaitMenuOption condition:" + innerText);
				}
				this.OnCondition = (WaitMenuOption.OnConditionDelegate)Delegate.CreateDelegate(typeof(WaitMenuOption.OnConditionDelegate), null, this._methodOnCondition);
			}
			XmlNode xmlNode3 = node.Attributes["on_consequence"];
			if (xmlNode3 != null)
			{
				string innerText2 = xmlNode3.InnerText;
				this._methodOnConsequence = typeOfWaitMenusCallbacks.GetMethod(innerText2);
				if (this._methodOnConsequence == null)
				{
					throw new MBNotFoundException("Can not find WaitMenuOption consequence:" + innerText2);
				}
				this.OnConsequence = (WaitMenuOption.OnConsequenceDelegate)Delegate.CreateDelegate(typeof(WaitMenuOption.OnConsequenceDelegate), null, this._methodOnConsequence);
			}
		}

		// Token: 0x04000758 RID: 1880
		private string _idString;

		// Token: 0x04000759 RID: 1881
		private TextObject _text;

		// Token: 0x0400075A RID: 1882
		private string _tooltip;

		// Token: 0x0400075B RID: 1883
		private MethodInfo _methodOnCondition;

		// Token: 0x0400075C RID: 1884
		public WaitMenuOption.OnConditionDelegate OnCondition;

		// Token: 0x0400075D RID: 1885
		private MethodInfo _methodOnConsequence;

		// Token: 0x0400075E RID: 1886
		public WaitMenuOption.OnConsequenceDelegate OnConsequence;

		// Token: 0x0400075F RID: 1887
		private bool _isLeave;

		// Token: 0x02000595 RID: 1429
		// (Invoke) Token: 0x060050C5 RID: 20677
		public delegate bool OnConditionDelegate(MenuCallbackArgs args);

		// Token: 0x02000596 RID: 1430
		// (Invoke) Token: 0x060050C9 RID: 20681
		public delegate void OnConsequenceDelegate(MenuCallbackArgs args);
	}
}
