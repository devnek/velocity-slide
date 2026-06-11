using UnityEngine;
using UnityEngine.UI;

public class Score : MonoBehaviour {
	public Transform player;
	public Text scoreText;

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
		float score = player.position.z + 45;
		scoreText.text = score.ToString ("0");
	}
}
