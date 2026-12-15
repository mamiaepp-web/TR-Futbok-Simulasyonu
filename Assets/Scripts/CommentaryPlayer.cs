using UnityEngine;
namespace TRFutbok {
 public class CommentaryPlayer : MonoBehaviour {
  public static CommentaryPlayer Instance {get; private set;}
  public AudioClip[] goalClips, saveClips;
  AudioSource source;
  void Awake(){ Instance=this; source=gameObject.AddComponent<AudioSource>(); source.playOnAwake=false; }
  public static void PlayGoal(){ if(Instance) Instance.PlayRandom(Instance.goalClips); }
  public static void PlaySave(){ if(Instance) Instance.PlayRandom(Instance.saveClips); }
  void PlayRandom(AudioClip[] clips){ if(clips!=null && clips.Length>0) source.PlayOneShot(clips[Random.Range(0,clips.Length)]); }
 }
}