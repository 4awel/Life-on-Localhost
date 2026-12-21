const heart = document.querySelector('main button');

let liked = false;
let count = 12;
let busy = false;

function render() {
    heart.textContent = `${liked ? '♥' : '♡'} ${count}`;
    heart.disabled = busy;
}

heart.onclick = () => {
    if (busy) return;

    busy = true;
    render();

    setTimeout(() => {
        liked = !liked;
        count += liked ? 1 : -1;
        busy = false;
        render();
    }, 300);
};

render();