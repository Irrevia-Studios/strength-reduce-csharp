// SPDX-License-Identifier: MIT OR Apache-2.0
using StrengthReduce;
using UnityEngine;

namespace StrengthReduceExamples
{
    /// <summary>Groups a bounded frame counter using one cached unsigned divisor.</summary>
    public sealed class DivisionExample : MonoBehaviour
    {
        [SerializeField] private int framesPerGroup = 7;
        [SerializeField] private uint currentGroup;
        [SerializeField] private uint frameInGroup;
        private StrengthReducedU32 _divisor;
        private uint _frame;
        private bool _initialized;

        /// <summary>Gets the current truncated frame-group index.</summary>
        public uint CurrentGroup => currentGroup;

        /// <summary>Gets the frame offset inside the current group.</summary>
        public uint FrameInGroup => frameInGroup;

        private void Awake()
        {
            if (framesPerGroup <= 0)
            {
                Debug.LogError("Frames Per Group must be positive.", this);
                enabled = false;
                return;
            }

            _divisor = new StrengthReducedU32((uint)framesPerGroup);
            _initialized = true;
        }

        private void Update()
        {
            if (!_initialized) { return; }
            (currentGroup, frameInGroup) = _divisor.DivRem(_frame);
            _frame = _frame == uint.MaxValue ? 0 : _frame + 1;
        }
    }
}
