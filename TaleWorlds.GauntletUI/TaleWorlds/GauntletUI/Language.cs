using System;
using System.Collections.Generic;
using System.Xml;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.GauntletUI
{
	// Token: 0x02000022 RID: 34
	public class Language : ILanguage
	{
		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000E623 File Offset: 0x0000C823
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x0000E62B File Offset: 0x0000C82B
		public char[] ForbiddenStartOfLineCharacters { get; private set; }

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x0000E634 File Offset: 0x0000C834
		// (set) Token: 0x060002D6 RID: 726 RVA: 0x0000E63C File Offset: 0x0000C83C
		public char[] ForbiddenEndOfLineCharacters { get; private set; }

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000E645 File Offset: 0x0000C845
		// (set) Token: 0x060002D8 RID: 728 RVA: 0x0000E64D File Offset: 0x0000C84D
		public string LanguageID { get; private set; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x0000E656 File Offset: 0x0000C856
		// (set) Token: 0x060002DA RID: 730 RVA: 0x0000E65E File Offset: 0x0000C85E
		public string DefaultFontName { get; private set; }

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060002DB RID: 731 RVA: 0x0000E667 File Offset: 0x0000C867
		// (set) Token: 0x060002DC RID: 732 RVA: 0x0000E66F File Offset: 0x0000C86F
		public bool DoesFontRequireSpaceForNewline { get; private set; } = true;

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060002DD RID: 733 RVA: 0x0000E678 File Offset: 0x0000C878
		// (set) Token: 0x060002DE RID: 734 RVA: 0x0000E680 File Offset: 0x0000C880
		public Font DefaultFont { get; private set; }

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060002DF RID: 735 RVA: 0x0000E689 File Offset: 0x0000C889
		// (set) Token: 0x060002E0 RID: 736 RVA: 0x0000E691 File Offset: 0x0000C891
		public char LineSeperatorChar { get; private set; }

		// Token: 0x060002E1 RID: 737 RVA: 0x0000E69A File Offset: 0x0000C89A
		public bool FontMapHasKey(string keyFontName)
		{
			return this._fontMap.ContainsKey(keyFontName);
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000E6A8 File Offset: 0x0000C8A8
		public Font GetMappedFont(string keyFontName)
		{
			return this._fontMap[keyFontName];
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0000E6B6 File Offset: 0x0000C8B6
		private Language()
		{
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000E6D0 File Offset: 0x0000C8D0
		public static Language CreateFrom(XmlNode languageNode, FontFactory fontFactory)
		{
			Language language = new Language
			{
				LanguageID = languageNode.Attributes["id"].InnerText
			};
			Language language2 = language;
			XmlAttribute xmlAttribute = languageNode.Attributes["DefaultFont"];
			language2.DefaultFontName = (((xmlAttribute != null) ? xmlAttribute.InnerText : null) ?? "Galahad");
			Language language3 = language;
			XmlAttribute xmlAttribute2 = languageNode.Attributes["LineSeperatorChar"];
			language3.LineSeperatorChar = ((xmlAttribute2 != null) ? xmlAttribute2.InnerText[0] : '-');
			language.DefaultFont = fontFactory.GetFont(language.DefaultFontName);
			foreach (object obj in languageNode.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.NodeType == XmlNodeType.Element)
				{
					if (xmlNode.Name == "Map")
					{
						string innerText = xmlNode.Attributes["From"].InnerText;
						string innerText2 = xmlNode.Attributes["To"].InnerText;
						language._fontMap.Add(innerText, fontFactory.GetFont(innerText2));
					}
					else if (xmlNode.Name == "NewlineDoesntRequireSpace")
					{
						language.DoesFontRequireSpaceForNewline = false;
					}
					else if (xmlNode.Name == "ForbiddenStartOfLineCharacters")
					{
						Language language4 = language;
						XmlAttribute xmlAttribute3 = xmlNode.Attributes["Characters"];
						language4.ForbiddenStartOfLineCharacters = ((xmlAttribute3 != null) ? xmlAttribute3.InnerText.ToCharArray() : null);
					}
					else if (xmlNode.Name == "ForbiddenEndOfLineCharacters")
					{
						Language language5 = language;
						XmlAttribute xmlAttribute4 = xmlNode.Attributes["Characters"];
						language5.ForbiddenEndOfLineCharacters = ((xmlAttribute4 != null) ? xmlAttribute4.InnerText.ToCharArray() : null);
					}
				}
			}
			return language;
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0000E8B4 File Offset: 0x0000CAB4
		IEnumerable<char> ILanguage.GetForbiddenStartOfLineCharacters()
		{
			return this.ForbiddenStartOfLineCharacters;
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000E8BC File Offset: 0x0000CABC
		IEnumerable<char> ILanguage.GetForbiddenEndOfLineCharacters()
		{
			return this.ForbiddenEndOfLineCharacters;
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000E8C4 File Offset: 0x0000CAC4
		bool ILanguage.IsCharacterForbiddenAtStartOfLine(char character)
		{
			if (this.ForbiddenStartOfLineCharacters == null || this.ForbiddenStartOfLineCharacters.Length == 0)
			{
				return false;
			}
			for (int i = 0; i < this.ForbiddenStartOfLineCharacters.Length; i++)
			{
				if (this.ForbiddenStartOfLineCharacters[i] == character)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0000E908 File Offset: 0x0000CB08
		bool ILanguage.IsCharacterForbiddenAtEndOfLine(char character)
		{
			if (this.ForbiddenEndOfLineCharacters == null || this.ForbiddenEndOfLineCharacters.Length == 0)
			{
				return false;
			}
			for (int i = 0; i < this.ForbiddenEndOfLineCharacters.Length; i++)
			{
				if (this.ForbiddenEndOfLineCharacters[i] == character)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0000E949 File Offset: 0x0000CB49
		string ILanguage.GetLanguageID()
		{
			return this.LanguageID;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0000E951 File Offset: 0x0000CB51
		string ILanguage.GetDefaultFontName()
		{
			return this.DefaultFontName;
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0000E959 File Offset: 0x0000CB59
		Font ILanguage.GetDefaultFont()
		{
			return this.DefaultFont;
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0000E961 File Offset: 0x0000CB61
		char ILanguage.GetLineSeperatorChar()
		{
			return this.LineSeperatorChar;
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0000E969 File Offset: 0x0000CB69
		bool ILanguage.DoesLanguageRequireSpaceForNewline()
		{
			return this.DoesFontRequireSpaceForNewline;
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000E971 File Offset: 0x0000CB71
		bool ILanguage.FontMapHasKey(string keyFontName)
		{
			return this._fontMap.ContainsKey(keyFontName);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000E97F File Offset: 0x0000CB7F
		Font ILanguage.GetMappedFont(string keyFontName)
		{
			return this._fontMap[keyFontName];
		}

		// Token: 0x04000175 RID: 373
		private readonly Dictionary<string, Font> _fontMap = new Dictionary<string, Font>();
	}
}
