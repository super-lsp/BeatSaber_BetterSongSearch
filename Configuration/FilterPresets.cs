using BeatSaberMarkupLanguage.Attributes;
using BeatSaberMarkupLanguage.Components.Settings;
using BetterSongSearch.UI;
using BetterSongSearch.Util;
using HMUI;
using Newtonsoft.Json;
using SongDetailsCache.Structs;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

namespace BetterSongSearch.Configuration {

	// Building this like this is kind of shit... But then again not really... Idk
	[JsonObject(MemberSerialization.OptIn)]
	class FilterOptions : NotifiableSettingsObj {
		public static FilterView filterView => BSSFlowCoordinator.filterView;

		public const float SONG_LENGTH_FILTER_MAX = 15f;
		public const float STAR_FILTER_MAX = 15f;
		public const float NJS_FILTER_MAX = 25f;
		public const float NPS_FILTER_MAX = 12f;

		[JsonProperty] public string existingSongs { get; private set; } = (string)downloadedFilterOptions[0];
		[JsonProperty] public string existingScore { get; private set; } = (string)scoreFilterOptions[0];
		internal DateTime hideOlderThan { get; private set; } = new DateTime(2018, 5, 1);
		[JsonProperty("hideOlderThan")]
		internal int _hideOlderThan {
			get => Math.Max(0, FilterView.hideOlderThanOptions.IndexOf(hideOlderThan));
			set => hideOlderThan = FilterView.hideOlderThanOptions[Mathf.Clamp(value, 0, FilterView.hideOlderThanOptions.Count - 1)];
		}

		[JsonProperty] public float minimumSongLength { get; private set; } = 0f;

		[JsonProperty("maximumSongLength")] float _maximumSongLength = 20f;
		public float maximumSongLength {
			get => _maximumSongLength >= SONG_LENGTH_FILTER_MAX ? float.MaxValue : _maximumSongLength;
			private set => _maximumSongLength = value;
		}

		[JsonProperty] public string rankedState { get; private set; } = (string)rankedFilterOptions[0];

		[JsonProperty] public float minimumStars { get; private set; } = 0f;

		[JsonProperty("maximumStars")] float _maximumStars = STAR_FILTER_MAX;
		public float maximumStars {
			get => _maximumStars >= STAR_FILTER_MAX ? float.MaxValue : _maximumStars;
			private set => _maximumStars = value;
		}

		[JsonProperty] public string mods { get; private set; } = (string)modOptions[0];

		[JsonProperty] public float minimumRating { get; private set; } = 0f;
		[JsonProperty] public int minimumVotes { get; private set; } = 0;
		[JsonProperty] public bool onlyVerifiedMappers { get; private set; } = false;
		[JsonProperty] public bool onlyCuratedMaps { get; private set; } = false;

