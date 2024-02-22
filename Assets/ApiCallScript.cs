using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public class ApiCallAndLoggingScript : MonoBehaviour
{
    // The URL of the API to call
    public string apiUrl = "https://hololens/diagnostics.com";

    private string logDirectoryPath;
    private string logFilePath;

    private void Start()
    {
        // Set up the directory path where the logs will be stored
        logDirectoryPath = Path.Combine(Application.persistentDataPath, "farmlens/button_diagnostics_logs");

        // Ensure the directory exists
        Directory.CreateDirectory(logDirectoryPath);

        // Define the log file path
        logFilePath = Path.Combine(logDirectoryPath, "log.txt");

        // Log the start of the application
        Log("Farmlens: Application started ");
    }

    public void OnButtonClick()
    {
        StartCoroutine(CallApi());
    }

    IEnumerator CallApi()
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(apiUrl))
        {
            // Request and wait for the desired page.
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.ConnectionError || webRequest.result == UnityWebRequest.Result.ProtocolError)
            {
                // Log the error
                Log("API call Error: " + webRequest.error);
            }
            else
            {
                // Log the response
                Log("API call Received: " + webRequest.downloadHandler.text);
            }
        }
    }

    // Method to log messages to a file
    private void Log(string message)
    {
        // Prepend the message with a timestamp
        string logMessage = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + ": " + message + "\n";

        // Append the log message to the log file
        File.AppendAllText(logFilePath, logMessage);

        // Also log to the Unity console if in the editor
        Debug.Log(logMessage);
    }
}
