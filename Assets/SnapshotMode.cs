using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using UnityEngine.UI;
using Newtonsoft.Json;

public class Prediction
{
    public float x;
    public float y;
    public float width;
    public float height;
    public float confidence;
    [JsonProperty("class")]
    public string classification; // Mapping JSON "class" to C# "classification"
    public int class_id;
    public string detection_id;
}

public class JsonResponse
{
    public float time;
    public ImageData image;
    public List<Prediction> predictions;

    public class ImageData
    {
        public int width;
        public int height;
    }
}

public class SnapshotMode : MonoBehaviour
{
    public string apiUrl = "https://farmlensfunction.azurewebsites.net/api/testclassifystrawberryimageroboflowmodel";
    public string jsonUrl = "https://farmlensfunction.azurewebsites.net/api/testclassifystrawberryimageroboflowjson";
    public TextMeshPro logText;
    public Image defaultImage;
    public Image snapshotImage;
    public float captureDelay = 3.0f;

    private UnityEngine.Windows.WebCam.PhotoCapture photoCaptureObject = null;
    private Resolution cameraResolution;

    void Start()
    {
        cameraResolution = UnityEngine.Windows.WebCam.PhotoCapture.SupportedResolutions.OrderByDescending(res => res.width * res.height).First();
        Debug.Log("Camera resolution selected: " + cameraResolution.width + "x" + cameraResolution.height);

        defaultImage = GameObject.Find("Default-image").GetComponent<Image>();
        snapshotImage = GameObject.Find("Snapshot-image").GetComponent<Image>();
        snapshotImage.gameObject.SetActive(false);

        // Correctly initialize logText by finding the GameObject and getting the component
        logText = GameObject.Find("Json-text").GetComponent<TextMeshPro>();
        if (logText != null)
        {
            logText.text = "";
            logText.gameObject.SetActive(false);  // Make sure it's active to see the text
        }
        else
        {
            Debug.LogError("Failed to find TextMeshProUGUI component on 'Json-text'. Make sure the GameObject and component exist and are active.");
        }
    }

    public void OnButtonClick()
    {
        defaultImage.gameObject.SetActive(false);
        snapshotImage.gameObject.SetActive(true);
        GameObject.Find("Farmlens-canvas").GetComponent<CanvasGroup>().alpha = 0;

        Debug.Log("Button clicked. Starting capture process...");
        StartCoroutine(DelayedCaptureAndSend());
    }

    private IEnumerator DelayedCaptureAndSend()
    {
        Debug.Log("Delay before starting capture: " + captureDelay + " seconds.");
        yield return new WaitForSeconds(captureDelay);
        StartPhotoCapture();
    }

    private void StartPhotoCapture()
    {
        Debug.Log("Creating PhotoCapture object...");
        UnityEngine.Windows.WebCam.PhotoCapture.CreateAsync(false, OnPhotoCaptureCreated);
    }

    private void OnPhotoCaptureCreated(UnityEngine.Windows.WebCam.PhotoCapture captureObject)
    {
        if (captureObject == null)
        {
            Debug.LogError("Failed to create PhotoCapture object.");
            UpdateText("Failed to create PhotoCapture object.");
            return;
        }

        photoCaptureObject = captureObject;
        UnityEngine.Windows.WebCam.CameraParameters cameraParameters = new UnityEngine.Windows.WebCam.CameraParameters
        {
            hologramOpacity = 0.0f,
            cameraResolutionWidth = cameraResolution.width,
            cameraResolutionHeight = cameraResolution.height,
            pixelFormat = UnityEngine.Windows.WebCam.CapturePixelFormat.BGRA32
        };

        Debug.Log("Starting photo mode...");
        photoCaptureObject.StartPhotoModeAsync(cameraParameters, OnPhotoModeStarted);
    }

    private void OnPhotoModeStarted(UnityEngine.Windows.WebCam.PhotoCapture.PhotoCaptureResult result)
    {
        if (result.success)
        {
            Debug.Log("Photo mode started successfully.");
            photoCaptureObject.TakePhotoAsync(OnCapturedPhotoToMemory);
        }
        else
        {
            Debug.LogError("Failed to start photo mode: " + result.hResult);
            UpdateText("Failed to start photo mode.");
        }
    }

    private void OnCapturedPhotoToMemory(UnityEngine.Windows.WebCam.PhotoCapture.PhotoCaptureResult result, UnityEngine.Windows.WebCam.PhotoCaptureFrame photoCaptureFrame)
    {
        if (result.success)
        {
            Debug.Log("Photo captured to memory.");
            Texture2D texture = new Texture2D(cameraResolution.width, cameraResolution.height, TextureFormat.BGRA32, false);
            photoCaptureFrame.UploadImageDataToTexture(texture);

            // Resize the texture to 600x600
            Texture2D resizedTexture = ResizeTexture(texture, 640, 640);
            byte[] imageData = resizedTexture.EncodeToPNG();

            StartCoroutine(SendImageDataToServer(imageData));
            StartCoroutine(SendImageJsonDataToServer(imageData)); // Sending to the JSON API
        }
        else
        {
            Debug.LogError("Failed to capture photo: " + result.hResult);
            UpdateText("Failed to capture photo.");
        }
    }

