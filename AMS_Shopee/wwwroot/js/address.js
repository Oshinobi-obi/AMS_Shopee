// Keeps page names out of the browser's address bar: every page shows only the site's own address.
// The pages still have their own addresses. This tab remembers the one on screen, so links, Back,
// Forward and Refresh open the right page. App.razor loads this file in <head>, before the rest.
// e-PINS, e-SRS and e-LEDGER all use this same file.
(function () {
    'use strict';

    const page = document.currentScript.dataset;   // data-live: the page has a live connection. data-start: see App.razor (e-PINS)
    const oneTimeMessages = ['error', 'signedOut', 'passwordChanged', 'login', 'logout'];
    const replaceState = history.replaceState.bind(history);

    // "Incorrect password" and the like show once: Refresh opens the page without them.
    function withoutMessages(address) {
        const url = new URL(address);
        oneTimeMessages.filter(name => url.searchParams.has(name)).forEach(name => url.searchParams.delete(name));
        return url.href;
    }

    // Refresh (and Back from another page) asks the server for the address in the bar, so go on to the remembered page.
    const isReturning = ['reload', 'back_forward'].includes(performance.getEntriesByType('navigation')[0]?.type);
    const wanted = (isReturning && history.state?.page) || page.start || (isReturning ? withoutMessages(location.href) : location.href);
    if (wanted !== location.href) {
        document.documentElement.hidden = true;
        location.replace(wanted);
        return;
    }

    let address = location.href;   // the real address of the page on screen
    let canHide = false;           // not before Blazor has read the address, or it opens the wrong page

    function show() {
        if (address !== location.href) replaceState(history.state, '', address);
    }

    function hide() {
        if (!canHide) return;
        address = withoutMessages(address);
        replaceState({ ...history.state, page: address }, '', '/');
    }

    // Blazor sets or reads the address right away in these three, so it's hidden again just after.
    ['pushState', 'replaceState'].forEach(function (name) {
        const change = history[name].bind(history);
        history[name] = function (state, title, url) {
            change(state, title, url);
            address = location.href;
            setTimeout(hide);
        };
    });
    window.addEventListener('popstate', function () {
        address = history.state?.page ?? location.href;
        show();
        setTimeout(hide);
    });
    document.addEventListener('click', function (e) {
        if (!(e.target instanceof Element) || !e.target.closest('a[href]')) return;
        show();
        setTimeout(hide);
    }, true);

    function startHiding() { canHide = true; hide(); }
    function stopHiding() { show(); canHide = false; }   // a resumed connection reads the address again

    document.addEventListener('DOMContentLoaded', function () {
        if (!('live' in page)) startHiding();
        Blazor.start({
            ssr: { disableDomPreservation: true },   // links on plain pages load fully, so the next page starts with its real address
            circuit: { circuitHandlers: [{ onCircuitOpened: startHiding, onCircuitClosed: stopHiding }] }
        });
    });
})();
