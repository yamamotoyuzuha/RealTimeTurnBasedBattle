using System;
using System.Linq;
using Cysharp.Threading.Tasks;

/// <summary>
/// 戦闘中の必殺技を管理
/// </summary>
public class BattleUltimateManager
{
    private readonly TurnManager _turnManager;
    private readonly BattleCharacter _battleCharacter;

    public BattleUltimateManager(TurnManager turnManager, BattleCharacter battleCharacter)
    {
        _turnManager = turnManager;
        _battleCharacter = battleCharacter;
    }
    
    /// <summary>
    /// 必殺技を実行する
    /// </summary>
    /// <param name="ult">実行する必殺技</param>
    /// <param name="baseStatus">必殺技を実行するキャラクターの<c>CharacterBaseStatus</c></param>
    public async UniTask ExecuteUltimate(UltimateBaseData ult, CharacterBaseStatus baseStatus)
    {
        // ターン開始中なら割り込み登録
        if (_turnManager.IsTurnStarting)
        {
            _turnManager.SetInterruptCharacterUlt(async () =>
            {
                _turnManager.SetTimingCalled(true);
                await ExecuteUltimateProcessing(ult, baseStatus);
                if(_turnManager.onNextTurnSetUp != null) await _turnManager.onNextTurnSetUp.Invoke();
                _turnManager.SetTimingCalled(false);
            });
        }
        else // 即発動
        {
            _turnManager.SetTimingCalled(false);
            await ExecuteUltimateProcessing(ult, baseStatus);
            if(_turnManager.onNextTurnSetUp != null) await _turnManager.onNextTurnSetUp.Invoke();
        }
    }

    /// <summary>
    /// 必殺技の実行処理
    /// </summary>
    /// <param name="ult">実行する必殺技</param>
    /// <param name="baseStatus">必殺技を実行するキャラクターの<c>CharacterBaseStatus</c></param>
    private async UniTask ExecuteUltimateProcessing(UltimateBaseData ult, CharacterBaseStatus baseStatus)
    {
        // 発動準備
        _turnManager.TurnCharacterCommandUI(baseStatus.CharaObject, false);
        _turnManager.onChangeTurnCharacter?.Invoke(baseStatus.CharaObject);

        try
        {
            // カットイン演出
            ult?.PlayCutIn();
            
            await UniTask.Delay(TimeSpan.FromSeconds(2)); // TODO：仮演出であり、２秒間待つ
            // 味方と敵の取得
            var ally = _battleCharacter.GetPlayerCharacters().Select(x => x.CombatSystem).ToList();
            var enemies = _battleCharacter.GetEnemyCharacters().Select(x => x.CombatSystem).ToList();
            var context = new UltimateExecutionContext(baseStatus, ally, enemies);
            if (ult != null) await ult.Execute(context);
        }
        finally
        {
            ult?.End();
        }
    }
}
