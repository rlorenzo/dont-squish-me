using UnityEngine;
using TMPro;

namespace DSM.Editor
{
    public class PerformanceMeter : MonoBehaviour
    {
        [Header("Display")]
        [SerializeField] private TextMeshProUGUI fpsText;
        [SerializeField] private TextMeshProUGUI avgFpsText;
        [SerializeField] private TextMeshProUGUI minFpsText;
        [SerializeField] private TextMeshProUGUI maxFpsText;
        [SerializeField] private TextMeshProUGUI frameTimeText;
        [SerializeField] private TextMeshProUGUI memoryText;

        [Header("Settings")]
        [SerializeField] private float updateInterval = 0.5f;
        [SerializeField] private int sampleSize = 100;
        [SerializeField] private KeyCode toggleKey = KeyCode.F12;

        private float[] fpsSamples;
        private int sampleIndex;
        private float deltaTime;
        private float updateTimer;
        private int frameCount;
        private float accumulatedTime;
        private float minFps = float.MaxValue;
        private float maxFps = float.MinValue;

        private void Start()
        {
            fpsSamples = new float[sampleSize];
        }

        private void Update()
        {
            if (Input.GetKeyDown(toggleKey))
            {
                gameObject.SetActive(!gameObject.activeSelf);
            }

            deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
            frameCount++;
            accumulatedTime += Time.unscaledDeltaTime;

            float currentFps = 1f / Time.unscaledDeltaTime;
            fpsSamples[sampleIndex] = currentFps;
            sampleIndex = (sampleIndex + 1) % sampleSize;

            if (currentFps < minFps) minFps = currentFps;
            if (currentFps > maxFps) maxFps = currentFps;

            updateTimer += Time.unscaledDeltaTime;
            if (updateTimer >= updateInterval)
            {
                UpdateDisplay();
                updateTimer = 0;
            }
        }

        private void UpdateDisplay()
        {
            float fps = frameCount / accumulatedTime;
            frameCount = 0;
            accumulatedTime = 0;

            if (fpsText != null)
            {
                fpsText.text = $"FPS: {Mathf.RoundToInt(fps)}";
                fpsText.color = GetFPSColor(fps);
            }

            if (avgFpsText != null)
            {
                float avgFps = CalculateAverageFPS();
                avgFpsText.text = $"Avg: {Mathf.RoundToInt(avgFps)}";
            }

            if (minFpsText != null)
            {
                minFpsText.text = $"Min: {Mathf.RoundToInt(minFps)}";
            }

            if (maxFpsText != null)
            {
                maxFpsText.text = $"Max: {Mathf.RoundToInt(maxFps)}";
            }

            if (frameTimeText != null)
            {
                float msec = deltaTime * 1000f;
                frameTimeText.text = $"Frame Time: {msec:0.00}ms";
            }

            if (memoryText != null)
            {
                long totalMemory = System.GC.GetTotalMemory(false) / 1048576;
                memoryText.text = $"Memory: {totalMemory}MB";
            }
        }

        private float CalculateAverageFPS()
        {
            float sum = 0f;
            for (int i = 0; i < fpsSamples.Length; i++)
            {
                sum += fpsSamples[i];
            }
            return sum / fpsSamples.Length;
        }

        private Color GetFPSColor(float fps)
        {
            if (fps >= 90) return Color.green;
            if (fps >= 72) return Color.yellow;
            if (fps >= 60) return new Color(1f, 0.5f, 0f); // Orange
            return Color.red;
        }

        public void ResetStats()
        {
            minFps = float.MaxValue;
            maxFps = float.MinValue;
            for (int i = 0; i < fpsSamples.Length; i++)
            {
                fpsSamples[i] = 0f;
            }
            Debug.Log("[PerformanceMeter] Stats reset");
        }
    }
}
