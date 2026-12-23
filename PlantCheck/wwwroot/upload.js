const byId = id => document.getElementById(id);
const form = byId('check'), input = byId('image'), submit = byId('analyse');
const preview = byId('preview'), choose = byId('choose'), message = byId('message');
let file;
choose.onclick = () => input.click();
input.onchange = () => select(input.files[0]);
form.ondragover = event => event.preventDefault();
form.ondrop = event => {
    event.preventDefault();
    if (!choose.disabled) select(event.dataTransfer.files[0]);
};
function select(photo) {
    if (!photo) return;
    if (preview.src) URL.revokeObjectURL(preview.src);
    if (!['image/jpeg','image/png'].includes(photo.type) || !photo.size || photo.size > 5 * 1024 * 1024) {
        file = undefined;
        preview.hidden = byId('filename').hidden = submit.disabled = true;
        preview.removeAttribute('src');
        byId('empty').hidden = false;
        choose.textContent = 'Choose photo';
        message.textContent = 'Choose a non-empty JPEG or PNG up to 5 MB.';
        input.value = '';
        return;
    }
    file = photo;
    message.textContent = '';
    preview.src = URL.createObjectURL(photo);
    preview.hidden = false;
    byId('empty').hidden = true;
    byId('filename').hidden = false;
    byId('filename').textContent = photo.name;
    choose.textContent = 'Choose another photo';
    submit.disabled = false;
}
form.onsubmit = async event => {
    event.preventDefault();
    if (!file || submit.disabled) return;
    submit.disabled = choose.disabled = true;
    message.textContent = '';
    submit.textContent = 'Analysing photo…';
    const data = new FormData();
    data.append('image', file);
    try {
        const response = await fetch(form.action, {method:'POST', body:data});
        if (response.status === 401) return location.assign('/signin');
        const result = await response.json();
        if (response.ok) return location.assign(result.url);
        message.textContent = result.error || 'Check your file and try again.';
    } catch {
        message.textContent = 'Connection lost. Check your history before trying again.';
    }
    submit.disabled = choose.disabled = false;
    submit.textContent = 'Analyse photo';
};
