using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace TaleWorlds.Library
{
	// Token: 0x02000090 RID: 144
	public static class SRTHelper
	{
		// Token: 0x020000E5 RID: 229
		public static class SrtParser
		{
			// Token: 0x060007A8 RID: 1960 RVA: 0x00019478 File Offset: 0x00017678
			public static List<SRTHelper.SubtitleItem> ParseStream(Stream subtitleStream, Encoding encoding)
			{
				if (!subtitleStream.CanRead || !subtitleStream.CanSeek)
				{
					throw new ArgumentException("Given subtitle file is not readable.");
				}
				subtitleStream.Position = 0L;
				TextReader reader = new StreamReader(subtitleStream, encoding, true);
				List<SRTHelper.SubtitleItem> list = new List<SRTHelper.SubtitleItem>();
				List<string> list2 = SRTHelper.SrtParser.GetSrtSubTitleParts(reader).ToList<string>();
				if (list2.Count <= 0)
				{
					throw new FormatException("Parsing as srt returned no srt part.");
				}
				foreach (string text in list2)
				{
					List<string> list3 = (from s in text.Split(new string[]
					{
						Environment.NewLine
					}, StringSplitOptions.None)
					select s.Trim() into l
					where !string.IsNullOrEmpty(l)
					select l).ToList<string>();
					SRTHelper.SubtitleItem subtitleItem = new SRTHelper.SubtitleItem();
					foreach (string text2 in list3)
					{
						if (subtitleItem.StartTime == 0 && subtitleItem.EndTime == 0)
						{
							int startTime;
							int endTime;
							if (SRTHelper.SrtParser.TryParseTimecodeLine(text2, out startTime, out endTime))
							{
								subtitleItem.StartTime = startTime;
								subtitleItem.EndTime = endTime;
							}
						}
						else
						{
							subtitleItem.Lines.Add(text2);
						}
					}
					if ((subtitleItem.StartTime != 0 || subtitleItem.EndTime != 0) && subtitleItem.Lines.Count > 0)
					{
						list.Add(subtitleItem);
					}
				}
				if (list.Count > 0)
				{
					return list;
				}
				throw new ArgumentException("Stream is not in a valid Srt format");
			}

			// Token: 0x060007A9 RID: 1961 RVA: 0x00019644 File Offset: 0x00017844
			private static IEnumerable<string> GetSrtSubTitleParts(TextReader reader)
			{
				MBStringBuilder sb = default(MBStringBuilder);
				sb.Initialize(16, "GetSrtSubTitleParts");
				string text;
				while ((text = reader.ReadLine()) != null)
				{
					if (string.IsNullOrEmpty(text.Trim()))
					{
						string text2 = sb.ToStringAndRelease().TrimEnd(Array.Empty<char>());
						if (!string.IsNullOrEmpty(text2))
						{
							yield return text2;
						}
						sb.Initialize(16, "GetSrtSubTitleParts");
					}
					else
					{
						sb.AppendLine<string>(text);
					}
				}
				if (sb.Length > 0)
				{
					yield return sb.ToStringAndRelease();
				}
				else
				{
					sb.Release();
				}
				yield break;
			}

			// Token: 0x060007AA RID: 1962 RVA: 0x00019654 File Offset: 0x00017854
			private static bool TryParseTimecodeLine(string line, out int startTc, out int endTc)
			{
				string[] array = line.Split(SRTHelper.SrtParser._delimiters, StringSplitOptions.None);
				if (array.Length != 2)
				{
					startTc = -1;
					endTc = -1;
					return false;
				}
				startTc = SRTHelper.SrtParser.ParseSrtTimecode(array[0]);
				endTc = SRTHelper.SrtParser.ParseSrtTimecode(array[1]);
				return true;
			}

			// Token: 0x060007AB RID: 1963 RVA: 0x00019694 File Offset: 0x00017894
			private static int ParseSrtTimecode(string s)
			{
				Match match = Regex.Match(s, "[0-9]+:[0-9]+:[0-9]+([,\\.][0-9]+)?");
				if (match.Success)
				{
					s = match.Value;
					TimeSpan timeSpan;
					if (TimeSpan.TryParse(s.Replace(',', '.'), out timeSpan))
					{
						return (int)timeSpan.TotalMilliseconds;
					}
				}
				return -1;
			}

			// Token: 0x040002F6 RID: 758
			private static readonly string[] _delimiters = new string[]
			{
				"-->",
				"- >",
				"->"
			};
		}

		// Token: 0x020000E6 RID: 230
		public static class StreamHelpers
		{
			// Token: 0x060007AD RID: 1965 RVA: 0x00019700 File Offset: 0x00017900
			public static Stream CopyStream(Stream inputStream)
			{
				MemoryStream memoryStream = new MemoryStream();
				int num;
				do
				{
					byte[] buffer = new byte[1024];
					num = inputStream.Read(buffer, 0, 1024);
					memoryStream.Write(buffer, 0, num);
				}
				while (inputStream.CanRead && num > 0);
				memoryStream.ToArray();
				return memoryStream;
			}
		}

		// Token: 0x020000E7 RID: 231
		public class SubtitleItem
		{
			// Token: 0x17000104 RID: 260
			// (get) Token: 0x060007AE RID: 1966 RVA: 0x00019749 File Offset: 0x00017949
			// (set) Token: 0x060007AF RID: 1967 RVA: 0x00019751 File Offset: 0x00017951
			public int StartTime { get; set; }

			// Token: 0x17000105 RID: 261
			// (get) Token: 0x060007B0 RID: 1968 RVA: 0x0001975A File Offset: 0x0001795A
			// (set) Token: 0x060007B1 RID: 1969 RVA: 0x00019762 File Offset: 0x00017962
			public int EndTime { get; set; }

			// Token: 0x17000106 RID: 262
			// (get) Token: 0x060007B2 RID: 1970 RVA: 0x0001976B File Offset: 0x0001796B
			// (set) Token: 0x060007B3 RID: 1971 RVA: 0x00019773 File Offset: 0x00017973
			public List<string> Lines { get; set; }

			// Token: 0x060007B4 RID: 1972 RVA: 0x0001977C File Offset: 0x0001797C
			public SubtitleItem()
			{
				this.Lines = new List<string>();
			}

			// Token: 0x060007B5 RID: 1973 RVA: 0x00019790 File Offset: 0x00017990
			public override string ToString()
			{
				TimeSpan timeSpan = new TimeSpan(0, 0, 0, 0, this.StartTime);
				TimeSpan timeSpan2 = new TimeSpan(0, 0, 0, 0, this.EndTime);
				return string.Format("{0} --> {1}: {2}", timeSpan.ToString("G"), timeSpan2.ToString("G"), string.Join(Environment.NewLine, this.Lines));
			}
		}
	}
}
