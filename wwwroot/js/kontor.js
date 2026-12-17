// Small browser helpers for Kontor. Loaded as ES module via IJSRuntime "import".

/**
 * Ctrl+S / Cmd+S inside `element` calls the .NET method `SaveFromShortcut` instead of the browser's save dialog.
 * Returns an object with dispose().
 */
export function registerSaveShortcut(element, dotNetRef) {
    const handler = e => {
        if ((e.ctrlKey || e.metaKey) && !e.altKey && e.key.toLowerCase() === 's') {
            e.preventDefault();
            dotNetRef.invokeMethodAsync('SaveFromShortcut');
        }
    };
    element.addEventListener('keydown', handler);
    return { dispose: () => element.removeEventListener('keydown', handler) };
}

/**
 * Makes `bar` drag the split of a two-row grid `container` (top pane, bar, bottom pane).
 * Runs only in the browser: no server round trip while dragging. Returns an object with dispose().
 */
export function initVerticalSplit(container, bar) {
    const barSize = bar.getBoundingClientRect().height || 6;
    const setRatio = percent => {
        const p = Math.min(90, Math.max(10, percent));
        container.style.gridTemplateRows = `calc(${p}% - ${barSize / 2}px) ${barSize}px calc(${100 - p}% - ${barSize / 2}px)`;
    };
    const onMove = e => {
        const rect = container.getBoundingClientRect();
        setRatio((e.clientY - rect.top) / rect.height * 100);
    };
    const onUp = e => {
        bar.releasePointerCapture(e.pointerId);
        bar.removeEventListener('pointermove', onMove);
        bar.removeEventListener('pointerup', onUp);
        container.classList.remove('kontor-vsplit-dragging');
    };
    const onDown = e => {
        e.preventDefault();
        bar.setPointerCapture(e.pointerId);
        bar.addEventListener('pointermove', onMove);
        bar.addEventListener('pointerup', onUp);
        container.classList.add('kontor-vsplit-dragging');
    };
    const onDoubleClick = () => setRatio(50);

    bar.addEventListener('pointerdown', onDown);
    bar.addEventListener('dblclick', onDoubleClick);
    return {
        dispose: () => {
            bar.removeEventListener('pointerdown', onDown);
            bar.removeEventListener('dblclick', onDoubleClick);
        }
    };
}
