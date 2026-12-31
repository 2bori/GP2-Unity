using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

namespace WeaponClicker
{
    public class GameBootstrap : MonoBehaviour
    {
        public static GameBootstrap Instance { get; private set; }

        [Header("Initial Balance Settings")]
        public GameStateData initialSettings = new GameStateData();

        public WeaponGameLogic Logic { get; private set; }
        private BuiltInInputHandler inputHandler;
        private WeaponVisualAnimator weaponAnimator;

        private TMP_Text statusText;
        private TMP_Text logText;
        private bool pendingLeftClick;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoBootstrap()
        {
            if (Instance == null)
            {
                GameObject go = new GameObject("[GameBootstrap]");
                Instance = go.AddComponent<GameBootstrap>();
                DontDestroyOnLoad(go);
            }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            Logic = new WeaponGameLogic(initialSettings);
            inputHandler = new BuiltInInputHandler();
            weaponAnimator = new WeaponVisualAnimator();

            inputHandler.OnLeftClick += () => pendingLeftClick = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void Update()
        {
            if (SceneManager.GetActiveScene().name == "02_Game")
            {
                weaponAnimator?.Tick(Time.deltaTime, Logic.Data.weaponLevel);
            }

            if (!pendingLeftClick) return;
            pendingLeftClick = false;

            if (SceneManager.GetActiveScene().name != "02_Game") return;

            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            EnhanceOutcome outcome = Logic.TryUpgradeWeapon();
            if (outcome == EnhanceOutcome.Success)
                weaponAnimator.PlayEnhanceMotion(1, Logic.Data.weaponLevel);
            else if (outcome == EnhanceOutcome.FailedReset)
                weaponAnimator.PlayEnhanceMotion(-1, Logic.Data.weaponLevel);
            else if (outcome == EnhanceOutcome.FailedProtected)
                weaponAnimator.PlayEnhanceMotion(2, Logic.Data.weaponLevel);

            RefreshUI();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                inputHandler?.Dispose();
                SceneManager.sceneLoaded -= OnSceneLoaded;
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            pendingLeftClick = false;
            BindSceneUI();
            RefreshUI();
        }

        private void BindSceneUI()
        {
            statusText = GameObject.Find("StatusText")?.GetComponent<TMP_Text>();
            logText = GameObject.Find("LogText")?.GetComponent<TMP_Text>();

            // 무기 비주얼 오브젝트 바인딩 (02_Game 씬)
            RectTransform weaponRoot = GameObject.Find("WeaponVisualRoot")?.GetComponent<RectTransform>();
            Image bladeImg = GameObject.Find("WeaponBlade")?.GetComponent<Image>();
            Image glowImg = GameObject.Find("WeaponGlow")?.GetComponent<Image>();
            TMP_Text badgeText = GameObject.Find("WeaponLevelBadge")?.GetComponent<TMP_Text>();

            weaponAnimator.Bind(weaponRoot, bladeImg, glowImg, badgeText);
            weaponAnimator.UpdateWeaponAppearance(Logic.Data.weaponLevel);

            BindButton("Btn_Start", () => SceneManager.LoadScene("02_Game"));
            BindButton("Btn_Sell", OnSellClicked);
            BindButton("Btn_ToShop", () => SceneManager.LoadScene("03_Shop"));
            BindButton("Btn_BuyCharm", () => { Logic.BuyLuckCharm(); RefreshUI(); });
            BindButton("Btn_BuyShield", () => { Logic.BuyShield(); RefreshUI(); });
            BindButton("Btn_BackToGame", () => SceneManager.LoadScene("02_Game"));
            BindButton("Btn_Restart", () => { Logic.Reset(); SceneManager.LoadScene("01_Title"); });
        }

        private void BindButton(string objName, UnityEngine.Events.UnityAction action)
        {
            GameObject btnObj = GameObject.Find(objName);
            if (btnObj != null && btnObj.TryGetComponent<Button>(out var btn))
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(action);
            }
        }

        private void OnSellClicked()
        {
            if (Logic.TrySellWeapon(out bool reachedTarget))
            {
                weaponAnimator.UpdateWeaponAppearance(Logic.Data.weaponLevel);
                if (reachedTarget)
                {
                    SceneManager.LoadScene("04_Result");
                    return;
                }
            }
            RefreshUI();
        }

        private void RefreshUI()
        {
            var data = Logic.Data;
            string scene = SceneManager.GetActiveScene().name;

            if (statusText != null)
            {
                if (scene == "02_Game")
                {
                    statusText.text = $"보유 골드: {data.gold}G / 목표: {data.targetGold}G\n" +
                                      $"현재 무기: +{data.weaponLevel}강 (판매가: {data.GetSellPrice()}G)\n" +
                                      $"강화 비용: {data.GetUpgradeCost()}G | 성공 확률: {data.GetSuccessRate() * 100f:F1}%\n" +
                                      $"보유 파괴방지권: {data.shieldCount}개";
                }
                else if (scene == "03_Shop")
                {
                    statusText.text = $"보유 골드: {data.gold}G\n" +
                                      $"추가 성공 확률: +{data.bonusSuccessRate * 100f:F0}% (행운 부적: {data.charmCost}G)\n" +
                                      $"보유 파괴방지권: {data.shieldCount}개 (방지권: {data.shieldCost}G)";
                }
                else if (scene == "04_Result")
                {
                    statusText.text = $"축하합니다! 목표 금액 달성!\n최종 보유 골드: {data.gold}G";
                }
            }

            if (logText != null)
            {
                logText.text = data.lastMessage;
            }
        }
    }
}
