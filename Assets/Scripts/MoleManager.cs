
using System.Collections;
using UnityEngine;
using TMPro;

public class MoleManager : MonoBehaviour
{
    public GameObject[] moles;

    public float moveDistance = 0.15f;
    public float moveTime = 0.3f;
    public float stayTime = 2f;
    public float spawnDelay = 0.5f;

    // 타격 후 내려가는 시간
    public float hitDownTime = 0.25f;

    public int score = 0;
    public float gameTime = 30f;

    public TMP_Text scoreText;
    public TMP_Text timeText;

    public bool autoStart = true;

    private float remainingTime;
    private bool isPlaying = false;

    private Vector3[] upPositions;
    private Vector3[] downPositions;

    private int currentMole = -1;
    private bool isHit = false;

    void Start()
    {
        upPositions = new Vector3[moles.Length];
        downPositions = new Vector3[moles.Length];

        for (int i = 0; i < moles.Length; i++)
        {
            upPositions[i] =
                moles[i].transform.localPosition;

            Vector3 offset = moles[i].transform.parent
                .InverseTransformVector(
                    Vector3.up * moveDistance);

            downPositions[i] = upPositions[i] - offset;

            moles[i].transform.localPosition =
                downPositions[i];

            moles[i].SetActive(false);
        }

        remainingTime = gameTime;
        UpdateUI();

        if (autoStart)
        {
            StartGame();
        }
    }

    void Update()
    {
        if (!isPlaying)
            return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            EndGame();
        }

        UpdateUI();
    }

    public void StartGame()
    {
        if (isPlaying)
            return;

        score = 0;
        remainingTime = gameTime;

        currentMole = -1;
        isHit = false;
        isPlaying = true;

        HideAllMoles();
        UpdateUI();

        StartCoroutine(SpawnMole());
    }

    IEnumerator SpawnMole()
    {
        while (isPlaying)
        {
            yield return new WaitForSeconds(spawnDelay);

            int index = Random.Range(0, moles.Length);

            currentMole = index;
            isHit = false;

            moles[index].SetActive(true);

            // 두더지 올라오기
            yield return StartCoroutine(MoveMole(
                index,
                downPositions[index],
                upPositions[index],
                moveTime,
                true));

            float timer = 0f;

            while (timer < stayTime && !isHit)
            {
                timer += Time.deltaTime;
                yield return null;
            }

            currentMole = -1;

            // 타격 여부에 따라 내려가는 속도 변경
            float downTime = isHit
                ? hitDownTime
                : moveTime;

            // 현재 위치부터 자연스럽게 내려가기
            yield return StartCoroutine(MoveMole(
                index,
                moles[index].transform.localPosition,
                downPositions[index],
                downTime,
                false));

            // 완전히 내려간 후 비활성화
            moles[index].SetActive(false);
        }
    }

    IEnumerator MoveMole(
        int index,
        Vector3 from,
        Vector3 to,
        float duration,
        bool stopOnHit)
    {
        float time = 0f;

        while (time < duration)
        {
            if (stopOnHit && isHit)
                yield break;

            time += Time.deltaTime;

            float t = Mathf.Clamp01(time / duration);

            // 부드러운 이동 효과
            t = Mathf.SmoothStep(0f, 1f, t);

            moles[index].transform.localPosition =
                Vector3.Lerp(from, to, t);

            yield return null;
        }

        moles[index].transform.localPosition = to;
    }

    public void HitMole(GameObject target)
    {
        if (!isPlaying || currentMole < 0 || isHit)
            return;

        if (target != moles[currentMole])
            return;

        isHit = true;

        score += 100;

        // 즉시 사라지지 않고
        // SpawnMole에서 내려가는 동작 실행

        UpdateUI();

        Debug.Log("SCORE : " + score);
    }

    void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString("D4");
        }

        if (timeText != null)
        {
            timeText.text =
                Mathf.CeilToInt(remainingTime)
                .ToString("D2");
        }
    }

    void HideAllMoles()
    {
        for (int i = 0; i < moles.Length; i++)
        {
            moles[i].transform.localPosition =
                downPositions[i];

            moles[i].SetActive(false);
        }
    }

    void EndGame()
    {
        isPlaying = false;
        currentMole = -1;

        StopAllCoroutines();
        HideAllMoles();
        UpdateUI();

        Debug.Log("GAME OVER");
        Debug.Log("FINAL SCORE : " + score);
    }
}
