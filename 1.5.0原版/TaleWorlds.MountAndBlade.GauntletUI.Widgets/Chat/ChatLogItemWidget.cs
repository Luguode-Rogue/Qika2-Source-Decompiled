using System;
using System.Collections.Generic;
using System.Xml;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Chat
{
	// Token: 0x02000179 RID: 377
	public class ChatLogItemWidget : Widget
	{
		// Token: 0x060013A0 RID: 5024 RVA: 0x000355AB File Offset: 0x000337AB
		public ChatLogItemWidget(UIContext context) : base(context)
		{
			this._fullyInsideAction = new Action<Widget>(this.UpdateWidgetFullyInside);
		}

		// Token: 0x060013A1 RID: 5025 RVA: 0x000355E4 File Offset: 0x000337E4
		private void UpdateWidgetFullyInside(Widget widget)
		{
			widget.DoNotRenderIfNotFullyInsideScissor = false;
		}

		// Token: 0x060013A2 RID: 5026 RVA: 0x000355ED File Offset: 0x000337ED
		protected override void OnParallelUpdate(float dt)
		{
			base.OnParallelUpdate(dt);
			base.ApplyActionToAllChildrenRecursive(this._fullyInsideAction);
		}

		// Token: 0x060013A3 RID: 5027 RVA: 0x00035604 File Offset: 0x00033804
		private void PostMessage(string message)
		{
			if (message.IndexOf(this._detailOpeningTag, StringComparison.Ordinal) > 0)
			{
				foreach (ChatLogItemWidget.ChatMultiLineElement chatMultiLineElement in this.GetFormattedLinesFromMessage(message))
				{
					RichTextWidget widget = new RichTextWidget(base.Context)
					{
						Id = "FormattedLineRichTextWidget",
						WidthSizePolicy = SizePolicy.StretchToParent,
						HeightSizePolicy = SizePolicy.CoverChildren,
						Brush = this.OneLineTextWidget.ReadOnlyBrush,
						MarginTop = -2f,
						MarginBottom = -2f,
						IsEnabled = false,
						Text = chatMultiLineElement.Line,
						MarginLeft = (float)(chatMultiLineElement.IdentModifier * this._defaultMarginLeftPerIndent) * base._inverseScaleToUse,
						ClipContents = false,
						DoNotRenderIfNotFullyInsideScissor = false
					};
					this.CollapsableWidget.AddChild(widget);
				}
				this.CollapsableWidget.IsVisible = true;
				this.OneLineTextWidget.IsVisible = false;
				return;
			}
			this.OneLineTextWidget.Text = message;
			this.CollapsableWidget.IsVisible = false;
			this.OneLineTextWidget.IsVisible = true;
		}

		// Token: 0x060013A4 RID: 5028 RVA: 0x0003573C File Offset: 0x0003393C
		private List<ChatLogItemWidget.ChatMultiLineElement> GetFormattedLinesFromMessage(string message)
		{
			List<ChatLogItemWidget.ChatMultiLineElement> list = new List<ChatLogItemWidget.ChatMultiLineElement>();
			XmlDocument xmlDocument = new XmlDocument();
			int num = message.IndexOf(this._detailOpeningTag, StringComparison.Ordinal);
			string line = message.Substring(0, num);
			string text = message.Substring(num, message.Length - num);
			text = this._detailOpeningTag + text + this._detailClosingTag;
			list.Add(new ChatLogItemWidget.ChatMultiLineElement(line, 0));
			try
			{
				xmlDocument.LoadXml(text);
				this.AddLinesFromXMLRecur(xmlDocument.FirstChild, ref list, 0);
			}
			catch (Exception ex)
			{
				Debug.FailedAssert("Couldn't parse chat log message: " + ex.Message, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.GauntletUI.Widgets\\Chat\\ChatLogItemWidget.cs", "GetFormattedLinesFromMessage", 111);
			}
			return list;
		}

		// Token: 0x060013A5 RID: 5029 RVA: 0x000357F0 File Offset: 0x000339F0
		private void AddLinesFromXMLRecur(XmlNode currentNode, ref List<ChatLogItemWidget.ChatMultiLineElement> lineList, int currentIndentModifier)
		{
			if (currentNode.NodeType == XmlNodeType.Text)
			{
				lineList.Add(new ChatLogItemWidget.ChatMultiLineElement(currentNode.InnerText, currentIndentModifier));
				for (int i = 0; i < currentNode.ChildNodes.Count; i++)
				{
					this.AddLinesFromXMLRecur(currentNode.ChildNodes.Item(i), ref lineList, currentIndentModifier + 1);
				}
				return;
			}
			for (int j = 0; j < currentNode.ChildNodes.Count; j++)
			{
				this.AddLinesFromXMLRecur(currentNode.ChildNodes.Item(j), ref lineList, currentIndentModifier + 1);
			}
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x060013A6 RID: 5030 RVA: 0x00035872 File Offset: 0x00033A72
		// (set) Token: 0x060013A7 RID: 5031 RVA: 0x0003587A File Offset: 0x00033A7A
		[Editor(false)]
		public RichTextWidget OneLineTextWidget
		{
			get
			{
				return this._oneLineTextWidget;
			}
			set
			{
				if (this._oneLineTextWidget != value)
				{
					this._oneLineTextWidget = value;
				}
			}
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x060013A8 RID: 5032 RVA: 0x0003588C File Offset: 0x00033A8C
		// (set) Token: 0x060013A9 RID: 5033 RVA: 0x00035894 File Offset: 0x00033A94
		[Editor(false)]
		public ChatCollapsableListPanel CollapsableWidget
		{
			get
			{
				return this._collapsableWidget;
			}
			set
			{
				if (this._collapsableWidget != value)
				{
					this._collapsableWidget = value;
				}
			}
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x060013AA RID: 5034 RVA: 0x000358A6 File Offset: 0x00033AA6
		// (set) Token: 0x060013AB RID: 5035 RVA: 0x000358AE File Offset: 0x00033AAE
		[Editor(false)]
		public string ChatLine
		{
			get
			{
				return this._chatLine;
			}
			set
			{
				if (this._chatLine != value)
				{
					this._chatLine = value;
					this.PostMessage(value);
				}
			}
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x060013AC RID: 5036 RVA: 0x000358CC File Offset: 0x00033ACC
		// (set) Token: 0x060013AD RID: 5037 RVA: 0x000358D4 File Offset: 0x00033AD4
		[Editor(false)]
		public ChatLogWidget ChatLogWidget
		{
			get
			{
				return this._chatLogWidget;
			}
			set
			{
				if (this._chatLogWidget != value)
				{
					this._chatLogWidget = value;
				}
			}
		}

		// Token: 0x040008DE RID: 2270
		private int _defaultMarginLeftPerIndent = 20;

		// Token: 0x040008DF RID: 2271
		private string _detailOpeningTag = "<Detail>";

		// Token: 0x040008E0 RID: 2272
		private string _detailClosingTag = "</Detail>";

		// Token: 0x040008E1 RID: 2273
		private Action<Widget> _fullyInsideAction;

		// Token: 0x040008E2 RID: 2274
		private ChatLogWidget _chatLogWidget;

		// Token: 0x040008E3 RID: 2275
		private string _chatLine;

		// Token: 0x040008E4 RID: 2276
		private RichTextWidget _oneLineTextWidget;

		// Token: 0x040008E5 RID: 2277
		private ChatCollapsableListPanel _collapsableWidget;

		// Token: 0x020001D3 RID: 467
		public struct ChatMultiLineElement
		{
			// Token: 0x0600157F RID: 5503 RVA: 0x0003A23F File Offset: 0x0003843F
			public ChatMultiLineElement(string line, int identModifier)
			{
				this.Line = line;
				this.IdentModifier = identModifier;
			}

			// Token: 0x04000A58 RID: 2648
			public string Line;

			// Token: 0x04000A59 RID: 2649
			public int IdentModifier;
		}
	}
}
