using System;
using TMPro;
using UnityEngine;

public class TimerViewController : MonoBehaviour
{
	[SerializeField]
	private TMP_Text _timer;

	private void OnEnable()
	{
		UpdateTimer();
	}

	private void Update()
	{
		UpdateTimer();
	}

	private void UpdateTimer()
	{
		_timer.text = Time.time.ToString("F3", System.Globalization.CultureInfo.InvariantCulture);
	}
}
