// Workaround for the editable selects in the MudBlazor.Extensions ribbon (font name, ...).
// They are <input list="..."> with a <datalist>, and browsers only suggest entries that match the current
// text: with a font name already in the field the list shows nothing, so no other font can be picked.
// On focus the value moves into the placeholder and the field is emptied, so the whole list shows.
// Leaving the field without choosing puts the old value back; no event is raised, so Blazor sees no change.
(() => {
    const selector = 'input.mud-ex-ribbon-select[list]';
    const previous = new WeakMap();

    document.addEventListener('focusin', e => {
        const input = e.target;
        if (!(input instanceof HTMLInputElement) || !input.matches(selector) || !input.value)
            return;
        previous.set(input, { value: input.value, placeholder: input.placeholder });
        input.placeholder = input.value;
        input.value = '';
        // Opens the list at once where supported (Chromium); elsewhere a click or Arrow Down opens it.
        try { input.showPicker?.(); } catch { /* needs a user gesture; focus by script has none */ }
    });

    document.addEventListener('focusout', e => {
        const input = e.target;
        const saved = input instanceof HTMLInputElement ? previous.get(input) : undefined;
        if (!saved)
            return;
        previous.delete(input);
        input.placeholder = saved.placeholder;
        if (input.value === '')
            input.value = saved.value;
    });
})();
