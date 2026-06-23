using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using UnityEngine;

public class ManagerAnimation : MonoBehaviour
{
    [SerializeField] private Animator animator;

    public void SetFloat(string name, float value)
    {
         animator.SetFloat(name, value);
    }

    public void SetBool(string name, bool value)
    {
         animator.SetBool(name, value);
    }

    public void SetTrigger(string name)
    {
            animator.SetTrigger(name);
    }   

    public float GetFloat(string name)
    {
         return animator.GetFloat(name);
    }
}
