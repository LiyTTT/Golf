using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LBT_Debug : MonoBehaviour {
   public static bool ShowLBT_Debug = true;
   
   public static void Log(object _msg) {
      Debug.Log(_msg);
   }
}
