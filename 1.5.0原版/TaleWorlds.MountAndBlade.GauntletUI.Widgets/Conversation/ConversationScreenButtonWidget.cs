using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Conversation
{
	// Token: 0x02000171 RID: 369
	public class ConversationScreenButtonWidget : ButtonWidget
	{
		// Token: 0x06001356 RID: 4950 RVA: 0x00034A7A File Offset: 0x00032C7A
		public ConversationScreenButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001357 RID: 4951 RVA: 0x00034A90 File Offset: 0x00032C90
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (this.AnswerList != null && this.ContinueButton != null)
			{
				this.ContinueButton.IsVisible = (this.AnswerList.ChildCount == 0);
				this.ContinueButton.IsEnabled = (this.AnswerList.ChildCount == 0);
			}
		}

		// Token: 0x06001358 RID: 4952 RVA: 0x00034AE8 File Offset: 0x00032CE8
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			foreach (ConversationOptionListPanel conversationOptionListPanel in this._newlyAddedItems)
			{
				conversationOptionListPanel.OptionButtonWidget.ClickEventHandlers.Add(new Action<Widget>(this.OnOptionSelection));
			}
			this._newlyAddedItems.Clear();
			ListPanel answerList = this.AnswerList;
			if (answerList != null && answerList.ChildCount > 0 && this.AnswerList.GetChild(this.AnswerList.ChildCount - 1) != null)
			{
				this.AnswerList.GetChild(this.AnswerList.ChildCount - 1).MarginBottom = 5f;
			}
		}

		// Token: 0x06001359 RID: 4953 RVA: 0x00034BB4 File Offset: 0x00032DB4
		private void OnOptionSelection(Widget obj)
		{
		}

		// Token: 0x0600135A RID: 4954 RVA: 0x00034BB8 File Offset: 0x00032DB8
		private void OnOptionRemoved(Widget obj, Widget child)
		{
			ConversationOptionListPanel conversationOptionListPanel;
			if ((conversationOptionListPanel = (obj as ConversationOptionListPanel)) != null)
			{
				conversationOptionListPanel.OptionButtonWidget.ClickEventHandlers.Remove(new Action<Widget>(this.OnOptionSelection));
			}
		}

		// Token: 0x0600135B RID: 4955 RVA: 0x00034BEC File Offset: 0x00032DEC
		private void OnNewOptionAdded(Widget parent, Widget child)
		{
			this._newlyAddedItems.Add(child as ConversationOptionListPanel);
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x0600135C RID: 4956 RVA: 0x00034BFF File Offset: 0x00032DFF
		// (set) Token: 0x0600135D RID: 4957 RVA: 0x00034C08 File Offset: 0x00032E08
		[Editor(false)]
		public ListPanel AnswerList
		{
			get
			{
				return this._answerList;
			}
			set
			{
				if (value != this._answerList)
				{
					if (value != null)
					{
						value.ItemAddEventHandlers.Add(new Action<Widget, Widget>(this.OnNewOptionAdded));
						value.ItemRemoveEventHandlers.Add(new Action<Widget, Widget>(this.OnOptionRemoved));
					}
					if (this._answerList != null)
					{
						value.ItemAddEventHandlers.Remove(new Action<Widget, Widget>(this.OnNewOptionAdded));
						value.ItemRemoveEventHandlers.Remove(new Action<Widget, Widget>(this.OnOptionRemoved));
					}
					this._answerList = value;
					base.OnPropertyChanged<ListPanel>(value, "AnswerList");
				}
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x0600135E RID: 4958 RVA: 0x00034C9A File Offset: 0x00032E9A
		// (set) Token: 0x0600135F RID: 4959 RVA: 0x00034CA2 File Offset: 0x00032EA2
		[Editor(false)]
		public ButtonWidget ContinueButton
		{
			get
			{
				return this._continueButton;
			}
			set
			{
				if (value != this._continueButton)
				{
					this._continueButton = value;
					base.OnPropertyChanged<ButtonWidget>(value, "ContinueButton");
				}
			}
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06001360 RID: 4960 RVA: 0x00034CC0 File Offset: 0x00032EC0
		// (set) Token: 0x06001361 RID: 4961 RVA: 0x00034CC8 File Offset: 0x00032EC8
		[Editor(false)]
		public bool IsPersuasionActive
		{
			get
			{
				return this._isPersuasionActive;
			}
			set
			{
				if (value != this._isPersuasionActive)
				{
					this._isPersuasionActive = value;
					base.OnPropertyChanged(value, "IsPersuasionActive");
				}
			}
		}

		// Token: 0x040008C3 RID: 2243
		private List<ConversationOptionListPanel> _newlyAddedItems = new List<ConversationOptionListPanel>();

		// Token: 0x040008C4 RID: 2244
		private ListPanel _answerList;

		// Token: 0x040008C5 RID: 2245
		private ButtonWidget _continueButton;

		// Token: 0x040008C6 RID: 2246
		private bool _isPersuasionActive;
	}
}
