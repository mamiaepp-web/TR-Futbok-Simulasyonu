using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace TRFutbok {
 public class FutbokGameManager : MonoBehaviour {
  public static FutbokGameManager Instance {get; private set;}
  public TMP_Text scoreText, shotsText, statusText, moneyText, careerText;
  public Button retryButton;
  public TMP_Text retryLabel;
  public BallShooter shooter;
  public Goalkeeper keeper;
  const int ShotsPerMatch=5;
  int goals, shots, careerGoals, matches, money;
  bool resolved, matchFinished;
  public bool CanShoot => !resolved && !matchFinished;
  void Awake(){
   Instance=this;
   careerGoals=PlayerPrefs.GetInt("career_goals",0);
   matches=PlayerPrefs.GetInt("career_matches",0);
   money=PlayerPrefs.GetInt("career_money",0);
   if(retryButton)retryButton.onClick.AddListener(HandleButton);
   UpdateUI(); SetStatus("ŞUTUNU HAZIRLA");
  }
  public void ResolveShot(bool goal){
   if(resolved || matchFinished)return;
   resolved=true; shots++;
   if(goal){goals++;careerGoals++;money+=250;SetStatus("GOOOL! +250 TL");CommentaryPlayer.PlayGoal();}
   else{SetStatus("KALECİ ÇIKARDI!");CommentaryPlayer.PlaySave();}
   if(shots>=ShotsPerMatch){
    matchFinished=true; matches++;
    PlayerPrefs.SetInt("career_goals",careerGoals);
    PlayerPrefs.SetInt("career_matches",matches);
    PlayerPrefs.SetInt("career_money",money);
    PlayerPrefs.Save();
    SetStatus($"MAÇ BİTTİ  |  {goals} / {ShotsPerMatch} GOL");
    if(retryButton)retryButton.gameObject.SetActive(true);
    if(retryLabel)retryLabel.text="SONRAKİ MAÇ";
   } else {
    if(retryButton)retryButton.gameObject.SetActive(true);
    if(retryLabel)retryLabel.text="SONRAKİ ŞUT";
   }
   UpdateUI();
  }
  void HandleButton(){if(matchFinished)NextMatch();else ResetAttempt();}
  public void ResetAttempt(){
   if(matchFinished)return;
   resolved=false;if(retryButton)retryButton.gameObject.SetActive(false);
   if(shooter)shooter.ResetBall();if(keeper)keeper.ResetKeeper();
   SetStatus("ŞUTUNU HAZIRLA");UpdateUI();
  }
  void NextMatch(){
   goals=0;shots=0;resolved=false;matchFinished=false;
   if(retryButton)retryButton.gameObject.SetActive(false);
   if(retryLabel)retryLabel.text="SONRAKİ ŞUT";
   if(shooter)shooter.ResetBall();if(keeper)keeper.ResetKeeper();
   SetStatus("YENİ MAÇ BAŞLADI");UpdateUI();
  }
  void UpdateUI(){
   if(scoreText)scoreText.text=goals.ToString();
   if(shotsText)shotsText.text=$"ŞUT {Mathf.Min(shots+1,ShotsPerMatch)} / {ShotsPerMatch}";
   if(moneyText)moneyText.text=$"{money:N0} TL";
   if(careerText)careerText.text=$"KARİYER  •  {matches} MAÇ  •  {careerGoals} GOL";
  }
  void SetStatus(string s){if(statusText)statusText.text=s;}
 }
}