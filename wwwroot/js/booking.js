const MONTHS = ["Январь", "Февраль", "Март", "Апрель", "Май", "Июнь", "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь", ];
const DAYS = ["Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс"];

const calendar = document.getElementById("calendar");
const checkInInput = document.getElementById("checkIn");
const checkOutInput = document.getElementById("checkOut");
const accomodationSelect = document.getElementById("accomodation");

let busy = new Set();
let current = new Date();
current.setDate(1);

const pad = n => String(n).padStart(2, "0");
const toIso = d => `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`;

async function loadBusy() {
    const response = await fetch(`/booking/busy?accomodationId=${accomodationSelect.value}`);
    busy = new Set(await response.json());
    render();
}

function pick(iso) {
    const from = checkInInput.value;
    const to = checkOutInput.value;

    if (!from || (from && to) || iso <= from) {
        checkInInput.value = iso;
        checkOutInput.value = "";
    } else {
        checkOutInput.value = iso;
    }
    render();
}

function render() {
    const today = toIso(new Date());
    const from = checkInInput.value;
    const to = checkOutInput.value;

    document.getElementById("checkInText").textContent = from || "-";
    document.getElementById("checkOutText").textContent = to || "-";

    let html = `<div class="calendar__head>
        <button type="button" data-shift="-1">&lt;</button>
        <span>${MONTHS[current.getMonth()]} ${current.getFullYear()}</span>
        <button type="button" data-shift="1">&gt;</button>
    </div><div class="calendar__grid></div>`;
    DAYS.forEach(d => html += `<span class="calendar__dow">${d}</span>`);

    const offset = (current.getDay() + 6) & 7;
    for (let i = 0; i < offset; i++) html += "<span></span>";

    const daysInMonth = new Date(current.getFullYear(), current.getMonth() + 1, 0).getDate();
    for (let day = 1; day <= daysInMonth; day++) {
        const iso = toIso(new Date(current.getFullYear(), current.getMonth(), day));
        const disabled = iso < today || busy.has(iso);
        const selected = iso === from || iso === to || (from && to && iso > from && iso < to);
        html += `<button type="button" class="calendar__day ${selected ? "is-selected" : ""} ${busy.has(iso) ? "is-busy" : ""}" data-date="${iso} ${disabled && iso !== to ? "disabled" : ""}">${day}</button>`;
    }
    calendar.innerHTML = html + "</div>";
}

calendar.addEventListener("click", e => {
    if (e.target.dataset.shift) {
        current.setMonth(current.getMonth() + Number(e.target.dataset.shift));
        render();
    } else if (e.target.dataset.date) {
        pick(e.target.dataset.date);
    }
});

accomodationSelect.addEventListener("change", () => {
    checkInInput.value = "";
    checkOutInput.value = "";
    loadBusy();
});

loadBusy();