		string _uploadersString = "";
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)] public string uploadersString { 
			get => _uploadersString; 
			set {
				if(_uploadersString == value)
					return;

				_uploadersString = value;
				if(value.Length == 0) {
					uploaders.Clear();
					return;
				}

				uploadersBlacklist = value[0] == '!';
				if(uploadersBlacklist)
					value = value.Substring(1);

				uploaders = value.ToLowerInvariant().Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries).ToHashSet();
			}
		}

		public bool uploadersBlacklist { get; private set; } = false;
		public HashSet<string> uploaders { get; private set; } = new HashSet<string>();



		public int difficulty_int = -1;
		[JsonProperty]
		public string difficulty {
			get => difficulty_int == -1 ? "Any" : ((MapDifficulty)difficulty_int).ToString();
			private set => difficulty_int = Enum.TryParse<MapDifficulty>(value, out var pDiff) ? (int)pDiff : -1;
		}

		public int characteristic_int = -1;
		[JsonProperty]
		public string characteristic {
			get => characteristic_int == -1 ? "Any" : ((MapCharacteristic)characteristic_int).ToString();
			private set => characteristic_int = Enum.TryParse<MapCharacteristic>(value, out var pChar) ? (int)pChar : -1;
		}

		[JsonProperty] public float minimumNjs { get; set; } = 0;

		[JsonProperty("maximumNjs")] public float _maximumNjs = NJS_FILTER_MAX;
		public float maximumNjs {
			get => _maximumNjs >= NJS_FILTER_MAX ? float.MaxValue : _maximumNjs;
			private set => _maximumNjs = value;
		}


		[JsonProperty] public float minimumNps { get; set; } = 0;

		[JsonProperty("maximumNps")] public float _maximumNps = NPS_FILTER_MAX;
		public float maximumNps {
			get => _maximumNps >= NPS_FILTER_MAX ? float.MaxValue : _maximumNps;
			private set => _maximumNps = value;
		}


		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)] public string mapStyleString { get; set; } = "";
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)] public string mapGenreString { get; set; } = "";
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)] public string mapGenreExcludeString { get; set; } = "";

		static ulong CalculateTagsBitfield(string tags) {
			if(tags == "" || BSSFlowCoordinator.songDetails == null)
				return 0;

			var split = tags.ToLowerInvariant().Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);

			ulong res = 0;

			foreach(var t in split) {
				// If it doesnt exist, the default for numbers is 0, and when we add that to an int nothing changes lohl
				BSSFlowCoordinator.songDetails.tags.TryGetValue(t, out var x);

				res |= x;
			}

			return res;
		}

		public ulong _mapStyleBitfield { get; private set; } = 0;
		public ulong _mapGenreBitfield { get; private set; } = 0;
		public ulong _mapGenreExcludeBitfield { get; private set; } = 0;
		internal void CalculateTagBitfields() {
			_mapStyleBitfield = CalculateTagsBitfield(mapStyleString);
			_mapGenreBitfield = CalculateTagsBitfield(mapGenreString);
			_mapGenreExcludeBitfield = CalculateTagsBitfield(mapGenreExcludeString);
		}



		[UIComponent("hideOlderThanSlider")] internal SliderSetting hideOlderThanSlider = null;
		[UIComponent("genrePickButton")] internal NoTransitionsButton genrePickButton = null;

		[UIAction("ShowGenrePicker")]
		void ShowGenrePicker() => filterView.ShowGenrePicker();

		[UIAction("UpdateData")] public static void UpdateData(object _ = null) => SharedCoroutineStarter.instance.StartCoroutine(FilterView.limitedUpdateData.CallNextFrame());

		[UIValue("difficulties")] public static readonly List<object> difficulties = Enum.GetNames(typeof(MapDifficulty)).Prepend("Any").ToList<object>();
		[UIValue("characteristics")] public static readonly List<object> characteristics = Enum.GetNames(typeof(MapCharacteristic)).Prepend("Any").ToList<object>();
		[UIValue("downloadedFilterOptions")] public static readonly List<object> downloadedFilterOptions = new List<object> { "显示全部", "仅已下载", "隐藏已下载" };
		[UIValue("scoreFilterOptions")] public static readonly List<object> scoreFilterOptions = new List<object> { "显示全部", "隐藏已通过", "仅已通过" };
		[UIValue("rankedFilterOptions")] public static readonly List<object> rankedFilterOptions = new List<object> { "显示全部", "ScoreSaber 排位", "BeatLeader 排位", "ScoreSaber 资格", "BeatLeader 资格" };

		[UIValue("modOptions")] public static readonly List<object> modOptions = new List<object> { "Any", "Noodle Extensions", "Mapping Extensions", "Chroma", "Cinema" };
		[UIValue("mapStyles")] public static readonly List<object> mapStyles = new List<object> { "Any", "accuracy", "balanced", "challenge", "dance", "fitness", "speed", "tech" };

		#region uiformatters
		static string DateTimeToStr(int d) => FilterView.hideOlderThanOptions[d].ToString("yyyy年M月", CultureInfo.InvariantCulture);
		static string FormatSongLengthLimitFloat(float d) => d >= SONG_LENGTH_FILTER_MAX ? "不限" : TimeSpan.FromMinutes(d).ToString("mm\\:ss");
		static string FormatMaxStarsFloat(float d) => d >= STAR_FILTER_MAX ? "不限" : d.ToString("0.0");
		static string PercentFloat(float d) => d.ToString("0.0%");
		static string FormatMaxNjs(float d) => d >= NJS_FILTER_MAX ? "不限" : d.ToString();
		static string FormatMaxNps(float d) => d >= NPS_FILTER_MAX ? "不限" : d.ToString();
		static string FormatShortFloat(float d) => d.ToString("0.0");
		string FormatUploaderShortInfo(string d) {
			uploadersString = d;

			if(d == "")
				return "显示全部";

			return $"{(uploadersBlacklist ? "隐藏" : "仅显示")} <color=#CCC>{uploaders.Count}</color> 个上传者";
		}
		static readonly Dictionary<string, string> zhTagNames = new Dictionary<string, string> {
			{ "Any", "任意" }, { "accuracy", "精准" }, { "balanced", "均衡" },
			{ "challenge", "挑战" }, { "dance", "舞蹈" }, { "fitness", "健身" },
			{ "speed", "速度" }, { "tech", "技术" },
		};

		internal static string FormatBeatSaverTag(string beatsaverTag) {
			if(zhTagNames.TryGetValue(beatsaverTag, out var zhTag))
				return zhTag;

			if(SongDetailsCache.BeatSaverTagsMap.map.TryGetValue(beatsaverTag, out var mappedTag))
				return mappedTag;

			return beatsaverTag;
		}
		#endregion

		/// <summary>把旧版（英文下拉选项）保存的预置值迁移为中文，避免过滤条件错乱。</summary>
		internal void MigrateLegacyFilterValues() {
			var legacy = new Dictionary<string, string> {
				{ "Show all", "显示全部" },
				{ "Only downloaded", "仅已下载" },
				{ "Hide downloaded", "隐藏已下载" },
				{ "Hide passed", "隐藏已通过" },
				{ "Only passed", "仅已通过" },
				{ "ScoreSaber Ranked", "ScoreSaber 排位" },
				{ "BeatLeader Ranked", "BeatLeader 排位" },
				{ "ScoreSaber Qualified", "ScoreSaber 资格" },
				{ "BeatLeader Qualified", "BeatLeader 资格" },
			};

			if(legacy.TryGetValue(existingSongs, out var v1)) existingSongs = v1;
			if(legacy.TryGetValue(existingScore, out var v2)) existingScore = v2;
			if(legacy.TryGetValue(rankedState, out var v3)) rankedState = v3;
		}

		[UIAction("FormatCharacteristic")]
		string FormatCharacteristic(object value) => value?.ToString() switch {
			"Any" => "任意",
			"Standard" => "标准",
			"OneSaber" => "单剑",
			"NoArrows" => "无方向",
			"Lawless" => "无序",
			"90Degree" => "90 度",
			"360Degree" => "360 度",
			"Lightshow" => "灯光秀",
			"Custom" => "自定义",
			_ => value?.ToString(),
		};

		[UIAction("FormatDifficulty")]
		string FormatDifficulty(object value) => value?.ToString() switch {
			"Any" => "任意",
			"Easy" => "简单",
			"Normal" => "普通",
			"Hard" => "困难",
			"Expert" => "专家",
			"ExpertPlus" => "专家+",
			_ => value?.ToString(),
		};

		[UIAction("FormatModOption")]
		string FormatModOption(object value) => value?.ToString() switch {
			"Any" => "任意",
			"Noodle Extensions" => "Noodle 扩展",
			"Mapping Extensions" => "Mapping 扩展",
			"Chroma" => "Chroma 染色",
			"Cinema" => "Cinema 运镜",
			_ => value?.ToString(),
		};

		public FilterOptions Clone() => (FilterOptions)MemberwiseClone();

		public string Serialize(Formatting formatting = Formatting.Indented) => JsonConvert.SerializeObject(this, formatting);
	}

	static class FilterPresets {
		public static Dictionary<string, FilterOptions> presets { get; private set; }

		public static void Init() {
			if(!Directory.Exists(ConfigUtil.PresetDir))
				Directory.CreateDirectory(ConfigUtil.PresetDir);

			if(presets != null)
				return;

			presets = new Dictionary<string, FilterOptions>();

			foreach(var preset in Directory.GetFiles(ConfigUtil.PresetDir, "*.json")) {
				try {
					var loadedPreset = JsonConvert.DeserializeObject<FilterOptions>(File.ReadAllText(preset), JsonHelpers.leanDeserializeSettings);
					loadedPreset?.MigrateLegacyFilterValues();
					presets.Add(Path.GetFileNameWithoutExtension(preset), loadedPreset);
				} catch(Exception ex) {
					Plugin.Log.Warn($"Failed to load Filter preset {Path.GetFileName(preset)}");
					Plugin.Log.Error(ex);
				}
			}
		}

		public static void Save(string name) {
			if(!Directory.Exists(ConfigUtil.PresetDir))
				Directory.CreateDirectory(ConfigUtil.PresetDir);

			name = string.Concat(name.Split(Path.GetInvalidFileNameChars())).Trim();

			name = presets.Keys.FirstOrDefault(x => x.Equals(name, StringComparison.InvariantCultureIgnoreCase)) ?? name;

			if(name.Length == 0)
				name = "Unnamed";

			presets[name] = FilterView.currentFilter.Clone();

			File.WriteAllText(ConfigUtil.GetPresetPath(name), FilterView.currentFilter.Serialize());
		}

		public static void Delete(string name) {
			if(!presets.ContainsKey(name))
				return;

			presets.Remove(name);

			File.Delete(ConfigUtil.GetPresetPath(name));
		}
	}
}