    private Texture2D ResizeTexture(Texture2D originalTexture, int width, int height)
    {
        RenderTexture rt = new RenderTexture(width, height, 24);
        RenderTexture.active = rt;
        Graphics.Blit(originalTexture, rt);
        Texture2D resizedTexture = new Texture2D(width, height);
        resizedTexture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        resizedTexture.Apply();
        RenderTexture.active = null; // Can be omitted
        rt.Release();

        return resizedTexture;
    }

    public void StopSnapshotMode()
    {
        logText.gameObject.SetActive(false);
        photoCaptureObject.StopPhotoModeAsync(OnStoppedPhotoMode);
    }

    private void OnStoppedPhotoMode(UnityEngine.Windows.WebCam.PhotoCapture.PhotoCaptureResult result)
    {
        if (result.success)
        {
            Debug.Log("Photo mode stopped successfully.");
        }
        else
        {
            Debug.LogError("Failed to stop photo mode: " + result.hResult);
        }

        photoCaptureObject.Dispose();
        photoCaptureObject = null;
        Debug.Log("PhotoCapture object disposed.");
        defaultImage.gameObject.SetActive(true);
        snapshotImage.gameObject.SetActive(false);
    }

    private IEnumerator SendImageDataToServer(byte[] imageData)
    {
        Debug.Log("Sending image data to server...");
        UnityWebRequest www = UnityWebRequest.Put(apiUrl, imageData);
        www.method = "POST";
        www.SetRequestHeader("Content-Type", "image/png");

        // Set the Authorization header with your token
        www.SetRequestHeader("Authorization", "CSUMBFarmlens2024");

        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.LogError("API Error: " + www.error);
            UpdateText("API Error: " + www.error);
        }
        else
        {
            Debug.Log("Image sent successfully, processing response...");
            ProcessServerResponse(www.downloadHandler.data);
        }
    }

    private IEnumerator SendImageJsonDataToServer(byte[] imageData)
    {
        Debug.Log("Sending image data to JSON API...");
        UnityWebRequest www = UnityWebRequest.Put(jsonUrl, imageData);
        www.method = "POST";
        www.SetRequestHeader("Content-Type", "application/json");
        
        // Set the Authorization header with your token
        www.SetRequestHeader("Authorization", "CSUMBFarmlens2024");

        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.LogError("JSON API Error: " + www.error);
            UpdateText("JSON API Error: " + www.error);
        }
        else
        {
            Debug.Log("JSON response received, processing...");
            ProcessJsonResponse(www.downloadHandler.text);
        }
    }

    private void ProcessServerResponse(byte[] imageData)
    {
        if (imageData.Length == 0)
        {
            Debug.LogError("Received empty image data from server.");
            UpdateText("Received empty image data from server.");
            return;
        }

        // Assuming imageData contains JPEG data
        Debug.Log($"Received image data size: {imageData.Length} bytes - Expected JPEG format");

        Texture2D texture = new Texture2D(2, 2);  // Initial size doesn't matter; it will be replaced.
        if (texture.LoadImage(imageData))  // LoadImage automatically resizes the texture based on the image data.
        {
            Debug.Log("Image data loaded successfully.");
            texture.Apply();  // Apply any changes to the texture.

            Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
            if (snapshotImage != null)
            {
                snapshotImage.sprite = sprite;
            }
        }
        else
        {
            Debug.LogError("Failed to load image from server.");
        }

        GameObject.Find("Farmlens-canvas").GetComponent<CanvasGroup>().alpha = 1;
    }

    private void ProcessJsonResponse(string jsonResponse)
    {
        JsonResponse response = JsonConvert.DeserializeObject<JsonResponse>(jsonResponse);
        int ripeCount = 0;
        int unripeCount = 0;

        foreach (Prediction prediction in response.predictions)
        {
            if (prediction.classification == "ripe")
            {
                ripeCount++;
            }
            else if (prediction.classification == "unripe")
            {
                unripeCount++;
            }
        }

        int totalStrawberries = ripeCount + unripeCount;
        Debug.Log(jsonResponse);
        Debug.Log("Total Strawberries: " + totalStrawberries);
        Debug.Log("Ripe Strawberries: " + ripeCount);
        Debug.Log("Unripe Strawberries: " + unripeCount);

        UpdateText($"Total Strawberries: {totalStrawberries}\nRipe: {ripeCount}\nUnripe: {unripeCount}");
    }

    private void UpdateText(string message)
    {
        if (logText != null)
        {
            Debug.Log("Updating text to: " + message);  // Debug to ensure this method is called
            logText.text = message;
            logText.gameObject.SetActive(true);
        }
        else
        {
            Debug.LogError("logText is not assigned!");
        }
    }
}
