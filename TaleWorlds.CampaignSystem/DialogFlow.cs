using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x02000089 RID: 137
	public class DialogFlow
	{
		// Token: 0x0600115C RID: 4444 RVA: 0x00053E40 File Offset: 0x00052040
		private DialogFlow(string startingToken, int priority = 100)
		{
			this._currentToken = startingToken;
			this.Priority = priority;
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x00053E64 File Offset: 0x00052064
		private DialogFlow Line(TextObject text, bool byPlayer, ConversationSentence.OnMultipleConversationConsequenceDelegate speakerDelegate = null, ConversationSentence.OnMultipleConversationConsequenceDelegate listenerDelegate = null, bool isRepeatable = false, string inputToken = null, string outputToken = null)
		{
			string text2 = outputToken ?? Campaign.Current.ConversationManager.CreateToken();
			this.AddLine(text, inputToken ?? this._currentToken, text2, byPlayer, speakerDelegate, listenerDelegate, isRepeatable, false, false);
			this._currentToken = text2;
			return this;
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x00053EAC File Offset: 0x000520AC
		public DialogFlow Variation(string text, params object[] propertiesAndWeights)
		{
			return this.Variation(new TextObject(text, null), propertiesAndWeights);
		}

		// Token: 0x0600115F RID: 4447 RVA: 0x00053EBC File Offset: 0x000520BC
		public DialogFlow Variation(TextObject text, params object[] propertiesAndWeights)
		{
			for (int i = 0; i < propertiesAndWeights.Length; i += 2)
			{
				string tagName = (string)propertiesAndWeights[i];
				int weight = Convert.ToInt32(propertiesAndWeights[i + 1]);
				List<GameTextManager.ChoiceTag> list = new List<GameTextManager.ChoiceTag>();
				list.Add(new GameTextManager.ChoiceTag(tagName, weight));
				this.Lines[this.Lines.Count - 1].AddVariation(text, list);
			}
			return this;
		}

		// Token: 0x06001160 RID: 4448 RVA: 0x00053F1E File Offset: 0x0005211E
		public DialogFlow NpcLine(string npcText, ConversationSentence.OnMultipleConversationConsequenceDelegate speakerDelegate = null, ConversationSentence.OnMultipleConversationConsequenceDelegate listenerDelegate = null, string inputToken = null, string outputToken = null)
		{
			return this.NpcLine(new TextObject(npcText, null), speakerDelegate, listenerDelegate, inputToken, outputToken);
		}

		// Token: 0x06001161 RID: 4449 RVA: 0x00053F33 File Offset: 0x00052133
		public DialogFlow NpcLine(TextObject npcText, ConversationSentence.OnMultipleConversationConsequenceDelegate speakerDelegate = null, ConversationSentence.OnMultipleConversationConsequenceDelegate listenerDelegate = null, string inputToken = null, string outputToken = null)
		{
			return this.Line(npcText, false, speakerDelegate, listenerDelegate, false, inputToken, outputToken);
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x00053F44 File Offset: 0x00052144
		public DialogFlow NpcLineWithVariation(string npcText, ConversationSentence.OnMultipleConversationConsequenceDelegate speakerDelegate = null, ConversationSentence.OnMultipleConversationConsequenceDelegate listenerDelegate = null, string inputToken = null, string outputToken = null)
		{
			DialogFlow result = this.Line(TextObject.GetEmpty(), false, speakerDelegate, listenerDelegate, false, inputToken, outputToken);
			List<GameTextManager.ChoiceTag> list = new List<GameTextManager.ChoiceTag>();
			list.Add(new GameTextManager.ChoiceTag("DefaultTag", 1));
			this.Lines[this.Lines.Count - 1].AddVariation(new TextObject(npcText, null), list);
			return result;
		}

		// Token: 0x06001163 RID: 4451 RVA: 0x00053FA0 File Offset: 0x000521A0
		public DialogFlow NpcLineWithVariation(TextObject npcText, ConversationSentence.OnMultipleConversationConsequenceDelegate speakerDelegate = null, ConversationSentence.OnMultipleConversationConsequenceDelegate listenerDelegate = null, string inputToken = null, string outputToken = null)
		{
			DialogFlow result = this.Line(TextObject.GetEmpty(), false, speakerDelegate, listenerDelegate, false, inputToken, outputToken);
			List<GameTextManager.ChoiceTag> list = new List<GameTextManager.ChoiceTag>();
			list.Add(new GameTextManager.ChoiceTag("DefaultTag", 1));
			this.Lines[this.Lines.Count - 1].AddVariation(npcText, list);
			return result;
		}

		// Token: 0x06001164 RID: 4452 RVA: 0x00053FF6 File Offset: 0x000521F6
		public DialogFlow PlayerLine(string playerText, ConversationSentence.OnMultipleConversationConsequenceDelegate listenerDelegate = null, string inputToken = null, string outputToken = null)
		{
			return this.Line(new TextObject(playerText, null), true, null, listenerDelegate, false, inputToken, outputToken);
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x0005400C File Offset: 0x0005220C
		public DialogFlow PlayerLine(TextObject playerText, ConversationSentence.OnMultipleConversationConsequenceDelegate listenerDelegate = null, string inputToken = null, string outputToken = null)
		{
			return this.Line(playerText, true, null, listenerDelegate, false, inputToken, outputToken);
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x0005401C File Offset: 0x0005221C
		private DialogFlow BeginOptions(bool byPlayer, string inputToken = null, bool optionUsedOnce = false)
		{
			this._curDialogFlowContext = new DialogFlowContext(inputToken ?? this._currentToken, byPlayer, this._curDialogFlowContext, optionUsedOnce);
			return this;
		}

		// Token: 0x06001167 RID: 4455 RVA: 0x0005403D File Offset: 0x0005223D
		public DialogFlow BeginPlayerOptions(string inputToken = null, bool optionUsedOnce = false)
		{
			return this.BeginOptions(true, inputToken, optionUsedOnce);
		}

		// Token: 0x06001168 RID: 4456 RVA: 0x00054048 File Offset: 0x00052248
		public DialogFlow BeginNpcOptions(string inputToken = null, bool optionUsedOnce = false)
		{
			return this.BeginOptions(false, inputToken, optionUsedOnce);
		}

		// Token: 0x06001169 RID: 4457 RVA: 0x00054054 File Offset: 0x00052254
		private DialogFlow Option(TextObject text, bool byPlayer, ConversationSentence.OnMultipleConversationConsequenceDelegate speakerDelegate = null, ConversationSentence.OnMultipleConversationConsequenceDelegate listenerDelegate = null, bool isRepeatable = false, bool isSpecialOption = false, string inputToken = null, string outputToken = null)
		{
			string text2 = outputToken ?? Campaign.Current.ConversationManager.CreateToken();
			this.AddLine(text, inputToken ?? this._curDialogFlowContext.Token, text2, byPlayer, speakerDelegate, listenerDelegate, isRepeatable, isSpecialOption, this._curDialogFlowContext.OptionsUsedOnlyOnce);
			this._currentToken = text2;
			return this;
		}

		// Token: 0x0600116A RID: 4458 RVA: 0x000540AC File Offset: 0x000522AC
		public DialogFlow PlayerOption(string text, ConversationSentence.OnMultipleConversationConsequenceDelegate listenerDelegate = null, string inputToken = null, string outputToken = null)
		{
			return this.PlayerOption(new TextObject(text, null), listenerDelegate, inputToken, outputToken);
		}

		// Token: 0x0600116B RID: 4459 RVA: 0x000540C0 File Offset: 0x000522C0
		public DialogFlow PlayerOption(TextObject text, ConversationSentence.OnMultipleConversationConsequenceDelegate listenerDelegate = null, string inputToken = null, string outputToken = null)
		{
			this.Option(text, true, null, listenerDelegate, false, false, inputToken, outputToken);
			return this;
		}

		// Token: 0x0600116C RID: 4460 RVA: 0x000540E0 File Offset: 0x000522E0
		public DialogFlow PlayerSpecialOption(TextObject text, ConversationSentence.OnMultipleConversationConsequenceDelegate listenerDelegate = null, string inputToken = null, string outputToken = null)
		{
			this.Option(text, true, null, listenerDelegate, false, true, inputToken, outputToken);
			return this;
		}

		// Token: 0x0600116D RID: 4461 RVA: 0x00054100 File Offset: 0x00052300
		public DialogFlow PlayerRepeatableOption(TextObject text, ConversationSentence.OnMultipleConversationConsequenceDelegate listenerDelegate = null, string inputToken = null, string outputToken = null)
		{
			this.Option(text, true, null, listenerDelegate, true, false, inputToken, outputToken);
			return this;
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x00054120 File Offset: 0x00052320
		public DialogFlow NpcOption(string text, ConversationSentence.OnConditionDelegate conditionDelegate, ConversationSentence.OnMultipleConversationConsequenceDelegate speakerDelegate = null, ConversationSentence.OnMultipleConversationConsequenceDelegate listenerDelegate = null, string inputToken = null, string outputToken = null)
		{
			this.Option(new TextObject(text, null), false, speakerDelegate, listenerDelegate, false, false, inputToken, outputToken);
			this._lastLine.ConditionDelegate = conditionDelegate;
			return this;
		}

		// Token: 0x0600116F RID: 4463 RVA: 0x00054154 File Offset: 0x00052354
		public DialogFlow NpcOption(TextObject text, ConversationSentence.OnConditionDelegate conditionDelegate, ConversationSentence.OnMultipleConversationConsequenceDelegate speakerDelegate = null, ConversationSentence.OnMultipleConversationConsequenceDelegate listenerDelegate = null, string inputToken = null, string outputToken = null)
		{
			this.Option(text, false, speakerDelegate, listenerDelegate, false, false, inputToken, outputToken);
			this._lastLine.ConditionDelegate = conditionDelegate;
			return this;
		}

		// Token: 0x06001170 RID: 4464 RVA: 0x00054180 File Offset: 0x00052380
		public DialogFlow NpcOptionWithVariation(string text, ConversationSentence.OnConditionDelegate conditionDelegate, ConversationSentence.OnMultipleConversationConsequenceDelegate speakerDelegate = null, ConversationSentence.OnMultipleConversationConsequenceDelegate listenerDelegate = null, string inputToken = null, string outputToken = null)
		{
			this.NpcOptionWithVariation(new TextObject(text, null), conditionDelegate, speakerDelegate, listenerDelegate, inputToken, outputToken);
			return this;
		}

		// Token: 0x06001171 RID: 4465 RVA: 0x0005419C File Offset: 0x0005239C
		public DialogFlow NpcOptionWithVariation(TextObject text, ConversationSentence.OnConditionDelegate conditionDelegate, ConversationSentence.OnMultipleConversationConsequenceDelegate speakerDelegate = null, ConversationSentence.OnMultipleConversationConsequenceDelegate listenerDelegate = null, string inputToken = null, string outputToken = null)
		{
			this.Option(TextObject.GetEmpty(), false, speakerDelegate, listenerDelegate, false, false, inputToken, outputToken);
			List<GameTextManager.ChoiceTag> list = new List<GameTextManager.ChoiceTag>();
			list.Add(new GameTextManager.ChoiceTag("DefaultTag", 1));
			this._lastLine.AddVariation(text, list);
			this._lastLine.ConditionDelegate = conditionDelegate;
			return this;
		}

		// Token: 0x06001172 RID: 4466 RVA: 0x000541F0 File Offset: 0x000523F0
		private DialogFlow EndOptions(bool byPlayer)
		{
			this._curDialogFlowContext = this._curDialogFlowContext.Parent;
			return this;
		}

		// Token: 0x06001173 RID: 4467 RVA: 0x00054204 File Offset: 0x00052404
		public DialogFlow EndPlayerOptions()
		{
			return this.EndOptions(true);
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x0005420D File Offset: 0x0005240D
		public DialogFlow EndNpcOptions()
		{
			return this.EndOptions(false);
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x00054216 File Offset: 0x00052416
		public DialogFlow Condition(ConversationSentence.OnConditionDelegate conditionDelegate)
		{
			this._lastLine.ConditionDelegate = conditionDelegate;
			return this;
		}

		// Token: 0x06001176 RID: 4470 RVA: 0x00054225 File Offset: 0x00052425
		public DialogFlow ClickableCondition(ConversationSentence.OnClickableConditionDelegate clickableConditionDelegate)
		{
			this._lastLine.ClickableConditionDelegate = clickableConditionDelegate;
			return this;
		}

		// Token: 0x06001177 RID: 4471 RVA: 0x00054234 File Offset: 0x00052434
		public DialogFlow Consequence(ConversationSentence.OnConsequenceDelegate consequenceDelegate)
		{
			this._lastLine.ConsequenceDelegate = consequenceDelegate;
			return this;
		}

		// Token: 0x06001178 RID: 4472 RVA: 0x00054243 File Offset: 0x00052443
		public static DialogFlow CreateDialogFlow(string inputToken = null, int priority = 100)
		{
			return new DialogFlow(inputToken ?? Campaign.Current.ConversationManager.CreateToken(), priority);
		}

		// Token: 0x06001179 RID: 4473 RVA: 0x00054260 File Offset: 0x00052460
		private DialogFlowLine AddLine(TextObject text, string inputToken, string outputToken, bool byPlayer, ConversationSentence.OnMultipleConversationConsequenceDelegate speakerDelegate, ConversationSentence.OnMultipleConversationConsequenceDelegate listenerDelegate, bool isRepeatable, bool isSpecialOption = false, bool usedOncePerConversation = false)
		{
			DialogFlowLine dialogFlowLine = new DialogFlowLine();
			dialogFlowLine.Text = text;
			dialogFlowLine.InputToken = inputToken;
			dialogFlowLine.OutputToken = outputToken;
			dialogFlowLine.ByPlayer = byPlayer;
			dialogFlowLine.SpeakerDelegate = speakerDelegate;
			dialogFlowLine.ListenerDelegate = listenerDelegate;
			dialogFlowLine.IsRepeatable = isRepeatable;
			dialogFlowLine.IsSpecialOption = isSpecialOption;
			dialogFlowLine.IsUsedOnce = usedOncePerConversation;
			this.Lines.Add(dialogFlowLine);
			this._lastLine = dialogFlowLine;
			return dialogFlowLine;
		}

		// Token: 0x0600117A RID: 4474 RVA: 0x000542CC File Offset: 0x000524CC
		public DialogFlow NpcDefaultOption(string text)
		{
			return this.NpcOption(text, null, null, null, null, null);
		}

		// Token: 0x0600117B RID: 4475 RVA: 0x000542DA File Offset: 0x000524DA
		public DialogFlow GenerateToken(out string token)
		{
			token = Campaign.Current.ConversationManager.CreateToken();
			return this;
		}

		// Token: 0x0600117C RID: 4476 RVA: 0x000542EE File Offset: 0x000524EE
		public DialogFlow GotoDialogState(string input)
		{
			this._lastLine.OutputToken = input;
			this._currentToken = input;
			return this;
		}

		// Token: 0x0600117D RID: 4477 RVA: 0x00054304 File Offset: 0x00052504
		public DialogFlow GotoDialogStateBranched(string input, ConversationSentence.OnConditionDelegate conditionDelegate, string alternative)
		{
			string text = (conditionDelegate != null && conditionDelegate()) ? input : alternative;
			this._lastLine.OutputToken = text;
			this._currentToken = text;
			return this;
		}

		// Token: 0x0600117E RID: 4478 RVA: 0x00054335 File Offset: 0x00052535
		public DialogFlow GetOutputToken(out string oState)
		{
			oState = this._lastLine.OutputToken;
			return this;
		}

		// Token: 0x0600117F RID: 4479 RVA: 0x00054345 File Offset: 0x00052545
		public DialogFlow GoBackToDialogState(string iState)
		{
			this._currentToken = iState;
			return this;
		}

		// Token: 0x06001180 RID: 4480 RVA: 0x0005434F File Offset: 0x0005254F
		public DialogFlow CloseDialog()
		{
			this.GotoDialogState("close_window");
			return this;
		}

		// Token: 0x06001181 RID: 4481 RVA: 0x0005435E File Offset: 0x0005255E
		private ConversationSentence AddDialogLine(ConversationSentence dialogLine)
		{
			Campaign.Current.ConversationManager.AddDialogLine(dialogLine);
			return dialogLine;
		}

		// Token: 0x06001182 RID: 4482 RVA: 0x00054374 File Offset: 0x00052574
		public ConversationSentence AddPlayerLine(string id, string inputToken, string outputToken, string text, ConversationSentence.OnConditionDelegate conditionDelegate, ConversationSentence.OnConsequenceDelegate consequenceDelegate, object relatedObject, int priority = 100, ConversationSentence.OnClickableConditionDelegate clickableConditionDelegate = null, ConversationSentence.OnPersuasionOptionDelegate persuasionOptionDelegate = null, ConversationSentence.OnMultipleConversationConsequenceDelegate speakerDelegate = null, ConversationSentence.OnMultipleConversationConsequenceDelegate listenerDelegate = null)
		{
			return this.AddDialogLine(new ConversationSentence(id, new TextObject(text, null), inputToken, outputToken, conditionDelegate, clickableConditionDelegate, consequenceDelegate, 1U, priority, 0, 0, relatedObject, false, speakerDelegate, listenerDelegate, persuasionOptionDelegate));
		}

		// Token: 0x06001183 RID: 4483 RVA: 0x000543B0 File Offset: 0x000525B0
		public ConversationSentence AddDialogLine(string id, string inputToken, string outputToken, string text, ConversationSentence.OnConditionDelegate conditionDelegate, ConversationSentence.OnConsequenceDelegate consequenceDelegate, object relatedObject, int priority = 100, ConversationSentence.OnClickableConditionDelegate clickableConditionDelegate = null, ConversationSentence.OnMultipleConversationConsequenceDelegate speakerDelegate = null, ConversationSentence.OnMultipleConversationConsequenceDelegate listenerDelegate = null)
		{
			return this.AddDialogLine(new ConversationSentence(id, new TextObject(text, null), inputToken, outputToken, conditionDelegate, clickableConditionDelegate, consequenceDelegate, 0U, priority, 0, 0, relatedObject, false, speakerDelegate, listenerDelegate, null));
		}

		// Token: 0x04000567 RID: 1383
		internal readonly List<DialogFlowLine> Lines = new List<DialogFlowLine>();

		// Token: 0x04000568 RID: 1384
		internal readonly int Priority;

		// Token: 0x04000569 RID: 1385
		private string _currentToken;

		// Token: 0x0400056A RID: 1386
		private DialogFlowLine _lastLine;

		// Token: 0x0400056B RID: 1387
		private DialogFlowContext _curDialogFlowContext;
	}
}
