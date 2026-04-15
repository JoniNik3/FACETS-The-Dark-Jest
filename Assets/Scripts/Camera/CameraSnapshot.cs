using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class CameraSnapshot : MonoBehaviour
{
    [Header("Настройки Камеры")]
    public Camera _targetCamera;
    public int _framesCount = 30;
    public int _resolution = 128;

    [Header("Настройки анимации")]
    public Transform _rotatingObject;
    public bool _isRotating = true;

    [Header("Настройки Сохранения")]
    public bool _saveIndividualFrames = true;
    public bool _saveSpriteSheet = true;

    public string _nameFrames = "Frame";
    public string _pathName = "CameraSnapshotAnimation";
    public string _subPathName = "Diamond";

    [Header("Параметры Спрайт-Шита")]
    public int _columns = 4;
    public string _spriteSheetName = "DiamondSpriteSheet";

    private List<byte[]> _frameBytes = new List<byte[]>();

    public void Start() => CaptureAnimation();

    public void CaptureAnimation()
    {
        _frameBytes.Clear();
        StartCoroutine(CaptureRoutine());
    }

    IEnumerator CaptureRoutine()
    {
        string folderPath = Path.Combine(Application.dataPath, _pathName, _subPathName);
        if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

        int actualFrames = _isRotating ? _framesCount : 1;
        int actualColumns = _isRotating ? _columns : 1;

        for (int i = 0; i < actualFrames; i++)
        {

            if (_isRotating)
            {
                float angle = i * (360f / _framesCount);
                _rotatingObject.rotation = Quaternion.Euler(0, angle, 0);
            }

            yield return new WaitForEndOfFrame();

            byte[] b = TakeSnapshot(i, folderPath);
            if (_saveSpriteSheet) _frameBytes.Add(b);

            Debug.Log($"Запись: {(float)(i + 1) / _framesCount * 100:F0}%");
        }

        if (_saveSpriteSheet && _frameBytes.Count > 0)
        {
            CreateSpriteSheet(folderPath,actualFrames, actualColumns);
        }

        Debug.Log("<color=green>Процесс завершен!</color>");
#if UNITY_EDITOR
        UnityEditor.AssetDatabase.Refresh();
#endif
    }

    byte[] TakeSnapshot(int frameIndex, string path)
    {
        RenderTexture rt = new RenderTexture(_resolution, _resolution, 24);
        _targetCamera.targetTexture = rt;
        Texture2D screenShot = new Texture2D(_resolution, _resolution, TextureFormat.ARGB32, false);

        _targetCamera.Render();
        RenderTexture.active = rt;
        screenShot.ReadPixels(new Rect(0, 0, _resolution, _resolution), 0, 0);

        byte[] bytes = screenShot.EncodeToPNG();

        if (_saveIndividualFrames)
        {
            string filename = Path.Combine(path, $"{_nameFrames}_{frameIndex:D3}.png");
            File.WriteAllBytes(filename, bytes);
        }

        _targetCamera.targetTexture = null;
        RenderTexture.active = null;
        Destroy(rt);
        Destroy(screenShot);

        return bytes;
    }

    void CreateSpriteSheet(string path, int count, int cols)
    {

        int rows = Mathf.CeilToInt((float)count / cols);
        Texture2D sheet = new Texture2D(_resolution * cols, _resolution * rows, TextureFormat.ARGB32, false);

        Color[] clearPixels = new Color[sheet.width * sheet.height];
        for (int i = 0; i < clearPixels.Length; i++) clearPixels[i] = Color.clear;
        sheet.SetPixels(clearPixels);

        for (int i = 0; i < _frameBytes.Count; i++)
        {
            Texture2D frame = new Texture2D(_resolution, _resolution, TextureFormat.ARGB32, false);
            frame.LoadImage(_frameBytes[i]);

            int col = i % cols;
            int row = (rows - 1) - (i / cols);

            sheet.SetPixels(col * _resolution, row * _resolution, _resolution, _resolution, frame.GetPixels());
            Destroy(frame);
        }

        sheet.Apply();
        File.WriteAllBytes(Path.Combine(path, $"{_spriteSheetName}.png"), sheet.EncodeToPNG());
    }
}