const API_URL = '/AdminCategory';

let categories = [];
let deleteTargetId = null;
let selectedFile = null;

/* =========================
   LOAD CATEGORIES
========================= */
async function loadCategories() {
    const res = await fetch(`${API_URL}/GetAll`);
    categories = await res.json();

    renderTable();
}

/* =========================
   RENDER TABLE
========================= */
function renderTable() {

    const query = (document.getElementById('catSearch')?.value || '').toLowerCase();

    const filtered = categories.filter(c =>
        c.name.toLowerCase().includes(query)
    );

    const grid = document.getElementById('catGrid');
    const empty = document.getElementById('catEmptyState');

    if (!filtered.length) {
        grid.innerHTML = '';
        empty.style.display = 'block';
        updateStats();
        return;
    }

    empty.style.display = 'none';

    grid.innerHTML = filtered.map(cat => `
        <div class="cat-card">

            <div class="cat-card-img">

                ${cat.image ? `
                    <img src="${cat.image}" alt="${cat.name}">
                ` : ''}

                <div class="cat-card-status">
                    <span class="${cat.visible ? 'badge-active' : 'badge-hidden'}">
                        ${cat.visible ? 'Активна' : 'Прихована'}
                    </span>
                </div>

                <div class="cat-card-actions">
                    <button class="cat-card-btn" onclick="openEditModal('${cat.id}')">
                        <i class="bi bi-pencil"></i>
                    </button>

                    <button class="cat-card-btn danger" onclick="openDeleteModal('${cat.id}')">
                        <i class="bi bi-trash3"></i>
                    </button>
                </div>

            </div>

            <div class="cat-card-body">
                <div class="cat-card-name">${cat.name}</div>
            </div>

        </div>
    `).join('');

    updateStats();
}

/* =========================
   STATS
========================= */
function updateStats() {
    document.getElementById('statTotal').textContent = categories.length;
    document.getElementById('statActive').textContent = categories.filter(c => c.visible).length;
    document.getElementById('statHidden').textContent = categories.filter(c => !c.visible).length;
}

/* =========================
   ADD MODAL
========================= */
function openAddModal() {

    document.getElementById('modalTitle').textContent = 'Додати категорію';

    document.getElementById('editId').value = '';
    document.getElementById('fName').value = '';
    document.getElementById('fActive').checked = true;

    selectedFile = null;

    document.getElementById('fImage').value = '';
    document.getElementById('photoPreview').style.display = 'none';

    document.getElementById('catModal').classList.add('open');
}

/* =========================
   EDIT MODAL
========================= */
function openEditModal(id) {

    const cat = categories.find(c => c.id == id);
    if (!cat) return;

    document.getElementById('modalTitle').textContent = 'Редагувати категорію';

    document.getElementById('editId').value = cat.id;
    document.getElementById('fName').value = cat.name;
    document.getElementById('fActive').checked = cat.visible;

    selectedFile = null;
    document.getElementById('fImage').value = '';

    const preview = document.getElementById('photoPreview');

    if (cat.image) {
        preview.src = cat.image;
        preview.style.display = 'block';
    } else {
        preview.style.display = 'none';
    }

    document.getElementById('catModal').classList.add('open');
}

function closeModal() {
    document.getElementById('catModal').classList.remove('open');
}

/* =========================
   IMAGE PREVIEW
========================= */
function previewImage(event) {

    const file = event.target.files[0];
    selectedFile = file;

    const preview = document.getElementById('photoPreview');

    if (!file) {
        preview.style.display = 'none';
        return;
    }

    const reader = new FileReader();

    reader.onload = e => {
        preview.src = e.target.result;
        preview.style.display = 'block';
    };

    reader.readAsDataURL(file);
}

/* =========================
   SAVE (CREATE / UPDATE)
========================= */
async function saveCategory() {

    const id = document.getElementById('editId').value;
    const name = document.getElementById('fName').value.trim();
    const visible = document.getElementById('fActive').checked;

    if (!name) {
        showToast('Введіть назву категорії', 'error');
        return;
    }

    const formData = new FormData();
    formData.append("name", name);
    formData.append("visible", visible);

    if (selectedFile) {
        formData.append("image", selectedFile);
    }

    let url = '';

    if (id) {
        url = `${API_URL}/Update`;
        formData.append("id", id);
    } else {
        url = `${API_URL}/Create`;
    }

    await fetch(url, {
        method: 'POST',
        body: formData
    });

    closeModal();
    selectedFile = null;

    showToast(id ? 'Категорію оновлено' : 'Категорію додано');

    await loadCategories();
}

/* =========================
   DELETE
========================= */
function openDeleteModal(id) {
    deleteTargetId = id;
    document.getElementById('deleteModal').classList.add('open');
}

function closeDeleteModal() {
    deleteTargetId = null;
    document.getElementById('deleteModal').classList.remove('open');
}

async function confirmDelete() {

    if (!deleteTargetId) return;

    await fetch(`${API_URL}/Delete/${deleteTargetId}`, {
        method: 'POST'
    });

    deleteTargetId = null;
    closeDeleteModal();

    showToast('Категорію видалено');

    await loadCategories();
}

/* =========================
   TOAST
========================= */
function showToast(msg, type = 'success') {

    const t = document.getElementById('toast');

    t.querySelector('i').className =
        type === 'error'
            ? 'bi bi-x-circle-fill'
            : 'bi bi-check-circle-fill';

    document.getElementById('toastMsg').textContent = msg;

    t.className = 'admin-toast ' + type + ' show';

    setTimeout(() => t.classList.remove('show'), 3000);
}

/* =========================
   INIT
========================= */
document.addEventListener('DOMContentLoaded', () => {
    loadCategories();
});