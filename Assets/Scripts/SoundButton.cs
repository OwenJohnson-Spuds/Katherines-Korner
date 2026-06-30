using UnityEngine;
using UnityEngine.UI;

//this script is on the mute button
public class SoundButton : MonoBehaviour
{
    [SerializeField] private Sprite highsound;
    [SerializeField] private Sprite lowSound;
    [SerializeField] private Sprite mute;
    
    private Image _image;

    private Music _music;
    
    void Start()
    {
        _music = FindFirstObjectByType<Music>();
        _image = GetComponent<Image>();
    }
    
    void Update()
    {
        CheckSprite();
    }

    void CheckSprite()
    {
        if (_music._isMuted)
        {
            _image.sprite = mute;
        }
        else
        {
            _image.sprite = highsound;
        }
    }
}
