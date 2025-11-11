using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Properties;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class MarkerManager : MonoBehaviour
{
    [SerializeField] private GameObject marker;
    [SerializeField] private float maxRange = 3f;           // 距離制限
    [SerializeField] private float samepointdis = 10f; // 同距離判定のイプシロン（浮動小数点誤差用）
    [SerializeField] private float tieTolerance = 250.0f;       // 最短との差で候補に含める閾値（斜め移動を許可するために大きめに）
    [SerializeField] private float dwellTime = 0.5f;        // テレポート後の滞在時間
    [SerializeField] private UIWorldMarkerManager pm;

    public int cup_num = 0;//紙コップの数
    public List<Vector3> cup_pos = new List<Vector3>();//紙コップの位置
    public List<int> root = new List<int>();//通過予定のルート
    public List<Vector3> visit = new List<Vector3>();//訪れた点



    public int cup = 0;
    public Vector3 now_point;
    private bool running = false;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //cup = FindRightIndex();

        if(cup_num != 0)
        {
            //now_point = cup_pos[cup];
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            FindRoot(cup_pos);
        }

        if (Input.GetKeyDown(KeyCode.B))
        {
            if (!running)
            {
                running = true;
                Debug.Log("移動開始");
                StartCoroutine(MoovLoop());
            }
        }

        //Debug.Log($"3to1:{Vector3.Distance(cup_pos[0], cup_pos[2])}");
        //Debug.Log($"3to4:{Vector3.Distance(cup_pos[2], cup_pos[3])}");

        for (int i = 1; i <= cup_num; i++)
        {
            //Vector3 pos = marker.GetComponent<RectTransform>().anchoredPosition;
            //pos = cup_pos[cup];
            //marker.GetComponent<RectTransform>().anchoredPosition = pos;
            //Debug.Log($"[Cup {i}] Center = ({cup_pos[i].x},{cup_pos[i].y})");
        }

        pm.UpdateMarkers(cup_pos);
    }

    IEnumerator MoovLoop()
    {
        FindRightIndex();//最初だけ右に配置
        Debug.Log("初期値点の設定");
        // ← 重要：最初はスタート位置で dwellTime だけ待つ（レンダリング確定）
        yield return new WaitForSeconds(dwellTime);

        while (visit.Count < cup_pos.Count)//ループスタート
        {
            Vector3 next_pos = FindNextPoint(cup_pos);//移動先の候補を探す
            if (Vector3.Distance(now_point,next_pos)<samepointdis) yield break; // 同じ点が帰ってきたら終了
            Debug.Log("移動しました");
            yield return StartCoroutine(MoveToIndex(next_pos));//移動用コルーチン起動
            now_point = next_pos;//現在地を更新
            visit.Add(next_pos);//移動先を訪れた場所リストに追加
        }
    }

    IEnumerator MoveToIndex(Vector3 next)
    {
        // テレポート（ゲーム仕様）
        Debug.Log("DDD");
        Vector3 pos = marker.GetComponent<RectTransform>().anchoredPosition;
        pos = next;
        marker.GetComponent<RectTransform>().anchoredPosition = pos;

        yield return new WaitForSeconds(dwellTime);
    }

    public Vector3 FindNextPoint(List<Vector3> pos)//次の移動地点を探す
    {
        List<int> near = new List<int>();
        List<Vector3> next = new List<Vector3>();
        List<Vector3> poss = new List<Vector3>(pos);

        Vector3 from = now_point;
        bool canmove = false;

        for(int i = 0; i < poss.Count; i++)
        {
            float dist = Vector3.Distance(from, poss[i]);
            if (dist < samepointdis) continue;//同じ点ならスキップ

            if(dist < tieTolerance && JudgeCanMove(pos[i], visit))
            {
                near.Add(i);
                next.Add(poss[i]);
                canmove = true;
            }
        }

        if (canmove)
        {
            //移動先の候補を表示
            for(int i = 0; i < near.Count; i++)
            {
                Debug.Log($"移動候補{i + 1}つ目は{near[i] + 1}です．");
            }

            Vector3 rand = next[Random.Range(0, next.Count)];
            return rand;
        }
        else
        {
            Debug.Log("移動先はありません．");
            
        }

        return from;
    }

    public void FindRoot(List<Vector3> pos)//移動予定のルートの作成
    {
        List<int> near = new List<int>();//近いところの番号
        List<Vector3> visited = new List<Vector3>();//通ったルート

        int from = cup;
        bool canmove = true;

        visited.Add(pos[from]);

        while (canmove)
        {
            canmove = false;
            near = new List<int>();

            for (int i = 0; i < pos.Count; i++)//現在地から一定範囲内の移動先を探す
            {
                if (from == i) continue;//現在地はスキップ
                float dist = Vector3.Distance(pos[from], pos[i]);
                if (dist < tieTolerance && JudgeCanMove(pos[i],visited))//設定距離以下かつ通っていなければリストにAdd
                {
                    near.Add(i);
                    canmove = true;
                }
            }

            if (canmove)
            {
                int rand = near[Random.Range(0, near.Count)];
                root.Add(rand);//付近の点から一つをルートに格納
                from = rand;
                visited.Add(pos[rand]);
                Debug.Log($"次に移動する点は{rand+1}です");
            }
            else
            {
                Debug.Log("移動できる点がなくなりました");
            }
        }
    }

    public bool JudgeCanMove(Vector3 near,List<Vector3> visited)//付近の点が通過済みの点かどうか判定通貨済みならfalse
    {
        bool judge = true;

        for(int i = 0; i < visited.Count; i++)//訪れた点リストの中にないか見つける
        {
            if (Vector3.Distance(near, visited[i]) < samepointdis)//みる点が訪れた点リストの中に存在するならFalse
            {
                judge = false;
            }
        }

        return judge;
    }

    public int FindRightIndex()//最も右の地点を探す
    {
        if (cup_num == 0)
        {
            return 0;
        }

        int best = 0;
        float bestDx = cup_pos[0].x;

        for (int k = 1; k < cup_pos.Count; k++)
        {
            float dx = cup_pos[k].x;
            if (dx > bestDx)
            {
                best = k;
                bestDx = dx;
            }
        }

        now_point = cup_pos[best];
        visit.Add(now_point);

        Vector3 pos = marker.GetComponent<RectTransform>().anchoredPosition;
        pos = cup_pos[best];
        marker.GetComponent<RectTransform>().anchoredPosition = pos;

        return best;
    }
}