using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Data;
using AntennaControlUnit.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AntennaControlUnit.ViewModels.Main;

/// <summary>
/// 補正値書込のViewModel。右の操作パネルと、中央の表の両方で同じインスタンスを使う。
/// </summary>
public partial class WriteCorrectionValuesPanelViewModel : ObservableObject
{
    /// <summary>
    /// フォルダ内のファイル一覧。テーブル名はファイル名から割り出す想定。
    /// モックのため見本を入れている。本実装では指定フォルダから作る。
    /// </summary>
    public ObservableCollection<CorrectionTableRow> Files { get; } =
    [
        new() { Name = "テーブル 1", FileName = "xxxx_table1_20261203.csv" },
        new() { Name = "テーブル 1", FileName = "xxxx_table1_20261202.csv" },
        new() { Name = "テーブル 1", FileName = "xxxx_table1_20261130.csv" },
        new() { Name = "テーブル 2", FileName = "xxxx_table2_20261203.csv" },
        new() { Name = "テーブル 3", FileName = "xxxx_table3_20261203.csv" },
        new() { Name = "テーブル 4", FileName = "xxxx_table4_20261203.csv" },
        new() { Name = "テーブル 5", FileName = "xxxx_table5_20261203.csv" },
        new() { Name = "テーブル 6", FileName = "xxxx_table6_20261203.csv" },
        new() { Name = "テーブル 7", FileName = "xxxx_table7_20261203.csv" },
        new() { Name = "テーブル 8", FileName = "xxxx_table8_20261130.csv" },
        new() { Name = "テーブル 8", FileName = "xxxx_table8_20261201.csv" },
        new() { Name = "テーブル 8", FileName = "xxxx_table8_20261202.csv" },
    ];

    public CollectionViewSource FileListViewSource { get; private set; }

    /// <summary>
    /// 一覧で選んでいる行
    /// </summary>
    [ObservableProperty]
    public partial CorrectionTableRow? SelectedRow { get; set; }

    /// <summary>
    /// 中央の表に出す行(X=port、Y=値)
    /// </summary>
    [ObservableProperty]
    public partial IReadOnlyList<Point> Rows { get; set; } = [];

    partial void OnSelectedRowChanged(CorrectionTableRow? value)
    {
        LoadRows(value?.FileName);
    }

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public WriteCorrectionValuesPanelViewModel()
    {
        FileListViewSource = new CollectionViewSource()
        {
            Source = Files
        };

        FileListViewSource.SortDescriptions.Add(new SortDescription()
        {
            PropertyName = "Name", Direction = ListSortDirection.Ascending
        });
        FileListViewSource.SortDescriptions.Add(new SortDescription()
        {
            PropertyName = "FileName", Direction = ListSortDirection.Descending
        });
        FileListViewSource.IsLiveSortingRequested = true;
    }

    /// <summary>
    /// ファイルの中身を表に読み込む。null のときは空にする。
    /// モックのため、ファイル名から仮の値を作る。本実装ではCSVを読み込む。
    /// </summary>
    private void LoadRows(string? fileName)
    {
        if (string.IsNullOrEmpty(fileName))
        {
            Rows = [];
            return;
        }

        var seed = fileName.Aggregate(17, (hash, c) => unchecked(hash * 31 + c));
        var random = new Random(seed);
        Rows = Enumerable.Range(1, 32)
            .Select(port => new Point(port, random.Next(-16, 17) * 11.25))
            .ToList();
    }
}
