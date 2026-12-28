using System.Collections.Generic;
using Core;
using Core.Boosts;
using Core.Ship;
using Core.Waiting;
using Galaxy.Data.Infrastructure;
using Galaxy.Infrastructure.Boosters;
using Galaxy.Infrastructure.Levels;
using Galaxy.Infrastructure.Tutorial;
using UnityEngine;

public class BoosterHolder : MonoBehaviour
{
    [SerializeField] private List<BoosterView> _boosters = new List<BoosterView>();

    [SerializeField] private BoosterBuyPopup _buyPopup;

    private BoosterUsageController _controller;

    private IBoosterPanel _panel;

    public BoosterUsageController Controller => _controller;

    private void OnDestroy()
    {
        UnbindPanel();
    }

    public void Init(IShipsController ships, IWaitingZonesController waitingZones,
        EnemyMap enemyMap, GamePauseService pauseService,
        IBoosterInventoryService inventory, IBoosterPurchaseService purchase, BoosterCatalogSO catalog,
        BoosterBuyPopup buyPopup = null, IInputLockService inputLock = null,
        ILevelProgressService progress = null, ITutorialProgress tutorialProgress = null)
    {
        SetBuyPopup(buyPopup);
        _buyPopup?.SetInputLock(inputLock);

        var context = new BoosterContext(ships, waitingZones, enemyMap, pauseService, this, inputLock);
        _controller = new BoosterUsageController(catalog, purchase, context, inventory,
            progress, tutorialProgress);

        BindPanel(_controller);
    }

    public void InitShop(IBoosterPurchaseService purchase, IBoosterInventoryService inventory,
        BoosterBuyPopup buyPopup = null, ITutorialProgress tutorialProgress = null)
    {
        SetBuyPopup(buyPopup);

        UnbindPanel();

        _controller = null;
        BindPanel(new BoosterShopController(purchase, inventory, tutorialProgress));
    }

    public void SetBuyPopup(BoosterBuyPopup buyPopup)
    {
        if (buyPopup != null)
            _buyPopup = buyPopup;
    }

    private void BindPanel(IBoosterPanel panel)
    {
        _panel = panel;

        if (_panel != null)
            _panel.PurchaseRequested += OnPurchaseRequested;

        if (_boosters == null)
            return;

        for (var index = 0; index < _boosters.Count; index++)
            _boosters[index]?.Init(_panel);
    }

    private void UnbindPanel()
    {
        if (_panel == null)
            return;

        _panel.PurchaseRequested -= OnPurchaseRequested;
        _panel.Dispose();
        _panel = null;
    }

    private void OnPurchaseRequested(BoosterType type)
    {
        if (_panel == null)
            return;

        if (_buyPopup == null)
        {
            _panel.TryPurchase(type);
            return;
        }

        _buyPopup.Show(type, _panel.GetPrice(type), _panel.CanClick(type),
            () => _panel?.TryPurchase(type));
    }
}
