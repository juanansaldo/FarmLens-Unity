using System;
using System.IO;
using System.Linq;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using UnityEngine.Windows.WebCam;
using UnityEngine.Video;

public class VideoInference : MonoBehaviour
{
    private VideoCapture videoCapture = null;
    private bool isRecording = false;
    private string outputPath;
    private string videoPath;
    public string farmlensUrl = "http://fl-env.eba-ph6fp6gd.us-west-1.elasticbeanstalk.com";
    public VideoPlayer videoPlayer;
    public Image defaultImage;
    public GameObject videoScreen;
    public RenderTexture myRenderTexture;
    public float recordingDelay = 3.0f;
    public float waitLength = 80.0f;
    public float recordingLength = 6.0f;

    void Start()
    {
        myRenderTexture = Resources.Load<RenderTexture>("Assets/VideoInference.renderTexture");

        // Check if the Render Texture is loaded
        if (myRenderTexture == null)
        {
            Debug.LogError("Failed to load the Render Texture.");
        }
        else
        {
            Debug.Log("Render Texture loaded successfully.");
        }

        defaultImage = GameObject.Find("Default-image").GetComponent<Image>();
        videoScreen = GameObject.Find("Video-screen");
        videoScreen.SetActive(false);
        videoPlayer = videoScreen.GetComponent<VideoPlayer>() ?? videoScreen.AddComponent<VideoPlayer>();
    }

    public void OnButtonClick()
    {
        defaultImage.gameObject.SetActive(false);
        videoScreen.SetActive(true);
        GameObject.Find("Farmlens-canvas").GetComponent<CanvasGroup>().alpha = 0;
        videoPath = Path.Combine(Application.persistentDataPath, "capture.mp4");
        StartCoroutine(CaptureAndProcessVideo());
    }

    IEnumerator CaptureAndProcessVideo()
    {
        yield return new WaitForSeconds(recordingDelay); // Delay before starting the recording

        VideoCapture.CreateAsync(false, OnVideoCaptureCreated);
        yield return new WaitUntil(() => videoCapture != null && isRecording);

        float startTime = Time.time;
        while (Time.time - startTime < recordingLength)
        {
            yield return new WaitForEndOfFrame();
        }

        StopRecording();
        yield return new WaitUntil(() => !isRecording); // Ensure recording is stopped

        yield return StartCoroutine(UploadVideoToServer(videoPath));
        yield return new WaitForSeconds(waitLength);
        yield return StartCoroutine(DownloadProcessedVideo("output.avi"));
    }

    private void OnVideoCaptureCreated(VideoCapture capture)
    {
        if (capture != null)
        {
            videoCapture = capture;
            var cameraResolution = VideoCapture.SupportedResolutions.OrderByDescending(res => res.width * res.height).First();
            var maxFrameRate = VideoCapture.GetSupportedFrameRatesForResolution(cameraResolution).Max();
            CameraParameters cameraParameters = new CameraParameters
            {
                hologramOpacity = 0.0f,
                cameraResolutionWidth = cameraResolution.width,
                cameraResolutionHeight = cameraResolution.height,
                frameRate = (int)maxFrameRate,
                pixelFormat = CapturePixelFormat.BGRA32
            };

            videoCapture.StartVideoModeAsync(cameraParameters, VideoCapture.AudioState.ApplicationAndMicAudio, OnStartedVideoCaptureMode);
        }
        else
        {
            Debug.LogError("Failed to create video capture!");
        }
    }

    private void OnStartedVideoCaptureMode(VideoCapture.VideoCaptureResult result)
    {
        if (result.success)
        {
            videoCapture.StartRecordingAsync(videoPath, OnStartedRecording);
        }
        else
        {
            Debug.LogError("Unable to start video mode!");
        }
    }

    private void OnStartedRecording(VideoCapture.VideoCaptureResult result)
    {
        if (result.success)
        {
            isRecording = true;
            Debug.Log("Started recording!");
        }
        else
        {
            Debug.LogError("Failed to start recording!");
        }
    }

    private void StopRecording()
    {
        if (videoCapture != null && isRecording)
        {
            videoCapture.StopRecordingAsync(OnStoppedRecording);
        }
    }

    private void OnStoppedRecording(VideoCapture.VideoCaptureResult result)
    {
        if (result.success)
        {
            Debug.Log("Stopped recording!");
            videoCapture.StopVideoModeAsync(OnStoppedVideoMode);
        }
        else
        {
            Debug.LogError("Failed to stop recording!");
        }
    }

    private void OnStoppedVideoMode(VideoCapture.VideoCaptureResult result)
    {
        if (result.success)
        {
            videoCapture.Dispose();
            videoCapture = null;
            isRecording = false;
            Debug.Log("Video mode stopped!");
        }
        else
        {
            Debug.LogError("Failed to stop video mode!");
        }
    }

    IEnumerator UploadVideoToServer(string filePath)
    {
        byte[] fileBytes = File.ReadAllBytes(filePath);
        WWWForm form = new WWWForm();
        form.AddBinaryData("video", fileBytes, Path.GetFileName(filePath), "video/mp4");

        UnityWebRequest www = UnityWebRequest.Post(farmlensUrl + "/upload", form);
        
        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.LogError("Upload failed: " + www.error);
        }
        else
        {
            Debug.Log("Upload complete! Server Response: " + www.downloadHandler.text);
        }
    }

    IEnumerator DownloadProcessedVideo(string fileName)
    {
        UnityWebRequest www = UnityWebRequest.Get(farmlensUrl + "/download/" + fileName);
        
        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.LogError("Download failed: " + www.error);
        }
        else
        {
            Debug.Log("Download complete!");
            SafeFileDelete(videoPath);
            outputPath = Path.Combine(Application.persistentDataPath, fileName);
            File.WriteAllBytes(outputPath, www.downloadHandler.data);

            videoPlayer.source = VideoSource.Url;
            videoPlayer.url = outputPath;
            videoPlayer.Play();
            GameObject.Find("Farmlens-canvas").GetComponent<CanvasGroup>().alpha = 1;
        }
    }

    public void StopTheProcess()
    {
        videoPlayer.Stop();
        videoPlayer.url = "";
        defaultImage.gameObject.SetActive(true);
        videoScreen.gameObject.SetActive(false);
        SafeFileDelete(outputPath);
    }

    private void SafeFileDelete(string filePath)
    {
        if (File.Exists(filePath))
        {
            try
            {
                File.Delete(filePath);
                Debug.Log("File deleted successfully");
            }
            catch (IOException deleteError)
            {
                Debug.LogError($"Failed to delete file: {deleteError.Message}");
            }
        }
    }
}
