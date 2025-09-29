using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    // シーン内のすべてのピンを格納する配列
    private Pin[] allPins;
    TextMeshProUGUI Score;

    void Start()
    {
        // シーン内のすべてのPinコンポーネントを検索
        allPins = FindObjectsByType<Pin>(FindObjectsSortMode.None);
        Score = GetComponent<TextMeshProUGUI>();
    }

    // 投球後、ピンが倒れた数を数えるメソッド
    public int CountFallenPins()
    {
        int fallenPinCount = 0;
        foreach (Pin pin in allPins)
        {
            if (pin.CheckIfFallen())
            {
                fallenPinCount++;
            }
        }
        return fallenPinCount;
    }

    // 例：スペースキーで倒れたピンの数を表示
    void Update()
    {
        Score.text = "Score:" + CountFallenPins();
    }
}
