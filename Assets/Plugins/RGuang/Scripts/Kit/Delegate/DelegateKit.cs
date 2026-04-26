using System;
using System.Linq;

namespace RGuang.Kit
{
    public static class DelegateKit
    {

        /// <summary>
        /// 添加一项【唯一，避免重复添加】
        /// </summary>
        /// <typeparam name="T"></typeparam>
        public static T AddHandlerIfNotExists<T>(T source, T addHandler, Action<string> addError = null) where T : Delegate
        {
            T result = source;
            if (addHandler == null)
            {
                addError?.Invoke($"添加错误，要添加项为空：{typeof(T)}");

                return result;
            }

            if (source == null)
            {
                result = addHandler;
                return result;
            }

            var arr = source.GetInvocationList();
            if (!arr.Contains(addHandler))
            {
                try
                {
                    result = (T)Delegate.Combine(source, addHandler);
                }
                catch (Exception e)
                {
                    addError?.Invoke(e.Message);
                }
            }
            else
            {
                addError?.Invoke($"重复添加[{addHandler}]");
            }

            return result;
        }

        /// <summary>
        /// 移除一项
        /// </summary>
        /// <typeparam name="T"></typeparam>
        public static T RemoveHandler<T>(T source, T removeHandler, Action<string> removeError = null) where T : Delegate
        {
            T result = source;
            if (source == null)
            {
                removeError?.Invoke($"移除错误，移除源为空：{typeof(T)}");

                return result;
            }

            try
            {
                result = (T)Delegate.Remove(source, removeHandler);

            }
            catch (Exception e)
            {
                removeError?.Invoke(e.Message);
            }

            return result;
        }


    }




}
