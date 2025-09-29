using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class ImagePicker : MonoBehaviour
{
    public event Action OnImageLoaded;

    public Texture2D PuzzleTexture { get; private set; }

    public void OpenFilePicker()
    {
#if UNITY_EDITOR
        string path = EditorUtility.OpenFilePanel("Select image", "", "png,jpg,jpeg");
        if (!string.IsNullOrEmpty(path))
            StartCoroutine(LoadImageCoroutine(path));

#elif UNITY_STANDALONE_WIN || UNITY_STANDALONE_OSX || UNITY_STANDALONE_LINUX
        string[] paths = SFB.StandaloneFileBrowser.OpenFilePanel("Select image", "", new[] { new SFB.ExtensionFilter("Image Files", "png", "jpg", "jpeg") }, false);
        if (paths.Length > 0 && !string.IsNullOrEmpty(paths[0]))
            StartCoroutine(LoadImageCoroutine(paths[0]));
#endif
    }

    public void LoadFromPath(string path)
    {
        if (string.IsNullOrEmpty(path)) return;
        StartCoroutine(LoadImageCoroutine(path));
    }

    private IEnumerator LoadImageCoroutine(string path)
    {
        Uri uri;
        try { uri = new Uri(path); }
        catch { uri = new Uri("file://" + path); }

        string url = uri.IsFile ? uri.AbsoluteUri : path;

        using (UnityWebRequest uwr = UnityWebRequestTexture.GetTexture(url))
        {
            uwr.timeout = 30;
            yield return uwr.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
            if (uwr.result != UnityWebRequest.Result.Success) yield break;
#else
            if (uwr.isHttpError || uwr.isNetworkError) yield break;
#endif
            Texture2D texture = DownloadHandlerTexture.GetContent(uwr);
            if (texture == null) yield break;

            PuzzleTexture = texture;
            OnImageLoaded?.Invoke();
        }
    }
}