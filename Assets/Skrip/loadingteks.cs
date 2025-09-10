using UnityEngine;
using TMPro;
using System.Collections;

public class LoadingText : MonoBehaviour
{
    public TMP_Text loadingText; // drag & drop TextMeshPro UI ke sini
    private string baseText = "Loading";
    private int dotCount = 0;
    private int maxDots = 3;

    void Start()
    {
        StartCoroutine(AnimateDots());
    }

    IEnumerator AnimateDots()
    {
        while (true)
        {
            dotCount = (dotCount + 1) % (maxDots + 1); // loop 0 - 3
            loadingText.text = baseText + new string('.', dotCount);
            yield return new WaitForSeconds(0.5f); // ganti kecepatan disini
        }
    }
}
