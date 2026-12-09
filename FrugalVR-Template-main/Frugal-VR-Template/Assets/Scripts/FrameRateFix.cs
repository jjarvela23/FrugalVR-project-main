using UnityEngine;

public static class FrameRateFix

{

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]

    private static void Init()

    {

        Debug.Log("Frame rate fixed");

        QualitySettings.vSyncCount = 0;

        int maxHz = Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value);

        if (maxHz <= 60) maxHz = 90;

        Application.targetFrameRate = maxHz;

    }

}
