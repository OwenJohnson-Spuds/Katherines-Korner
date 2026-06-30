using UnityEngine;

//this script is on an empty game object, and is used by the skip, replay, and mute button
public class Music : MonoBehaviour
{
    [SerializeField] private AudioClip[] songs;
    private AudioSource _audioSource;
    private int _musicIndex;
    public bool _isMuted = false;
    
    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
        _musicIndex = Random.Range(0, songs.Length-1);
        Play();
    }

    void Update()
    {
        CheckMute();
    }

    void Play()
    {
        _audioSource.PlayOneShot(songs[_musicIndex]);
    }
    
    void CheckMute()
    {
        _audioSource.mute = _isMuted;
    }
    
    public void Mute()
    {
        _isMuted = !_isMuted;
    }
    
    public void Skip()
    {
        int nextIndex;
        
        if (_musicIndex <  songs.Length - 1)
        {
            nextIndex = _musicIndex + 1;
        }
        else
        {
            nextIndex = 0;
        }

        _audioSource.Stop();
        _musicIndex = nextIndex;
        _audioSource.PlayOneShot(songs[_musicIndex]);
    }

    public void Replay()
    {
        if (_musicIndex > 0)
        {
            _audioSource.Stop();
            _musicIndex -= 1;
            _audioSource.PlayOneShot(songs[_musicIndex]);
        }
    }
    
}
