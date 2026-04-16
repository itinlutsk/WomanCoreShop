



const PAGE_SIZE_DEFAULT = 20;

const API_BASE = '';

let products = [];
let categories = [];
let activeFilter = null;
let currentPage = 1;
let deleteTargetId = null;

function pageSize() {
    return parseInt(document.getElementById('perPageSel')?.value) || PAGE_SIZE_DEFAULT;
}

/* ─── API ─── */
async function apiFetch(path, opts = {}) {
    try {
        const res = await fetch(API_BASE + path, {
            headers: { 'Content-Type': 'application/json' },
            ...opts
        });
        return res.ok ? res.json() : null;
    } catch {
        return null;
    }
}

/* ─── LOAD ─── */
async function loadData() {
    const [prods, cats] = await Promise.all([
        apiFetch('/api/products'),
        apiFetch('/api/categories')
    ]);

    products = Array.isArray(prods) ? prods : [];
    categories = Array.isArray(cats) ? cats : [];
}

/* ─── HELPERS ─── */
function getCatName(id) {
    const c = categories.find(c => c.id == id);
    return c ? c.name : '—';
}

function escHtml(s) {
    return String(s || '')
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;');
}

function fmtPrice(p) {
    return p ? p.toLocaleString('uk-UA') + '\u00a0₴' : '';
}

/* ─── FILTERS ─── */
function buildFilterChips() {
    const usedIds = [...new Set(products.map(p => p.categoryId))];

    const chips = [
        { id: null, name: 'Всі' },
        ...categories.filter(c => usedIds.includes(c.id))
    ];

    document.getElementById('filterChips').innerHTML = chips.map(c => `
    <button class="filter-chip${c.id === activeFilter ? ' active' : ''}"
      onclick="setFilter(${c.id === null ? 'null' : `'${c.id}'`})">
      ${escHtml(c.name)}
    </button>`).join('');
}

function setFilter(catId) {
    activeFilter = catId;
    currentPage = 1;
    buildFilterChips();
    renderTable();
}

/* ─── FILTERED ─── */
function getFiltered() {
    const q = (document.getElementById('prodSearch')?.value || '').toLowerCase();

    return products.filter(p =>
        p.name.toLowerCase().includes(q) &&
        (activeFilter === null || p.categoryId == activeFilter)
    );
}

/* ─── TABLE ─── */
function renderTable() {
    const filtered = getFiltered();
    const ps = pageSize();
    const pages = Math.max(1, Math.ceil(filtered.length / ps));

    if (currentPage > pages) currentPage = pages;

    const slice = filtered.slice((currentPage - 1) * ps, currentPage * ps);

    const tbody = document.getElementById('prodTbody');
    const empty = document.getElementById('prodEmpty');
    const pagRow = document.getElementById('paginationRow');

    if (filtered.length === 0) {
        tbody.innerHTML = '';
        empty.style.display = 'block';
        pagRow.style.display = 'none';
        return;
    }

    empty.style.display = 'none';

    tbody.innerHTML = slice.map(p => {

        const mainPhoto = (p.photos && p.photos.length > 0)
            ? p.photos[0]
            : null;

        const thumb = mainPhoto
            ? `<img class="prod-thumb" src="${escHtml(mainPhoto)}" onerror="this.remove()">`
            : `<div class="prod-thumb-ph"><i class="bi bi-image"></i></div>`;

        const sp = p.salePrice ?? 0;
        const hasSale = sp > 0;

        const pricePart = `
      <div class="price-cell">
        <span class="price-full${hasSale ? ' has-sale' : ''}" id="pf-${p.id}">
          ${fmtPrice(p.price)}
        </span>
        <div class="price-sale-row">
          <span class="sale-label">акц.</span>
          <input type="number"
            class="sale-input${hasSale ? ' active' : ''}"
            value="${sp}"
            min="0"
            onchange="updateSalePrice('${p.id}', this)">
          <span class="sale-unit">₴</span>
        </div>
      </div>`;

        const dot = p.colorHex
            ? `<span class="color-dot" style="background:${escHtml(p.colorHex)}" title="${escHtml(p.colorName || '')}"></span>`
            : '';

        return `
    <tr>
      <td>${thumb}</td>

      <td>
        ${escHtml(p.name)}
        <div>
          <span class="badge-tag ${p.isNew ? 'new-active' : ''}"
            onclick="toggleTag('${p.id}','isNew')">NEW</span>

          <span class="badge-tag ${p.isTop ? 'top-active' : ''}"
            onclick="toggleTag('${p.id}','isTop')">TOP</span>
        </div>
      </td>

      <td>${pricePart}</td>

      <td>${dot}</td>

      <td>${escHtml(getCatName(p.categoryId))}</td>

      <td>
        <input type="checkbox"
          ${p.active ? 'checked' : ''}
          onchange="toggleStatus('${p.id}', this.checked)">
      </td>

      <td>
        <button onclick="openDeleteModal('${p.id}')">
          🗑
        </button>
      </td>
    </tr>`;
    }).join('');

    renderPagination(pages, filtered.length);
}

/* ─── PAGINATION ─── */
function renderPagination(pages, total) {
    const row = document.getElementById('paginationRow');

    if (pages <= 1) {
        row.style.display = 'none';
        return;
    }

    row.style.display = 'flex';

    let html = '';

    for (let i = 1; i <= pages; i++) {
        html += `
      <button class="${i === currentPage ? 'active' : ''}"
        onclick="goPage(${i})">${i}</button>`;
    }

    row.innerHTML = html;
}

function goPage(n) {
    currentPage = n;
    renderTable();
}

/* ─── STATS ─── */
function updateStats() {
    document.getElementById('statTotal').textContent = products.length;
    document.getElementById('statActive').textContent = products.filter(p => p.active).length;
    document.getElementById('statHidden').textContent = products.filter(p => !p.active).length;

    const uniqueColors = new Set(products.map(p => p.colorHex)).size;
    document.getElementById('statColors').textContent = uniqueColors;
}

/* ─── UPDATE ─── */
async function updateSalePrice(id, input) {
    const val = parseFloat(input.value) || 0;

    const p = products.find(p => p.id === id);
    if (!p) return;

    p.salePrice = val > 0 ? val : null;

    await apiFetch(`/api/products/${id}`, {
        method: 'PUT',
        body: JSON.stringify(p)
    });

    renderTable();
}

async function toggleStatus(id, isActive) {
    const p = products.find(p => p.id === id);
    if (!p) return;

    p.active = isActive;

    await apiFetch(`/api/products/${id}`, {
        method: 'PUT',
        body: JSON.stringify(p)
    });

    updateStats();
}

async function toggleTag(id, tag) {
    const p = products.find(p => p.id === id);
    if (!p) return;

    p[tag] = !p[tag];

    await apiFetch(`/api/products/${id}`, {
        method: 'PUT',
        body: JSON.stringify(p)
    });

    renderTable();
}

/* ─── DELETE ─── */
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

    await apiFetch(`/api/products/${deleteTargetId}`, {
        method: 'DELETE'
    });

    products = products.filter(p => p.id !== deleteTargetId);

    closeDeleteModal();
    renderTable();
    updateStats();
}

/* ─── UI ─── */
function toggleSidebar() {
    document.getElementById('adminSidebar').classList.toggle('open');
}

/* ─── INIT ─── */
(async () => {
    await loadData();
    updateStats();
    buildFilterChips();
    renderTable();
})();
