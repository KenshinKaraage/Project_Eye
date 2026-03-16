using UnityEngine;
using UnityEngine.InputSystem;

public class Paper : ItemTrigger
{
    public override string GetItemName => "実験説明書";
    public override ItemType GetItemType => ItemType.INVESTIGATE;
    public override bool isActive => true;

    private PaperWindow paperWindow;
    private SearchWindow searchWindow;
    private PlayerInputMapSwitch playerInputMapSwitch;

    [SerializeField, TextArea(0, 10)] private string[] contents;
    private int currentPage;

    private void Start()
    {
        paperWindow = FindAnyObjectByType<PaperWindow>();
        searchWindow = FindAnyObjectByType<SearchWindow>();
        playerInputMapSwitch = FindAnyObjectByType<PlayerInputMapSwitch>();
    }

    public override void SearchAction()
    {

        if (playerInputMapSwitch != null && searchWindow != null)
        {
            playerInputMapSwitch.SwitchToUI();

            searchWindow.Show();
            currentPage = 0;
            ShowPage();
        }
    }

    public override void SubmitAction()
    {
        if (currentPage + 1>= contents.Length)
        {
            playerInputMapSwitch.SwitchToPlayer();
            searchWindow.Hide();
        }
        else
        {
            currentPage += 1;
            ShowPage();
        }

    }

    public override void CancelAction()
    {
        if (currentPage - 1 < 0)
        {
            playerInputMapSwitch.SwitchToPlayer();
            searchWindow.Hide();
        }
        else
        {
            currentPage -= 1;
            ShowPage();
        }
    }

    private void ShowPage()
    {
        AudioManager.I.PlaySE("調べる");
        searchWindow.ShowKey(currentPage > 0 ? "戻る" : "閉じる", currentPage + 1< contents.Length ? "次へ進む" : "終了");
        paperWindow.Show(contents[currentPage]);
    }

}
