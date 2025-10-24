
using System.IO;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class RequestViewController : MonoBehaviour
{
	private readonly CancellationTokenSource _cts = new();
	[SerializeField]
	private int _timeoutSeconds = 10;

	[SerializeField]
    private TMP_Text _response;

    [SerializeField]
    private Button _requestButton;

	private UnityWebRequest _unityWebRequest;

	private void Awake()
	{
		_requestButton.onClick.AddListener(SendRequest);
	}

	private async void SendRequest()
	{
		_requestButton.interactable = false;
		TryCancel();
		
		var filePath = Path.Combine(Application.streamingAssetsPath, "request.txt");

#if !UNITY_EDITOR && UNITY_WEBGL
		_unityWebRequest = UnityWebRequest.Get(filePath);
		await _unityWebRequest.SendWebRequest().WithCancellation(_cts.Token);
		if(_unityWebRequest.result != UnityWebRequest.Result.Success)
		{
			_response.text = $"Error: {_unityWebRequest.error}";
			return;
		}
		var url = "https://corsproxy.io/?" + _unityWebRequest.downloadHandler.text;
#else
		var url = File.ReadAllText(filePath);
#endif

		_unityWebRequest = UnityWebRequest.Get(url);

		_unityWebRequest.timeout = _timeoutSeconds;

		await _unityWebRequest.SendWebRequest().WithCancellation(_cts.Token);

		if(_unityWebRequest.result == UnityWebRequest.Result.Success)
		{
			_response.text = _unityWebRequest.downloadHandler.text;
		}
		else
		{
			_response.text = $"Error: {_unityWebRequest.error}";
		}

		_requestButton.interactable = true;
	}

	private void TryCancel()
	{
		if(_unityWebRequest != null && !_unityWebRequest.isDone)
		{
			_unityWebRequest.Abort();
			_cts.Cancel();
		}
	}

	private void OnDestroy()
	{
		_requestButton.onClick.RemoveAllListeners();
		TryCancel();

		_cts.Dispose();
		_unityWebRequest?.Dispose();
	}
}
