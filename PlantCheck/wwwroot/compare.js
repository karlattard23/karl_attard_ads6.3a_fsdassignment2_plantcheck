const compare = document.getElementById('compare');
const button = document.getElementById('compareBtn');
function updateChoices() {
    const selected = compare.querySelectorAll('input:checked').length;
    button.disabled = selected !== 2;
    compare.querySelectorAll('input').forEach(box => box.disabled = selected === 2 && !box.checked);
}
if (button) {
    compare.addEventListener('change', updateChoices);
    window.addEventListener('pageshow', updateChoices);
}
