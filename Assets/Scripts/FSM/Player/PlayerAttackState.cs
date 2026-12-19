using UnityEngine;

namespace FSM.PlayerStates
{
    public class PlayerAttackState : PlayerActionStateBase
    {   
        public PlayerAttackState(Player owner, StateMachine<Player> stateMachine) : base(owner, stateMachine)
        {
        }
    
        public override void OnEnter()
        {
            owner.ExecuteAttack();
        }

        public override void OnUpdate()
        {
            CheckTransitions();

            //추가 공격이 없어서 공격이 종료됐다면 공격 데이터 초기화
            if (CheckTransitions() && stateMachine.CurrentState is PlayerNoneState)
                owner.ExecuteAttackEnd();
        }

        public override void OnFixedUpdate()
        {
            owner.PlayerAttackMove();
            owner.PlayerAttackHitCheck();
        }

        public override void OnExit()
        {
        }
    }
}