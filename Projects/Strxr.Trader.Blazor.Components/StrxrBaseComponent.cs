using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging;
using DevExpress.Blazor;
using DevExpress.Pdf.Native.BouncyCastle.Asn1.Ocsp;
using DevExpress.XtraPrinting.Native;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using Strxr.Trader.Blazor.Components.Components.Dialogs;
using Strxr.Trader.Blazor.Components.Pages.Trader;
using Strxr.Trader.Common.EventAggregator;
using Strxr.Trader.Common.Interfaces;
using Strxr.Trader.Common.Routing;

namespace Strxr.Trader.Blazor.Components
{
    public class StrxrBaseComponent : ComponentBase
    {
        protected bool CloseOrNavigationTriggered = false;
        [Inject] private ILogger<StrxrBaseComponent> BaseLogger { get; set; }
        [Inject] protected IApplicationState AppState { get; set; }

        [Inject] protected IJSRuntime Js { get; set; }

        [Inject] protected NavigationManager NavManager { get; set; }
        [Inject] protected IToastNotificationService ToastService { get; set; }

        [Inject] protected IServicesHelper ServicesHelper { get; set; }
        public double MinWidth { get; set; }
        public double MaxWidth { get; set; }
        public double MinHeight { get; set; }
        public double MaxHeight { get; set; }
        public DialogService DlgService { get; set; }

        public string? WebViewContainerId { get; private set; }
        public string BlazorComponentId { get; private set; } = Guid.NewGuid().ToString("D");

        protected NavigationLock? _navLock;
        protected string LoadingPanelText { get; set; } = "Loading....";
        protected bool IsLoadingPanelVisible { get; set; }

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            await DoInitializationAsync();
        }

        protected override void OnAfterRender(bool firstRender)
        {
            base.OnAfterRender(firstRender);
            if (firstRender)
            {
                DoAfterFirstRender();
            }
        }

        protected virtual void DoAfterFirstRender()
        {
        }

        protected virtual async Task DoInitializationAsync()
        {
            WeakReferenceMessenger.Default.Register<ServerConnectivityEvent>(this, OnServerConnectivityEventEvent);

            //Try to grab containerId
            WebViewContainerId = await Js.InvokeAsync<string>("window.getWebContainerID", null);
            BaseLogger.LogInformation(
                $"Web view container id {WebViewContainerId} registered for view type {this.GetType()}");
        }

        private void OnServerConnectivityEventEvent(object recipient, ServerConnectivityEvent message)
        {
            if (message.EventData == ConnectivityStatusType.UnAuthorizedUser)
            {
                ToastService.ShowError(AppState,
                    "User session with backend has expired. Please login again to continue working.");
            }
            if (message.EventData == ConnectivityStatusType.TwsConnectionAttemptFailed)
            {
                ToastService.ShowError(AppState,
                    "Attempt to connect to TWS Host failed. Please go to connection manager to see other host options.");
            }
            if (message.EventData == ConnectivityStatusType.TwsConnectionSuccessful)
            {
                ToastService.ShowSuccess(AppState,
                    "Successfully connected to TWS.");
            }
            if (message.EventData == ConnectivityStatusType.KafakaConnectionDetailsRquestFailed)
            {
                ToastService.ShowError(AppState,
                    "Failed to retrieve kafka connection details");
            }
        }

        protected async Task OnBeforeInternalNavigationAsync(LocationChangingContext context)
        {
            if (!(await CanCloseView()))
            {
                BaseLogger.LogInformation($"CanCloseView returned false for { WebViewContainerId } and Blazor component Id {BlazorComponentId}.");
                context.PreventNavigation();
            }
            //perform cleanup
            DoCleanup();
        }

        protected virtual async Task<bool> CanCloseView()
        {
            return true;
        }

        protected virtual void DoCleanup()
        {
            WeakReferenceMessenger.Default.Unregister<ServerConnectivityEvent>(this);
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await Js.InvokeVoidAsync("setupBlazorCommunication", DotNetObjectReference.Create(this));
                if (AppState.ComponentTypeToRoutesMap.ContainsKey(this.GetType()) && _navLock == null)
                {
                    BaseLogger.LogWarning(
                        $"Navigation lock instance on routable type {this.GetType()} is null. Routable types are supposed to have Navigation lock.");
                }
            }
        }

        [JSInvokable]
        public async Task PanelClosingOrNavigating(string id)
        {
            if (id != WebViewContainerId)
            {
                BaseLogger.LogError(
                    $"Close requested on web view id {id}. The registered view id is {WebViewContainerId}. Something went wrong");
                throw new InvalidOperationException(
                    $"Close requested on web view id {id}. The registered view id is {WebViewContainerId}. Something went wrong");
            }

            CloseOrNavigationTriggered = true;
            //Check if page can be closed
            if (!(await CanCloseView()))
            {
                BaseLogger.LogInformation($"CanCloseView returned false for {WebViewContainerId} and Blazor component Id {BlazorComponentId}.");
            }
            else
            {
                //perform cleanup
                DoCleanup();
                BaseLogger.LogInformation($"Sending panel close request to {WebViewContainerId} and Blazor component Id {BlazorComponentId}.");
                WeakReferenceMessenger.Default.Send(new CloseRequestedFromBlazor()
                {
                    SenderId = BlazorComponentId,
                    EventData = WebViewContainerId
                }, WebViewContainerId);
            }
        }
    }

}
