using UnityEngine;

public class Pin : MonoBehaviour
{
    private bool isFallen = false;


    void Update()
    {
        CheckIfFallen();
    }

    // ピンが倒れたかを判定するメソッド
    public bool CheckIfFallen()
    {
        // 既に倒れている場合は再判定しない
        if (isFallen)
        {
            return true;
        }

        // transform.upは、オブジェクトのローカルの上方向ベクトル
        // Vector3.upは、ワールド空間の上方向ベクトル
        // 両者の内積（Dot）を計算し、倒れ具合を判定する
        // 直立しているときはDotが1に近く、完全に横倒しになると0に近づく
        float dotProduct = Vector3.Dot(transform.up, Vector3.up);

        // 倒れたと判定する閾値を設定（0.5fは例。適切な値に調整してください）
        if (dotProduct < 0.5f)
        {
            isFallen = true;
            Debug.Log("ピンが倒れました: " + gameObject.name);
            return true;
        }
        return false;
    }
}

