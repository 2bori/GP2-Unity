using UnityEngine;

namespace WeaponClicker
{
    public enum EnhanceOutcome
    {
        NotEnoughGold,
        Success,
        FailedReset,
        FailedProtected
    }

    public class WeaponGameLogic
    {
        public GameStateData Data { get; private set; }

        public WeaponGameLogic(GameStateData data)
        {
            Data = data;
        }

        public void Reset()
        {
            Data = new GameStateData();
        }

        public EnhanceOutcome TryUpgradeWeapon()
        {
            int cost = Data.GetUpgradeCost();
            if (Data.gold < cost)
            {
                Data.lastMessage = $"<color=red>골드가 부족합니다! (필요: {cost}G)</color>";
                return EnhanceOutcome.NotEnoughGold;
            }

            Data.gold -= cost;
            float rate = Data.GetSuccessRate();

            if (Random.value <= rate)
            {
                Data.weaponLevel++;
                Data.lastMessage = $"<color=green>강화 성공! (+{Data.weaponLevel}강)</color>";
                return EnhanceOutcome.Success;
            }
            else
            {
                if (Data.shieldCount > 0)
                {
                    Data.shieldCount--;
                    Data.lastMessage = "<color=yellow>강화 실패! 파괴 방지권으로 등급이 유지되었습니다.</color>";
                    return EnhanceOutcome.FailedProtected;
                }
                else
                {
                    Data.weaponLevel = 0;
                    Data.lastMessage = "<color=red>강화 실패... 무기가 초기화(+0)되었습니다.</color>";
                    return EnhanceOutcome.FailedReset;
                }
            }
        }

        public bool TrySellWeapon(out bool reachedTarget)
        {
            reachedTarget = false;
            if (Data.weaponLevel == 0)
            {
                Data.lastMessage = "0강 무기는 판매할 수 없습니다. 먼저 강화하세요!";
                return false;
            }

            int price = Data.GetSellPrice();
            Data.gold += price;
            Data.lastMessage = $"<color=cyan>+{Data.weaponLevel}강 무기를 {price}G에 판매했습니다!</color>";
            Data.weaponLevel = 0;

            if (Data.gold >= Data.targetGold)
            {
                reachedTarget = true;
            }
            return true;
        }

        public void BuyLuckCharm()
        {
            if (Data.gold < Data.charmCost)
            {
                Data.lastMessage = "<color=red>골드가 부족합니다!</color>";
                return;
            }

            Data.gold -= Data.charmCost;
            Data.bonusSuccessRate += 0.05f;
            Data.charmCost = Mathf.RoundToInt(Data.charmCost * 1.5f);
            Data.lastMessage = "<color=green>행운의 부적 구매! 강화 확률 +5%</color>";
        }

        public void BuyShield()
        {
            if (Data.gold < Data.shieldCost)
            {
                Data.lastMessage = "<color=red>골드가 부족합니다!</color>";
                return;
            }

            Data.gold -= Data.shieldCost;
            Data.shieldCount++;
            Data.lastMessage = "<color=green>파괴 방지권 구매 완료!</color>";
        }
    }
}
