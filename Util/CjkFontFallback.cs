using BeatSaberMarkupLanguage;
using BeatSaberMarkupLanguage.Util;
using IPA.Utilities.Async;
using System;
using System.Linq;
using System.Threading.Tasks;
using TMPro;

namespace BetterSongSearch.Util {
	/// <summary>
	/// 中文字体兜底。
	///
	/// BSML 1.12.x 启动时会把游戏自带的中日韩 fallback 字体从主字体上移除，只补一个不含中文的
	/// Segoe UI，导致插件 UI 里的中文变成方块。这里在系统字体加载完成、主菜单出现后，把 Windows
	/// 自带的中文字体挂到 BSML 主字体的 fallback 链上。任何一步失败只写日志，不影响插件加载。
	///
	/// 注意：可能有多个插件同时做同样的兜底（另一个插件也会调用 BSML 的字体加载），
	/// 因此字体列表/主字体可能晚一点才就绪，这里做有限次重试而不是只试一次。
	/// </summary>
	internal static class CjkFontFallback {
		private static readonly string[] CandidateFamilies = {
			"Microsoft YaHei UI",
			"Microsoft YaHei",
			"Microsoft JhengHei UI",
			"SimSun",
		};

		private const int MaxAttempts = 60;
		private const int RetryDelayMs = 250;
		private const int ReloadFontsEveryAttempts = 8;

		internal static void Init() {
			Task.Run(ApplyWhenReadyAsync);
		}

		private static async Task ApplyWhenReadyAsync() {
			try {
				await FontManager.AsyncLoadSystemFonts();
			} catch(Exception ex) {
				Plugin.Log?.Warn($"CJK font fallback: 系统字体加载失败：{ex.Message}");
			}

			try {
				await MainMenuAwaiter.WaitForMainMenuAsync();
			} catch(Exception ex) {
				Plugin.Log?.Warn($"CJK font fallback: 等待主菜单失败：{ex.Message}");
				return;
			}

			for(int attempt = 0; attempt < MaxAttempts; attempt++) {
				try {
					int added = await UnityMainThreadTaskScheduler.Factory.StartNew(ApplyOnMainThread);
					if(added > 0) {
						Plugin.Log?.Info($"CJK font fallback: 已挂载 {added} 个中文字体到 BSML 主字体");
						return;
					}
				} catch(Exception ex) {
					Plugin.Log?.Warn($"CJK font fallback: 应用字体失败：{ex.Message}");
					return;
				}

				// 另一个插件可能正在同时加载字体，隔一会儿重新尝试一次系统字体加载。
				if(attempt > 0 && attempt % ReloadFontsEveryAttempts == 0) {
					try {
						await FontManager.AsyncLoadSystemFonts();
					} catch {
						// 忽略：下一次轮询继续尝试
					}
				}

				await Task.Delay(RetryDelayMs);
			}

			Plugin.Log?.Warn("CJK font fallback: 未能挂载中文字体（可能需要安装微软雅黑，或主字体尚未就绪）");
		}

		/// <summary>必须在主线程调用。返回本次新增的字体数量。</summary>
		private static int ApplyOnMainThread() {
			TMP_FontAsset mainFont = BeatSaberUI.MainTextFont;
			if(mainFont == null)
				return 0;

			var fallbacks = mainFont.fallbackFontAssetTable;
			if(fallbacks == null)
				return 0;

			int added = 0;
			int alreadyPresent = 0;
			foreach(string family in CandidateFamilies) {
				try {
					if(!FontManager.TryGetTMPFontByFamily(family, out TMP_FontAsset font) || font == null)
						continue;

					// 其它插件可能已经挂过同样的字体，这种情况也算"字体就绪"，不再重试。
					if(fallbacks.Any(x => x != null && x.name == font.name)) {
						alreadyPresent++;
						continue;
					}

					fallbacks.Add(font);
					added++;
				} catch(Exception ex) {
					Plugin.Log?.Warn($"CJK font fallback: 加载字体 \"{family}\" 失败：{ex.Message}");
				}
			}

			if(added == 0 && alreadyPresent > 0)
				return 1;

			// added == 0 时可能是字体链里已存在（其它插件已挂载）或字体还没加载好。
			// 两种情况都由调用方继续重试 / 结束，不在这里区分。
			return added;
		}
	}
}
