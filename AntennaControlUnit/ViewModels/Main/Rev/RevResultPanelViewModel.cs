using System.Collections.ObjectModel;
using AntennaControlUnit.Enums;
using AntennaControlUnit.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.ViewModels.Main.Rev;

/// <summary>
/// REV結果読込のViewModel。右のファイル選択と、中央の素子マップ・グラフの両方で同じインスタンスを使う。
/// </summary>
public partial class RevResultPanelViewModel : RevViewViewModelBase
{
    /// <summary>
    /// フォルダ内のファイル一覧(新しい順)。
    /// モックのため見本を入れている。本実装では指定フォルダから作る。
    /// </summary>
    public ObservableCollection<RevResultFile> Files { get; } =
    [
        CreateSampleFile(new DateTime(2026, 12, 8, 14, 20, 0), "20261208_1420_29000MHz.csv", ModuleGroups.Group1, 1456),
        CreateSampleFile(new DateTime(2026, 12, 7, 10, 5, 0), "20261207_1005_29000MHz.csv", ModuleGroups.Group1, 1456),
        CreateSampleFile(new DateTime(2026, 12, 4, 16, 42, 0), "20261204_1642_29000MHz_中断.csv", ModuleGroups.Group1, 312),
        CreateSampleFile(new DateTime(2026, 12, 2, 9, 15, 0), "20261202_0915_29000MHz.csv", ModuleGroups.Group2, 1456),
    ];

    /// <summary>
    /// 一覧で選んでいるファイル
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsContentVisible))]
    public partial RevResultFile? SelectedFile { get; set; }

    /// <inheritdoc/>
    public override bool IsContentVisible => SelectedFile is not null;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public RevResultPanelViewModel()
    {
        // 保存した結果は増えないため、追いかけない。開いたときからグラフを並べる
        IsFollowing = false;
        RevTestViewType = RevTestViewTypes.MapAndGraph;

        // portを切り替えると素子マップの値が読み直されるため、そのたびにREV補正位相を入れ直す
        ElementMap.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(ElementMapPanelViewModel.DisplayPortType))
            {
                ShowCorrectionPhase();
            }
        };
    }

    partial void OnSelectedFileChanged(RevResultFile? value)
    {
        LoadResults(value);
    }

    /// <summary>
    /// ファイルの結果を読み込む。null のときは空にする。
    /// モックのため、仮の値を作る。本実装ではCSVを読み込む。
    /// </summary>
    private void LoadResults(RevResultFile? file)
    {
        var count = file?.MeasuredPortCount ?? 0;
        var day = file?.MeasuredAt.Day ?? 0;

        results.Clear();
        results.AddRange(Enumerable.Range(0, count).Select(i => CreateSampleMeasurement(i, day * 10000 + i)));
        ShowCorrectionPhase();
        Measurement = results.FirstOrDefault();
    }

    /// <summary>
    /// 素子マップの色と文字を、読み込んだ結果にする。結果がない素子は「データなし」にする
    /// </summary>
    private void ShowCorrectionPhase()
    {
        var measurements = results
            .Where(x => x.PortType == ElementMap.DisplayPortType)
            .ToDictionary(x => x.ElementNumber);

        foreach (var element in ElementMap.Elements)
        {
            var measurement = measurements.GetValueOrDefault(element.Number);
            element.ColorPhase = measurement?.CorrectionPhase;
            var stateText = measurement is null ? "データなし" : string.Empty;
            element.ShowRevResultText(measurement?.CorrectionPhase, measurement?.PeakToPeak, stateText);
        }
    }

    /// <summary>
    /// 見本のファイルを作る。
    /// </summary>
    private static RevResultFile CreateSampleFile(DateTime measuredAt, string fileName, ModuleGroups group, int measuredPortCount)
    {
        return new RevResultFile()
        {
            MeasuredAt = measuredAt,
            FileName = fileName,
            Kind = ModuleKinds.Kind1,
            Group = group,
            Frequency = 29000,
            OutputPower = -10,
            Method = RevMethodTypes.TraditionalRev,
            MeasuredPortCount = measuredPortCount,
            PortCount = 1456,
        };
    }
}
