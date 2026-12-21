using UnityEngine;

public class StartButton : MonoBehaviour
{


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnClick()
    {
        if (SFXManager.Instance != null)
            SFXManager.Instance?.PlaySFX(SFXType.Button);

        FadeManager.Instance.LoadSceneWithFade("Prologue");
    }
}
