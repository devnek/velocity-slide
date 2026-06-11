using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour {
	public Rigidbody rb;
	public float forwardForce = 2000f;
	public float turningSensitivity = 500f;

	// Use this for initialization
	void Start () {
		
	}
	

	// Update is called once per frame
	//void Update(){
		
	//}

	// 
	void FixedUpdate () {
		rb.AddForce (0, 0, forwardForce * Time.deltaTime);
		if (Input.GetKey ("d")) 
		{
			rb.AddForce (turningSensitivity * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
		}
		if (Input.GetKey ("a")) 
		{
			rb.AddForce (-turningSensitivity * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
		}
		if (rb.position.y < -1f) 
		{
			GameManager g = FindObjectOfType<GameManager>();
			g.EndGame ();
			Debug.Log (rb.position.y);
		}
	}
}
