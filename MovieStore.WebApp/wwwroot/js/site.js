const filterForm = document.getElementById('filterForm');
const seedInput = document.getElementById('Seed');
const randomSeedBtn = document.getElementById('randomSeedBtn');

filterForm.addEventListener('change', () => {
    filterForm.requestSubmit();
});

randomSeedBtn.addEventListener('click', () => {
    seedInput.value = Math.floor(Math.random() * 10_000_000);
    filterForm.requestSubmit();
});