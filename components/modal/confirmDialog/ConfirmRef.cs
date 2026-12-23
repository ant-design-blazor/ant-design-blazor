// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;

namespace AntDesign
{
    /// <summary>
    /// 
    /// </summary>
    public class ConfirmRef : FeedbackRefWithOkCancelBase
    {
        #region internal

        internal TaskCompletionSource<ConfirmResult> TaskCompletionSource { get; set; }

        private bool _isHandlingButton;
        private bool _isClosedByButtonCallback;

        internal ConfirmRef(ConfirmOptions config)
        {
            Config = config;
        }

        internal ConfirmRef(ConfirmOptions config, ModalService service)
        {
            Config = config;
            Service = service;
        }

        /// <summary>
        /// A pressed button sets the result itself, even if its callback closes the dialog or navigates away
        /// </summary>
        internal async Task HandleButtonAsync(Func<Task> onClick)
        {
            _isHandlingButton = true;
            try
            {
                await onClick();
            }
            finally
            {
                _isHandlingButton = false;
                if (_isClosedByButtonCallback)
                {
                    SetClosed();
                }
            }
        }

        /// <summary>
        /// Complete the awaited task of a dialog that was closed without a button
        /// </summary>
        internal void SetClosed()
        {
            _isClosedByButtonCallback = _isHandlingButton;
            if (!_isHandlingButton)
            {
                TaskCompletionSource?.TrySetResult(ConfirmResult.Cancel);
            }
        }

        private protected override Task CloseWithOkAsync()
        {
            return _isHandlingButton ? CloseAsync() : HandleButtonAsync(async () =>
            {
                await CloseAsync();
                TaskCompletionSource?.TrySetResult(ConfirmResult.OK);
            });
        }

        #endregion

        /// <summary>
        /// ModalService
        /// </summary>
        protected ModalService Service { get; set; }

        /// <summary>
        /// Confirm dialog options
        /// </summary>
        public ConfirmOptions Config { get; private set; }

        #region base inheritdoc

        /// <summary>
        /// close Confirm dialog
        /// </summary>
        /// <returns></returns>
        public override async Task CloseAsync()
        {
            await (Service?.DestroyConfirmAsync(this) ?? Task.CompletedTask);
        }


        /// <summary>
        /// Open Confirm dialog
        /// </summary>
        /// <returns></returns>
        public override async Task OpenAsync()
        {
            await (Service?.OpenConfirmAsync(this) ?? Task.CompletedTask);
        }

        /// <summary>
        /// update Confirm dialog config which Visible=true
        /// </summary>
        /// <returns></returns>
        public override async Task UpdateConfigAsync()
        {
            await (Service?.UpdateConfirmAsync(this) ?? Task.CompletedTask);
        }

        /// <summary>
        /// update Confirm dialog config with a new ConfirmOptions
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task UpdateConfigAsync(ConfirmOptions config)
        {
            Config = config;
            await UpdateConfigAsync();
        }

        #endregion
    }


    /// <summary>
    /// ConfirmRef with return value 
    /// </summary>
    /// <typeparam name="TResult"></typeparam>
    public class ConfirmRef<TResult> : ConfirmRef, IOkCancelRef<TResult>
    {
        internal ConfirmRef(ConfirmOptions config, ModalService service) : base(config, service)
        {
        }

        /// <inheritdoc />
        public new Func<TResult, Task> OnCancel { get; set; }

        /// <inheritdoc />
        public new Func<TResult, Task> OnOk { get; set; }

        /// <inheritdoc />
        public async Task OkAsync(TResult result)
        {
            await (OnOk?.Invoke(result) ?? Task.CompletedTask);
        }

        /// <inheritdoc />
        public async Task CancelAsync(TResult result)
        {
            await (OnCancel?.Invoke(result) ?? Task.CompletedTask);
        }
    }
}
