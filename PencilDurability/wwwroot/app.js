let api = '/api/pencil';

async function doReset() {
    let durability = parseInt(document.getElementById('resetDurability').value) || 100;
    let length = parseInt(document.getElementById('resetLength').value) || 5;
    let eraser = parseInt(document.getElementById('resetEraser').value) || 50;

    let res = await fetch(api + '/reset', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ durability: durability, length: length, eraserDurability: eraser })
    });
    let data = await res.json();
    updateDisplay(data);
}

async function doWrite() {
    let text = document.getElementById('writeText').value;
    if (!text) return;

    await fetch(api + '/write', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ text: text })
    });
    document.getElementById('writeText').value = '';
    await refreshStatus();
}

async function doSharpen() {
    await fetch(api + '/sharpen', { method: 'POST' });
    await refreshStatus();
}

async function doErase() {
    let word = document.getElementById('eraseText').value;
    if (!word) return;

    await fetch(api + '/erase', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ word: word })
    });
    document.getElementById('eraseText').value = '';
    await refreshStatus();
}

async function doEdit() {
    let position = parseInt(document.getElementById('editPos').value);
    let text = document.getElementById('editText').value;
    if (isNaN(position) || !text) return;

    await fetch(api + '/edit', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ position: position, text: text })
    });
    document.getElementById('editText').value = '';
    document.getElementById('editPos').value = '';
    await refreshStatus();
}

async function refreshStatus() {
    let res = await fetch(api + '/status');
    let data = await res.json();
    updateDisplay(data);
}

function updateDisplay(data) {
    document.getElementById('paper').textContent = data.text || '';
    document.getElementById('durability').textContent = data.durability;
    document.getElementById('length').textContent = data.length;
    document.getElementById('eraser').textContent = data.eraserDurability;
}

// init on page load
window.onload = function () {
    doReset();
};
