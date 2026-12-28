using System;
using System.Collections.Generic;
using Core;

namespace Galaxy.Infrastructure.Tutorial
{
    public sealed class TutorialService : ITutorialService, IDisposable
    {
        private const string LogPrefix = "[Tutorial]";

        private readonly ITutorialProgress _progress;

        private readonly GamePauseService _pauseService;

        private readonly IInputLockService _inputLock;

        private IReadOnlyList<TutorialStep> _steps;

        private TutorialBlock _block = TutorialBlock.None;

        private int _index;

        private int _offset;

        public TutorialService(ITutorialProgress progress, GamePauseService pauseService,
            IInputLockService inputLock)
        {
            _progress = progress;
            _pauseService = pauseService;
            _inputLock = inputLock;
        }

        public event Action<TutorialStep> StepChanged;

        public event Action<TutorialBlock> BlockCompleted;

        public bool IsActive => _block != TutorialBlock.None;

        public TutorialBlock ActiveBlock => _block;

        public TutorialStep CurrentStep
        {
            get
            {
                if (!IsActive || _steps == null || _index < 0 || _index >= _steps.Count)
                    return null;

                return _steps[_index];
            }
        }

        public bool TryStartBlock(TutorialBlock block)
        {
            if (block == TutorialBlock.None)
                return false;

            if (_progress.IsCompleted(block))
                return false;

            if (IsActive)
            {
                Log.Info($"{LogPrefix} Block {_block} is active, {block} skipped");
                return false;
            }

            return StartBlockNow(block);
        }

        public void Next()
        {
            if (!IsActive)
                return;

            _index++;

            if (_steps == null || _index >= _steps.Count)
            {
                CompleteBlock();
                return;
            }

            EnterStep();
        }

        public void ReportAction(TutorialAction action)
        {
            if (!IsActive || action == TutorialAction.None)
                return;

            var step = CurrentStep;

            if (step == null || step.Kind != TutorialStepKind.Action || step.WaitFor != action)
                return;

            Log.Info($"{LogPrefix} Action {action} accepted for step {step.Index}");

            Next();
        }

        public void Cancel()
        {
            if (!IsActive)
                return;

            Log.Info($"{LogPrefix} Block {_block} cancelled, step {_index} is kept");

            ReleaseControl();
            ResetState();
        }

        public void Dispose() => Cancel();

        private bool StartBlockNow(TutorialBlock block)
        {
            if (block == TutorialBlock.None || _progress.IsCompleted(block))
                return false;

            var steps = TutorialStepCatalog.Get(block);

            if (steps.Count == 0)
                return false;

            var offset = TutorialStepCatalog.GetOffset(block);
            var saved = _progress.CurrentStep - offset;

            _block = block;
            _steps = steps;
            _offset = offset;
            _index = saved >= 0 && saved < steps.Count ? saved : 0;

            Log.Info($"{LogPrefix} Block {block} started at step {_index}");

            EnterStep();
            return true;
        }

        private void EnterStep()
        {
            var step = CurrentStep;

            if (step == null)
            {
                CompleteBlock();
                return;
            }

            _progress.SetStep(_offset + _index);

            if (step.Kind == TutorialStepKind.Info)
                TakeControl(step);
            else
                ReleaseControl();

            StepChanged?.Invoke(step);
        }

        private void CompleteBlock()
        {
            var completed = _block;

            if (completed == TutorialBlock.None)
                return;

            _progress.MarkCompleted(completed);
            _progress.SetStep(0);

            ReleaseControl();
            ResetState();

            Log.Info($"{LogPrefix} Block {completed} completed");

            BlockCompleted?.Invoke(completed);
        }

        private void TakeControl(TutorialStep step)
        {
            if (step == null || step.PausesGame)
                _pauseService?.Pause(this);

            _inputLock?.Lock(this);
        }

        private void ReleaseControl()
        {
            _pauseService?.Resume(this);
            _inputLock?.Unlock(this);
        }

        private void ResetState()
        {
            _block = TutorialBlock.None;
            _steps = null;
            _index = 0;
            _offset = 0;
        }
    }
}
