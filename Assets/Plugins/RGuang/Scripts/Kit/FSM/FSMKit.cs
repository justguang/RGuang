using System;
using System.Collections.Generic;

namespace RGuang.Kit
{
    public interface IState
    {
        /// <summary>
        /// 进入状态条件判断
        /// </summary>
        /// <returns>返回true表示进入状态，返回false表示不进入状态</returns>
        bool Condition();
        /// <summary>
        /// 进入状态【需要进入的条件判断】
        /// </summary>
        void Enter();
        /// <summary>
        /// 重新进入状态【不需要进入的条件判断，区分Enter时数据的刷新】
        /// </summary>
        void ReEnter();
        /// <summary>
        /// 离开状态
        /// </summary>
        void Exit();
        void OnGUI();
        void Update();
        void FixedUpdate();

    }

    /// <summary>
    /// 简易状态机
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class FSM<T>
    {
        /// <summary>
        /// 状态缓存
        /// key：T = 状态ID
        /// value：IState = 状态
        /// </summary>
        private Dictionary<T, IState> m_States = new Dictionary<T, IState>();

        /// <summary>
        /// 状态切换
        /// args1 = 切换前的状态ID
        /// args2 = 切换后的状态ID
        /// </summary>
        private Action<T, T> m_OnStateChanged = (fromState, toState) => { };
        /// <summary>
        /// 记录所有状态
        /// </summary>
        private Stack<T> m_StateRecorder = new Stack<T>();

        /// <summary>
        /// 添加一个状态
        /// </summary>
        /// <param name="id">状态id</param>
        /// <param name="state">状态</param>
        public void AddState(T id, IState state) => m_States.Add(id, state);

        /// <summary>
        /// 添加一个状态
        /// </summary>
        /// <param name="id">状态id</param>
        /// <param name="state">状态</param>
        /// <returns>添加成功返回true，如果id已存在则不添加并返回false</returns>
        public bool TryAddState(T id, IState state) => m_States.TryAdd(id, state);

        /// <summary>
        /// 检测是否存在指定状态
        /// </summary>
        /// <param name="id">指定状态id</param>
        /// <param name="existState">获取到存在的状态</param>
        /// <returns>如果存在返回true，否则返回false</returns>
        public bool HasState(T id, out IState existState)
        {
            if (m_States.TryGetValue(id, out existState))
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 所有状态记录
        /// </summary>
        public T[] StateRecorder => m_StateRecorder.ToArray();
        /// <summary>
        /// 当前状态
        /// </summary>
        public IState CurrentState { get; private set; }
        /// <summary>
        /// 当前状态ID
        /// </summary>
        public T CurrentStateId { get; private set; }
        /// <summary>
        /// 从哪个状态ID切换过来的
        /// </summary>
        public T FromWhereStateId { get; private set; }
        /// <summary>
        /// 上一个状态ID
        /// </summary>
        public T PreviousStateId { get; private set; }
        /// <summary>
        /// 当前状态经过的帧数
        /// </summary>
        public long FrameCountOfCurrentState { get; private set; }
        /// <summary>
        /// 当前状态经过的秒数
        /// </summary>
        public float SecondsOfCurrentState { get; private set; }

        /// <summary>
        /// 启动状态
        /// ps：如果指定的状态ID不存在，则不做任何操作
        /// </summary>
        /// <param name="stateID">状态ID</param>
        public void StartState(T stateID)
        {
            if (m_States.TryGetValue(stateID, out var state))
            {
                m_StateRecorder.Push(stateID);
                PreviousStateId = stateID;
                CurrentState = state;
                CurrentStateId = stateID;
                FrameCountOfCurrentState = 1;
                SecondsOfCurrentState = 0.0f;
                state.Enter();
            }
        }
        /// <summary>
        /// 状态切换到目标状态
        /// ps：如果 不存在的目标状态ID || 当前状态==null || 目标状态的Condition返回false，则不做任何操作
        /// ps：如果 当前状态==目标状态，则调用当前状态的ReEnter方法
        /// </summary>
        /// <param name="targetID">从当前状态要切换的目标状态ID</param>
        public void ChangeState(T targetID)
        {
            if (CurrentState == null) return;

            if (m_States.TryGetValue(targetID, out var state))
            {
                m_StateRecorder.Push(targetID);
                PreviousStateId = CurrentStateId;

                if (targetID.Equals(CurrentStateId))
                {
                    CurrentState.ReEnter();
                    return;
                }

                if (state.Condition())
                {
                    CurrentState.Exit();
                    FromWhereStateId = CurrentStateId;
                    CurrentStateId = targetID;
                    CurrentState = state;
                    m_OnStateChanged?.Invoke(PreviousStateId, CurrentStateId);
                    FrameCountOfCurrentState = 1;
                    SecondsOfCurrentState = 0.0f;
                    CurrentState.Enter();
                }
            }
        }

        /// <summary>
        /// 设置回调：状态变更时回调
        /// </summary>
        /// <param name="onStateChangedCallback"></param>
        public void SetCallbackOnStateChanged(Action<T, T> onStateChangedCallback) => m_OnStateChanged += onStateChangedCallback;

        /// <summary>
        /// 撤销回调：状态变更时回调
        /// </summary>
        /// <param name="onStateChangedCallback"></param>
        public void UnSetCallbackOnStateChanged(Action<T, T> onStateChangedCallback) => m_OnStateChanged -= onStateChangedCallback;


        public void OnGUI()
        {
            CurrentState?.OnGUI();
        }
        public void Update()
        {
            CurrentState?.Update();
            FrameCountOfCurrentState++;
            SecondsOfCurrentState += UnityEngine.Time.deltaTime;
        }

        public void FixedUpdate()
        {
            CurrentState?.FixedUpdate();
        }

        public void Clear()
        {
            CurrentState = null;
            CurrentStateId = default;
            m_States.Clear();
            m_StateRecorder.Clear();
            m_OnStateChanged = (fromState, toState) => { };
        }


    }


    /// <summary>
    /// 抽象状态
    /// </summary>
    /// <typeparam name="TStateId"></typeparam>
    /// <typeparam name="TTarget"></typeparam>
    public abstract class AbstractState<TStateId, TTarget> : IState
    {
        protected FSM<TStateId> m_FSM;
        protected TTarget m_Target;
        public AbstractState(FSM<TStateId> fsm, TTarget target)
        {
            m_FSM = fsm;
            m_Target = target;
        }

        #region Interface IState Implement
        bool IState.Condition() => OnCondition();
        void IState.Enter() => OnEnter();
        void IState.ReEnter() => OnReEnter();
        void IState.Exit() => OnExit();
        void IState.OnGUI() => OnGUI();
        void IState.Update() => OnUpdate();
        void IState.FixedUpdate() => OnFixedUpdate();
        #endregion

        protected virtual bool OnCondition() => true;
        protected virtual void OnEnter() { }
        protected virtual void OnReEnter() { }
        protected virtual void OnExit() { }
        protected virtual void OnGUI() { }
        protected virtual void OnUpdate() { }
        protected virtual void OnFixedUpdate() { }

    }


    /// <summary>
    /// 自定义状态
    /// </summary>
    public class CustomState : IState
    {
        private Func<bool> m_onCondition;
        private Action m_OnEnter;
        private Action m_OnReEnter;
        private Action m_OnExit;
        private Action m_OnGUI;
        private Action m_OnUpdate;
        private Action m_OnFixedUpdate;

        public CustomState() { }
        public CustomState(Func<bool> onCondition,
                            Action onEnter,
                            Action onReEnter,
                            Action onExit,
                            Action onGUI,
                            Action onUpdate,
                            Action onFixedUpdate)
        {
            m_onCondition += onCondition;
            m_OnEnter += onEnter;
            m_OnReEnter += onReEnter;
            m_OnExit += onExit;
            m_OnGUI += onGUI;
            m_OnUpdate += onUpdate;
            m_OnFixedUpdate += onFixedUpdate;
        }


        #region 设置回调
        public CustomState SetCallbackOnCondition(Func<bool> onConditionrCallback)
        {
            m_onCondition += onConditionrCallback;
            return this;
        }
        public CustomState SetCallbackOnEnter(Action onEnterCallback)
        {
            m_OnEnter += onEnterCallback;
            return this;
        }
        public CustomState SetCallbackOnReEnter(Action onReEnterCallback)
        {
            m_OnReEnter += onReEnterCallback;
            return this;
        }
        public CustomState SetCallbackOnExit(Action onExitCallback)
        {
            m_OnExit += onExitCallback;
            return this;
        }
        public CustomState SetCallbackOnGUI(Action onGUICallback)
        {
            m_OnGUI += onGUICallback;
            return this;
        }
        public CustomState SetCallbackOnUpdate(Action onUpdateCallback)
        {
            m_OnUpdate += onUpdateCallback;
            return this;
        }
        public CustomState SetCallbackOnFixedUpdate(Action onFixedUpdateCallback)
        {
            m_OnFixedUpdate += onFixedUpdateCallback;
            return this;
        }
        public CustomState UnSetCallbackOnCondition(Func<bool> onConditionrCallback)
        {
            m_onCondition -= onConditionrCallback;
            return this;
        }
        public CustomState UnSetCallbackOnEnter(Action onEnterCallback)
        {
            m_OnEnter -= onEnterCallback;
            return this;
        }
        public CustomState UnSetCallbackOnReEnter(Action onReEnterCallback)
        {
            m_OnReEnter -= onReEnterCallback;
            return this;
        }
        public CustomState UnSetCallbackOnExit(Action onExitCallback)
        {
            m_OnExit -= onExitCallback;
            return this;
        }
        public CustomState UnSetCallbackOnGUI(Action onGUICallback)
        {
            m_OnGUI -= onGUICallback;
            return this;
        }
        public CustomState UnSetCallbackOnUpdate(Action onUpdateCallback)
        {
            m_OnUpdate -= onUpdateCallback;
            return this;
        }
        public CustomState UnSetCallbackOnFixedUpdate(Action onFixedUpdateCallback)
        {
            m_OnFixedUpdate -= onFixedUpdateCallback;
            return this;
        }
        #endregion


        public bool Condition()
        {
            var result = m_onCondition?.Invoke();
            return result == null || result.Value;
        }

        public void Enter()
        {
            m_OnEnter?.Invoke();
        }

        public void ReEnter()
        {
            m_OnReEnter?.Invoke();
        }

        public void Exit()
        {
            m_OnExit?.Invoke();
        }

        public void Update()
        {
            m_OnUpdate?.Invoke();
        }

        public void FixedUpdate()
        {
            m_OnFixedUpdate?.Invoke();
        }

        public void OnGUI()
        {
            m_OnGUI?.Invoke();
        }

    }


}
