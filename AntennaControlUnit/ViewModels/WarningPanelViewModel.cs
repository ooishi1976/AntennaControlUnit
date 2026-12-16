using System;
using System.Collections.ObjectModel;
using System.Linq;
using AntennaControlUnit.Enums;
using AntennaControlUnit.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AntennaControlUnit.ViewModels;

/// <summary>
/// 画面の上部に出す警告のViewModel。<br/>
/// 裏の監視で見つけた異常を出す。ユーザの操作の失敗は、ここではなくダイアログで知らせる
/// </summary>
public partial class WarningPanelViewModel : ObservableObject
{
    /// <summary>
    /// 出している警告。同じ種別は1件だけにする
    /// </summary>
    public ObservableCollection<WarningMessage> Messages { get; } = [];

    /// <summary>
    /// 警告を出しているか
    /// </summary>
    public bool IsOpen => 0 < Messages.Count;

    /// <summary>
    /// コンストラクタ
    /// </summary>
    public WarningPanelViewModel()
    {
        Messages.CollectionChanged += (_, _) => OnPropertyChanged(nameof(IsOpen));
    }

    /// <summary>
    /// 警告を出す。同じ種別の警告が出ているときは、新しい内容に入れ替える。<br/>
    /// 監視のスレッドから使うときは、UIスレッドに移してから呼ぶ
    /// </summary>
    /// <param name="kind">種別</param>
    /// <param name="text">内容</param>
    /// <param name="canClose">ユーザが閉じられるか</param>
    public void Show(WarningKinds kind, string text, bool canClose)
    {
        var message = new WarningMessage(kind, DateTime.Now, text, canClose);
        var current = Find(kind);
        if (current == null)
        {
            Messages.Add(message);
        }
        else
        {
            Messages[Messages.IndexOf(current)] = message;
        }
    }

    /// <summary>
    /// 警告を消す。異常が復旧したときに使う
    /// </summary>
    /// <param name="kind">種別</param>
    public void Clear(WarningKinds kind)
    {
        if (Find(kind) is WarningMessage message)
        {
            Messages.Remove(message);
        }
    }

    /// <summary>
    /// ユーザが警告を閉じる
    /// </summary>
    [RelayCommand]
    private void Close(WarningMessage message)
    {
        Messages.Remove(message);
    }

    private WarningMessage? Find(WarningKinds kind) => Messages.FirstOrDefault(x => x.Kind == kind);
}
