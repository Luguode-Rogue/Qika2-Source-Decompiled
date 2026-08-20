using System;
using System.IO;
using System.Threading.Tasks;

namespace TaleWorlds.Library
{
	// Token: 0x02000031 RID: 49
	public static class FileHelper
	{
		// Token: 0x060001A1 RID: 417 RVA: 0x00006CCB File Offset: 0x00004ECB
		public static SaveResult SaveFile(PlatformFilePath path, byte[] data)
		{
			return Common.PlatformFileHelper.SaveFile(path, data);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00006CD9 File Offset: 0x00004ED9
		public static SaveResult SaveFileString(PlatformFilePath path, string data)
		{
			return Common.PlatformFileHelper.SaveFileString(path, data);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00006CE7 File Offset: 0x00004EE7
		public static string GetFileFullPath(PlatformFilePath path)
		{
			return Common.PlatformFileHelper.GetFileFullPath(path);
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00006CF4 File Offset: 0x00004EF4
		public static SaveResult AppendLineToFileString(PlatformFilePath path, string data)
		{
			return Common.PlatformFileHelper.AppendLineToFileString(path, data);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00006D02 File Offset: 0x00004F02
		public static Task<SaveResult> SaveFileAsync(PlatformFilePath path, byte[] data)
		{
			return Common.PlatformFileHelper.SaveFileAsync(path, data);
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00006D10 File Offset: 0x00004F10
		public static Task<SaveResult> SaveFileStringAsync(PlatformFilePath path, string data)
		{
			return Common.PlatformFileHelper.SaveFileStringAsync(path, data);
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00006D1E File Offset: 0x00004F1E
		public static string GetError()
		{
			return Common.PlatformFileHelper.GetError();
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00006D2A File Offset: 0x00004F2A
		public static bool FileExists(PlatformFilePath path)
		{
			return Common.PlatformFileHelper.FileExists(path);
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00006D37 File Offset: 0x00004F37
		public static Task<string> GetFileContentStringAsync(PlatformFilePath path)
		{
			return Common.PlatformFileHelper.GetFileContentStringAsync(path);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00006D44 File Offset: 0x00004F44
		public static string GetFileContentString(PlatformFilePath path)
		{
			return Common.PlatformFileHelper.GetFileContentString(path);
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00006D51 File Offset: 0x00004F51
		public static void DeleteFile(PlatformFilePath path)
		{
			Common.PlatformFileHelper.DeleteFile(path);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00006D5F File Offset: 0x00004F5F
		public static PlatformFilePath[] GetFiles(PlatformDirectoryPath path, string searchPattern, SearchOption searchOption)
		{
			return Common.PlatformFileHelper.GetFiles(path, searchPattern, searchOption);
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00006D6E File Offset: 0x00004F6E
		public static byte[] GetFileContent(PlatformFilePath filePath)
		{
			return Common.PlatformFileHelper.GetFileContent(filePath);
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00006D7B File Offset: 0x00004F7B
		public static byte[] GetMetaDataContent(PlatformFilePath filePath)
		{
			return Common.PlatformFileHelper.GetMetaDataContent(filePath);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00006D88 File Offset: 0x00004F88
		public static void CopyFile(PlatformFilePath source, PlatformFilePath target)
		{
			byte[] fileContent = FileHelper.GetFileContent(source);
			FileHelper.SaveFile(target, fileContent);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00006DA4 File Offset: 0x00004FA4
		public static void CopyDirectory(string sourceDir, string destinationDir, bool recursive)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(sourceDir);
			if (!directoryInfo.Exists)
			{
				return;
			}
			DirectoryInfo[] directories = directoryInfo.GetDirectories();
			Directory.CreateDirectory(destinationDir);
			foreach (FileInfo fileInfo in directoryInfo.GetFiles())
			{
				string destFileName = Path.Combine(destinationDir, fileInfo.Name);
				fileInfo.CopyTo(destFileName);
			}
			if (recursive)
			{
				foreach (DirectoryInfo directoryInfo2 in directories)
				{
					string destinationDir2 = Path.Combine(destinationDir, directoryInfo2.Name);
					FileHelper.CopyDirectory(directoryInfo2.FullName, destinationDir2, true);
				}
			}
		}
	}
}
