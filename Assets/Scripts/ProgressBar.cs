using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProgressBar : MonoBehaviour
{
    [field:SerializeField]
    public float MaxValue { get; private set; }

    [field: SerializeField]
    public float Value { get; private set; }

    [field: SerializeField]
    RectTransform _topBar;
  
    public void Change(float amount)
    {
        Value = Mathf.Clamp(amount, 0, MaxValue);
        //Value = Mathf.Clamp(Value + amount, 0, MaxValue);
        SetWidth(Value);
    }

    // Start is called before the first frame update
    void Start()
    {
        Change(0);
    }

    void SetWidth(float width)
    {
        _topBar.sizeDelta = new Vector2(width, _topBar.rect.height);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            Change(20);
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            Change(-20);
        }

    }
}
