using BeatSaberMarkupLanguage.Attributes;
using BetterSongSearch.Util;
using HMUI;
using System;
using System.Linq;
using TMPro;

namespace BetterSongSearch.UI.SplitViews {
	class UploadDetails {
		public static readonly UploadDetails instance = new UploadDetails();
		UploadDetails() { }

		[UIComponent("selectedCharacteristics")] readonly TextMeshProUGUI selectedCharacteristics = null;
		[UIComponent("selectedSongKey")] readonly TextMeshProUGUI selectedSongKey = null;
		[UIComponent("selectedSongDescription")] readonly CurvedTextMeshPro selectedSongDescription = null;
		[UIComponent("selectedRating")] readonly TextMeshProUGUI selectedRating = null;
		//[UIComponent("selectedDownloadCount")] TextMeshProUGUI selectedDownloadCount = null;
		[UIComponent("songDetailsLoading")] readonly ImageView songDetailsLoading = null;

		static string AbbreviateCharacteristic(object characteristic) => characteristic.ToString() switch {
			"Standard" => "Std",
			"OneSaber" => "One",
			"NoArrows" => "NA",
			"Lawless" => "Law",
			"Lightshow" => "LS",
			"360Degree" => "360",
			"90Degree" => "90",
			"Legacy" => "Leg",
			"Heavy" => "Hvy",
			_ => characteristic.ToString(),
		};

		public async void Populate(SongSearchSong selectedSong) {
			var modes = String.Join(", ", selectedSong.detailsSong.difficulties
				.GroupBy(x => x.characteristic)
				.Select(x => $"{x.Count()}x{AbbreviateCharacteristic(x.Key)}"));

			// 模式行在左侧窄列里，过长会溢出框：限制长度并用省略号，同时缩小字号
			const int kMaxModeChars = 28;
			if(modes.Length > kMaxModeChars)
				modes = modes.Substring(0, kMaxModeChars - 1) + "…";

			selectedCharacteristics.text = modes;
			selectedCharacteristics.fontSize = 2.6f;
			selectedCharacteristics.enableWordWrapping = false;
			selectedCharacteristics.overflowMode = TextOverflowModes.Ellipsis;
			selectedSongKey.text = selectedSong.detailsSong.key;
			//selectedDownloadCount.text = selectedSong.detailsSong.downloadCount.ToString("N0");
			selectedRating.text = selectedSong.detailsSong.rating.ToString("0.0%");
			selectedSongDescription.text = "Loading...";

			songDetailsLoading.gameObject.SetActive(true);

			string desc;
			try {
				desc = await BSSFlowCoordinator.assetLoader.GetSongDescription(selectedSong.detailsSong.key, BSSFlowCoordinator.closeCancelSource.Token);
			} catch {
				desc = "Failed to load description";
			}

			songDetailsLoading.gameObject.SetActive(false);
			selectedSongDescription.text = desc;
			selectedSongDescription.gameObject.SetActive(false);
			selectedSongDescription.gameObject.SetActive(true);
		}
	}
}
