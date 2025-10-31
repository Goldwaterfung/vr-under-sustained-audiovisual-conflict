using System;
using System.Collections.Generic;
using UnityEngine;

namespace MyExtensions
{
    public class ConverterExtension
    {
        /// <summary>
        /// Extension
        /// </summary>
        /// <param name="byteBuffer"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>

        public static float[] BytesToFloats(byte[] byteBuffer)
        {
            // Ensure the byte buffer is a multiple of 4 (since a float is 4 bytes)
            if (byteBuffer.Length % 4 != 0)
            {
                throw new ArgumentException("Byte array length must be a multiple of 4.");
            }

            // The number of floats in the byte buffer
            int floatCount = byteBuffer.Length / 4;

            // Create a float array to hold the results
            float[] floatArray = new float[floatCount];

            // Copy bytes into floats
            for (int i = 0; i < floatCount; i++)
            {
                // Convert 4 bytes into a single float
                floatArray[i] = BitConverter.ToSingle(byteBuffer, i * 4);
            }

            return floatArray;
        }

        public static byte[] FloatsToBytes(float[] floatArray)
        {
            byte[] bytes = new byte[floatArray.Length * 4];

            for (int i = 0; i < floatArray.Length; i++)
            {
                Buffer.BlockCopy(BitConverter.GetBytes(floatArray[i]), 0, bytes, i * 4, 4);
            }

            return bytes;
        }

        public static List<Transform> GetAllChildren(Transform parent, List<Transform> transformList = null)
        {
            if (transformList == null) transformList = new List<Transform>();

            foreach (Transform child in parent) {
                transformList.Add(child);
                GetAllChildren(child, transformList);
            }
            return transformList;
        }
    }

    public static class TransformExtension
    {
    	public static List<Transform> GetAllChildren(this Transform transform)
    	{
    		List<Transform> children = new();
    		foreach (Transform child in transform) {
    			children.Add(child);
    			children.AddRange(GetAllChildren(child));
    		}
    		return children;
    	}

        public static Dictionary<Transform, string> GetAllChildrenWithName(this Transform transform, Dictionary<Transform, string> children)
        {
            if (children == null)
                children = new Dictionary<Transform, string>();
            foreach (Transform child in transform)
            {
                children.Add(child, child.name);
                child.GetAllChildrenWithName(children);
            }
            return children;
        }
    }

    public class InitializerExtension<T> : MonoBehaviour where T : Component
    {
        public static T InitializeComponent(GameObject gameObject)
        {
            T component;
            if (!gameObject.TryGetComponent<T>(out component))
                component = gameObject.AddComponent<T>();

            return component;
        }
    }

    public class QuaternionPositionConverter
    {
        public static Vector3 AngleToDirection(float angleInDegrees)
        {
            // Convert angle from degrees to radians
            float angleInRadians = angleInDegrees * Mathf.Deg2Rad;

            // Calculate direction vector:
            // x = sin(angle), z = cos(angle). y remains 0 for a horizontal direction.
            return new Vector3(Mathf.Sin(angleInRadians), 0f, Mathf.Cos(angleInRadians));
        }
    }

    public abstract class Timer
    {
        protected float initialTime;
        protected float Time { get; set; }
        public bool IsRunning { get; protected set; }
        public float progress => Time / initialTime;

        public Action OnTimerStart  = delegate { };
        public Action OnTimerStop = delegate { };
        public Action OnTimerTick = delegate { };

        protected Timer(float value)
        {
            initialTime = value;
            IsRunning = false;
        }

        public void Start()
        {
            Time = initialTime;
            if (!IsRunning)
            {
                IsRunning = true;
                OnTimerStart?.Invoke();
            }
        }

        public void Stop()
        {
            if (IsRunning)
            {
                IsRunning = false;
                OnTimerStop?.Invoke();
            }
        }

        public void Resume() => IsRunning = true;

        public void Pause() => IsRunning = false;

        public abstract void Tick(float deltaTime);
        public virtual void SetTimer(float time) { Time = time; }
        public virtual void ResetTimer() { Time = initialTime; }
    }

    public class CountdownTimer : Timer
    {
        public CountdownTimer(float value) : base(value) { }

        public override void Tick(float deltaTime)
        {
            if (IsRunning)
            {
                Time -= deltaTime;

                OnTimerTick?.Invoke();
                
                if (Time <= 0)
                    Stop();
            }
        }

        public void Restart()
        {
            IsRunning = false;
            Start();
        }

        public bool IsFinished() => Time <= 0;

        public void Reset(float newTime)
        {
            initialTime = newTime;
            ResetTimer();
        }
    }

    public class StopwatchTimer : Timer
    {
        public StopwatchTimer() : base(0) { }
        
        public override void Tick(float deltaTime)
        {
            if (IsRunning)
            {
                Time += deltaTime;
            }
        }

        public override void ResetTimer() => Time = 0;

        public float GetTime() => Time;
    }
}
