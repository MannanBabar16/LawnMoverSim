using System;
using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class MowingController : MonoBehaviour
{
   public FixedJoystick _joystick;
   public float movSpeed,
                rotSpeed;
                   

   private void Update()
   {
      Movement();
      Rotation();
   }


   void Movement()
   {
      Vector3 moveDirection = new Vector3(0,0,_joystick.Direction.y);
      transform.Translate(moveDirection * (movSpeed * Time.deltaTime));
   }

   void Rotation()
   {
      Vector3 rotDirection = new Vector3(0,_joystick.Direction.x,0);
      transform.Rotate(rotDirection *  (rotSpeed * Time.deltaTime));
   }
}
