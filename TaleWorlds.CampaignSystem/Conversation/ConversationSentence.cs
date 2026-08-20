using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml;
using TaleWorlds.CampaignSystem.Conversation.Persuasion;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.Conversation
{
	// Token: 0x02000246 RID: 582
	public class ConversationSentence
	{
		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06002373 RID: 9075 RVA: 0x0009D584 File Offset: 0x0009B784
		// (set) Token: 0x06002374 RID: 9076 RVA: 0x0009D58C File Offset: 0x0009B78C
		public TextObject Text { get; private set; }

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06002375 RID: 9077 RVA: 0x0009D595 File Offset: 0x0009B795
		// (set) Token: 0x06002376 RID: 9078 RVA: 0x0009D59D File Offset: 0x0009B79D
		public int Index { get; internal set; }

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06002377 RID: 9079 RVA: 0x0009D5A6 File Offset: 0x0009B7A6
		// (set) Token: 0x06002378 RID: 9080 RVA: 0x0009D5AE File Offset: 0x0009B7AE
		public string Id { get; private set; }

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06002379 RID: 9081 RVA: 0x0009D5B7 File Offset: 0x0009B7B7
		// (set) Token: 0x0600237A RID: 9082 RVA: 0x0009D5C0 File Offset: 0x0009B7C0
		public bool IsPlayer
		{
			get
			{
				return this.GetFlags(ConversationSentence.DialogLineFlags.PlayerLine);
			}
			internal set
			{
				this.set_flags(value, ConversationSentence.DialogLineFlags.PlayerLine);
			}
		}

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x0600237B RID: 9083 RVA: 0x0009D5CA File Offset: 0x0009B7CA
		// (set) Token: 0x0600237C RID: 9084 RVA: 0x0009D5D3 File Offset: 0x0009B7D3
		public bool IsRepeatable
		{
			get
			{
				return this.GetFlags(ConversationSentence.DialogLineFlags.RepeatForObjects);
			}
			internal set
			{
				this.set_flags(value, ConversationSentence.DialogLineFlags.RepeatForObjects);
			}
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x0600237D RID: 9085 RVA: 0x0009D5DD File Offset: 0x0009B7DD
		// (set) Token: 0x0600237E RID: 9086 RVA: 0x0009D5E6 File Offset: 0x0009B7E6
		public bool IsSpecial
		{
			get
			{
				return this.GetFlags(ConversationSentence.DialogLineFlags.SpecialLine);
			}
			internal set
			{
				this.set_flags(value, ConversationSentence.DialogLineFlags.SpecialLine);
			}
		}

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x0600237F RID: 9087 RVA: 0x0009D5F0 File Offset: 0x0009B7F0
		// (set) Token: 0x06002380 RID: 9088 RVA: 0x0009D5F9 File Offset: 0x0009B7F9
		public bool IsUsedOnce
		{
			get
			{
				return this.GetFlags(ConversationSentence.DialogLineFlags.UsedOnce);
			}
			internal set
			{
				this.set_flags(value, ConversationSentence.DialogLineFlags.UsedOnce);
			}
		}

		// Token: 0x06002381 RID: 9089 RVA: 0x0009D603 File Offset: 0x0009B803
		private bool GetFlags(ConversationSentence.DialogLineFlags flag)
		{
			return (this._flags & (uint)flag) > 0U;
		}

		// Token: 0x06002382 RID: 9090 RVA: 0x0009D610 File Offset: 0x0009B810
		private void set_flags(bool val, ConversationSentence.DialogLineFlags newFlag)
		{
			if (val)
			{
				this._flags |= (uint)newFlag;
				return;
			}
			this._flags &= (uint)(~(uint)newFlag);
		}

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06002383 RID: 9091 RVA: 0x0009D633 File Offset: 0x0009B833
		// (set) Token: 0x06002384 RID: 9092 RVA: 0x0009D63B File Offset: 0x0009B83B
		public int Priority { get; private set; }

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x06002385 RID: 9093 RVA: 0x0009D644 File Offset: 0x0009B844
		// (set) Token: 0x06002386 RID: 9094 RVA: 0x0009D64C File Offset: 0x0009B84C
		public int InputToken { get; private set; }

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x06002387 RID: 9095 RVA: 0x0009D655 File Offset: 0x0009B855
		// (set) Token: 0x06002388 RID: 9096 RVA: 0x0009D65D File Offset: 0x0009B85D
		public int OutputToken { get; private set; }

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06002389 RID: 9097 RVA: 0x0009D666 File Offset: 0x0009B866
		// (set) Token: 0x0600238A RID: 9098 RVA: 0x0009D66E File Offset: 0x0009B86E
		public object RelatedObject { get; private set; }

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x0600238C RID: 9100 RVA: 0x0009D680 File Offset: 0x0009B880
		// (set) Token: 0x0600238B RID: 9099 RVA: 0x0009D677 File Offset: 0x0009B877
		public bool IsWithVariation { get; private set; }

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x0600238D RID: 9101 RVA: 0x0009D688 File Offset: 0x0009B888
		// (set) Token: 0x0600238E RID: 9102 RVA: 0x0009D690 File Offset: 0x0009B890
		public PersuasionOptionArgs PersuationOptionArgs { get; private set; }

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x0600238F RID: 9103 RVA: 0x0009D699 File Offset: 0x0009B899
		public bool HasPersuasion
		{
			get
			{
				return this._onPersuasionOption != null;
			}
		}

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06002390 RID: 9104 RVA: 0x0009D6A4 File Offset: 0x0009B8A4
		public string SkillName
		{
			get
			{
				if (!this.HasPersuasion)
				{
					return "";
				}
				return this.PersuationOptionArgs.SkillUsed.ToString();
			}
		}

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06002391 RID: 9105 RVA: 0x0009D6C4 File Offset: 0x0009B8C4
		public string TraitName
		{
			get
			{
				if (!this.HasPersuasion)
				{
					return "";
				}
				if (this.PersuationOptionArgs.TraitUsed == null)
				{
					return "";
				}
				return this.PersuationOptionArgs.TraitUsed.ToString();
			}
		}

		// Token: 0x06002392 RID: 9106 RVA: 0x0009D6F8 File Offset: 0x0009B8F8
		internal ConversationSentence(string idString, TextObject text, string inputToken, string outputToken, ConversationSentence.OnConditionDelegate conditionDelegate, ConversationSentence.OnClickableConditionDelegate clickableConditionDelegate, ConversationSentence.OnConsequenceDelegate consequenceDelegate, uint flags = 0U, int priority = 100, int agentIndex = 0, int nextAgentIndex = 0, object relatedObject = null, bool withVariation = false, ConversationSentence.OnMultipleConversationConsequenceDelegate speakerDelegate = null, ConversationSentence.OnMultipleConversationConsequenceDelegate listenerDelegate = null, ConversationSentence.OnPersuasionOptionDelegate persuasionOptionDelegate = null)
		{
			this.Index = Campaign.Current.ConversationManager.CreateConversationSentenceIndex();
			this.Id = idString;
			this.Text = text;
			this.InputToken = Campaign.Current.ConversationManager.GetStateIndex(inputToken);
			this.OutputToken = Campaign.Current.ConversationManager.GetStateIndex(outputToken);
			this.OnCondition = conditionDelegate;
			this.OnClickableCondition = clickableConditionDelegate;
			this.OnConsequence = consequenceDelegate;
			this._flags = flags;
			this.Priority = priority;
			this.AgentIndex = agentIndex;
			this.NextAgentIndex = nextAgentIndex;
			this.RelatedObject = relatedObject;
			this.IsWithVariation = withVariation;
			this.IsSpeaker = speakerDelegate;
			this.IsListener = listenerDelegate;
			this._onPersuasionOption = persuasionOptionDelegate;
		}

		// Token: 0x06002393 RID: 9107 RVA: 0x0009D7C2 File Offset: 0x0009B9C2
		internal ConversationSentence(int index)
		{
			this.Index = index;
		}

		// Token: 0x06002394 RID: 9108 RVA: 0x0009D7D8 File Offset: 0x0009B9D8
		public ConversationSentence Variation(params object[] list)
		{
			Game.Current.GameTextManager.AddGameText(this.Id).AddVariation((string)list[0], list.Skip(1).ToArray<object>());
			return this;
		}

		// Token: 0x06002395 RID: 9109 RVA: 0x0009D809 File Offset: 0x0009BA09
		internal void RunConsequence(Game game)
		{
			if (this.OnConsequence != null)
			{
				this.OnConsequence();
			}
			Campaign.Current.ConversationManager.OnConsequence(this);
			if (this.HasPersuasion)
			{
				ConversationManager.PersuasionCommitProgress(this.PersuationOptionArgs);
			}
		}

		// Token: 0x06002396 RID: 9110 RVA: 0x0009D844 File Offset: 0x0009BA44
		internal bool RunCondition()
		{
			bool flag = true;
			if (this.OnCondition != null)
			{
				flag = this.OnCondition();
			}
			if (flag && this.HasPersuasion)
			{
				this.PersuationOptionArgs = this._onPersuasionOption();
			}
			Campaign.Current.ConversationManager.OnCondition(this);
			return flag;
		}

		// Token: 0x06002397 RID: 9111 RVA: 0x0009D894 File Offset: 0x0009BA94
		internal bool RunClickableCondition()
		{
			bool result = true;
			if (this.OnClickableCondition != null)
			{
				result = this.OnClickableCondition(out this.HintText);
			}
			Campaign.Current.ConversationManager.OnClickableCondition(this);
			return result;
		}

		// Token: 0x06002398 RID: 9112 RVA: 0x0009D8D0 File Offset: 0x0009BAD0
		public void Deserialize(XmlNode node, Type typeOfConversationCallbacks, ConversationManager conversationManager, int defaultPriority)
		{
			if (node.Attributes == null)
			{
				throw new TWXmlLoadException("node.Attributes != null");
			}
			this.Id = node.Attributes["id"].Value;
			XmlNode xmlNode = node.Attributes["on_condition"];
			if (xmlNode != null)
			{
				string innerText = xmlNode.InnerText;
				this._methodOnCondition = typeOfConversationCallbacks.GetMethod(innerText);
				if (this._methodOnCondition == null)
				{
					throw new MBMethodNameNotFoundException(innerText);
				}
				this.OnCondition = (Delegate.CreateDelegate(typeof(ConversationSentence.OnConditionDelegate), null, this._methodOnCondition) as ConversationSentence.OnConditionDelegate);
			}
			XmlNode xmlNode2 = node.Attributes["on_clickable_condition"];
			if (xmlNode2 != null)
			{
				string innerText2 = xmlNode2.InnerText;
				this._methodOnClickableCondition = typeOfConversationCallbacks.GetMethod(innerText2);
				if (this._methodOnClickableCondition == null)
				{
					throw new MBMethodNameNotFoundException(innerText2);
				}
				this.OnClickableCondition = (Delegate.CreateDelegate(typeof(ConversationSentence.OnClickableConditionDelegate), null, this._methodOnClickableCondition) as ConversationSentence.OnClickableConditionDelegate);
			}
			XmlNode xmlNode3 = node.Attributes["on_consequence"];
			if (xmlNode3 != null)
			{
				string innerText3 = xmlNode3.InnerText;
				this._methodOnConsequence = typeOfConversationCallbacks.GetMethod(innerText3);
				if (this._methodOnConsequence == null)
				{
					throw new MBMethodNameNotFoundException(innerText3);
				}
				this.OnConsequence = (Delegate.CreateDelegate(typeof(ConversationSentence.OnConsequenceDelegate), null, this._methodOnConsequence) as ConversationSentence.OnConsequenceDelegate);
			}
			XmlNode xmlNode4 = node.Attributes["is_player"];
			if (xmlNode4 != null)
			{
				string innerText4 = xmlNode4.InnerText;
				this.IsPlayer = Convert.ToBoolean(innerText4);
			}
			XmlNode xmlNode5 = node.Attributes["is_repeatable"];
			if (xmlNode5 != null)
			{
				string innerText5 = xmlNode5.InnerText;
				this.IsRepeatable = Convert.ToBoolean(innerText5);
			}
			XmlNode xmlNode6 = node.Attributes["is_speacial_option"];
			if (xmlNode6 != null)
			{
				string innerText6 = xmlNode6.InnerText;
				this.IsSpecial = Convert.ToBoolean(innerText6);
			}
			XmlNode xmlNode7 = node.Attributes["is_used_once"];
			if (xmlNode7 != null)
			{
				string innerText7 = xmlNode7.InnerText;
				this.IsUsedOnce = Convert.ToBoolean(innerText7);
			}
			XmlNode xmlNode8 = node.Attributes["text"];
			if (xmlNode8 != null)
			{
				this.Text = new TextObject(xmlNode8.InnerText, null);
			}
			XmlNode xmlNode9 = node.Attributes["istate"];
			if (xmlNode9 != null)
			{
				this.InputToken = conversationManager.GetStateIndex(xmlNode9.InnerText);
			}
			XmlNode xmlNode10 = node.Attributes["ostate"];
			if (xmlNode10 != null)
			{
				this.OutputToken = conversationManager.GetStateIndex(xmlNode10.InnerText);
			}
			XmlNode xmlNode11 = node.Attributes["priority"];
			this.Priority = ((xmlNode11 != null) ? int.Parse(xmlNode11.InnerText) : defaultPriority);
		}

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06002399 RID: 9113 RVA: 0x0009DB82 File Offset: 0x0009BD82
		public static object CurrentProcessedRepeatObject
		{
			get
			{
				return Campaign.Current.ConversationManager.GetCurrentProcessedRepeatObject();
			}
		}

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x0600239A RID: 9114 RVA: 0x0009DB93 File Offset: 0x0009BD93
		public static object SelectedRepeatObject
		{
			get
			{
				return Campaign.Current.ConversationManager.GetSelectedRepeatObject();
			}
		}

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x0600239B RID: 9115 RVA: 0x0009DBA4 File Offset: 0x0009BDA4
		public static TextObject SelectedRepeatLine
		{
			get
			{
				return Campaign.Current.ConversationManager.GetCurrentDialogLine();
			}
		}

		// Token: 0x0600239C RID: 9116 RVA: 0x0009DBB5 File Offset: 0x0009BDB5
		public static void SetObjectsToRepeatOver(IReadOnlyList<object> objectsToRepeatOver, int maxRepeatedDialogsInConversation = 5)
		{
			Campaign.Current.ConversationManager.SetDialogRepeatCount(objectsToRepeatOver, maxRepeatedDialogsInConversation);
		}

		// Token: 0x04000A73 RID: 2675
		public const int DefaultPriority = 100;

		// Token: 0x04000A77 RID: 2679
		public int AgentIndex;

		// Token: 0x04000A78 RID: 2680
		public int NextAgentIndex;

		// Token: 0x04000A79 RID: 2681
		public bool IsClickable = true;

		// Token: 0x04000A7A RID: 2682
		public TextObject HintText;

		// Token: 0x04000A7F RID: 2687
		private MethodInfo _methodOnCondition;

		// Token: 0x04000A80 RID: 2688
		public ConversationSentence.OnConditionDelegate OnCondition;

		// Token: 0x04000A81 RID: 2689
		private MethodInfo _methodOnClickableCondition;

		// Token: 0x04000A82 RID: 2690
		public ConversationSentence.OnClickableConditionDelegate OnClickableCondition;

		// Token: 0x04000A83 RID: 2691
		private MethodInfo _methodOnConsequence;

		// Token: 0x04000A84 RID: 2692
		public ConversationSentence.OnConsequenceDelegate OnConsequence;

		// Token: 0x04000A85 RID: 2693
		public ConversationSentence.OnMultipleConversationConsequenceDelegate IsSpeaker;

		// Token: 0x04000A86 RID: 2694
		public ConversationSentence.OnMultipleConversationConsequenceDelegate IsListener;

		// Token: 0x04000A87 RID: 2695
		private uint _flags;

		// Token: 0x04000A89 RID: 2697
		private ConversationSentence.OnPersuasionOptionDelegate _onPersuasionOption;

		// Token: 0x02000678 RID: 1656
		public enum DialogLineFlags
		{
			// Token: 0x04001AEC RID: 6892
			PlayerLine = 1,
			// Token: 0x04001AED RID: 6893
			RepeatForObjects,
			// Token: 0x04001AEE RID: 6894
			SpecialLine = 4,
			// Token: 0x04001AEF RID: 6895
			UsedOnce = 8
		}

		// Token: 0x02000679 RID: 1657
		// (Invoke) Token: 0x0600544B RID: 21579
		public delegate bool OnConditionDelegate();

		// Token: 0x0200067A RID: 1658
		// (Invoke) Token: 0x0600544F RID: 21583
		public delegate bool OnClickableConditionDelegate(out TextObject explanation);

		// Token: 0x0200067B RID: 1659
		// (Invoke) Token: 0x06005453 RID: 21587
		public delegate PersuasionOptionArgs OnPersuasionOptionDelegate();

		// Token: 0x0200067C RID: 1660
		// (Invoke) Token: 0x06005457 RID: 21591
		public delegate void OnConsequenceDelegate();

		// Token: 0x0200067D RID: 1661
		// (Invoke) Token: 0x0600545B RID: 21595
		public delegate bool OnMultipleConversationConsequenceDelegate(IAgent agent);
	}
}
