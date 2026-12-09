using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
  [SerializeField]private float speed =10f;
  private void Update() {
      float x=Input.GetAxis("Horizontal");
      float z=Input.GetAxis("Vertical");
      Vector3 movement=new Vector3(x,0,z);
      transform.position+=movement*speed*Time.deltaTime;
  }
}
