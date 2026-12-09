using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class CaptchaChecker : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private CaptchaGenerator generator;
    [SerializeField] private InputAction submit;
    public UnityEvent OnCorrectAnswer;

    private void Awake()
    {
        submit.Enable();
        submit.performed += ctx => CheckAnswer();
    }
   
    public void CheckAnswer()
    {
        if (inputField.text == generator.CurrentAnswer) OnCorrectAnswer?.Invoke();
    }
}
