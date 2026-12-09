using System.Text;

namespace BetterSongSearch.Util {
	/// <summary>
	/// 清理歌曲元数据里的控制字符。
	/// BeatSaver / SongDetailsCache 的部分歌曲作者名、歌名里会带 \r（甚至 \r\n），
	/// TextMeshPro 会把 \r 当成回车符导致文字在同一行被覆盖重绘（列表里表现为两首歌名重叠）。
	/// 这里统一去掉 \r 和其它控制字符，并把换行替换为空格。
	/// </summary>
	internal static class SongTextSanitizer {
		internal static string Clean(string value) {
			if(string.IsNullOrEmpty(value))
				return value;

			var sb = new StringBuilder(value.Length);
			foreach(char c in value) {
				if(c == '\r')
					continue;
				if(c == '\n' || c == '\t') {
					sb.Append(' ');
					continue;
				}
				if(char.IsControl(c))
					continue;
				sb.Append(c);
			}

			return sb.ToString().Trim();
		}
	}
}
