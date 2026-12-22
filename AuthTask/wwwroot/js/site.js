// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.querySelectorAll('.input-box').forEach(box => {
    box.addEventListener('click', () => box.querySelector('input')?.focus());
})

const selectAll = document.getElementById('selectAll');
const rowChecks = () => Array.from(document.querySelectorAll('.row-check'));
const toolbarActions = document.querySelectorAll('.toolbar-action');

function refreshToolbar() {
    const checked = rowChecks().filter(c => c.checked).length;
    const total = rowChecks().length;

    toolbarActions.forEach(b => b.disabled = checked == 0);

    if (selectAll) {
        selectAll.checked = total > 0 && checked == total;
        selectAll.indeterminate = checked > 0 && checked < total;
    }
}

if (selectAll) {
    selectAll.addEventListener('change', () => {
        rowChecks().forEach(c => c.checked = selectAll.checked);
        refreshToolbar();
    });

    rowChecks().forEach(c => c.addEventListener('change', refreshToolbar));
    refreshToolbar();
}

document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(el => new bootstrap.Tooltip(el));