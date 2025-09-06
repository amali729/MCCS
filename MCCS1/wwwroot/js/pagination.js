const rowsPerPage = 5; // Number of rows per page
const table = document.getElementById("childrenTable");
const tableBody = document.getElementById("tableBody");
const paginationControls = document.getElementById("paginationControls");
const rows = Array.from(tableBody.rows);
const totalPages = Math.ceil(rows.length / rowsPerPage);
let currentPage = 1;

function renderPage(page) {
    const start = (page - 1) * rowsPerPage;
    const end = start + rowsPerPage;
    const visibleRows = rows.slice(start, end);

    // Clear the table body
    tableBody.innerHTML = "";

    // Add the visible rows to the table
    visibleRows.forEach(row => tableBody.appendChild(row));

    // Update the pagination controls
    renderPaginationControls();
}

function renderPaginationControls() {
    let controls = "";

    for (let i = 1; i <= totalPages; i++) {
        controls += `<button class="btn btn-sm btn-outline-secondary mx-1" onclick="renderPage(${i})">${i}</button>`;
    }

    paginationControls.innerHTML = controls;
}

// Initial render
renderPage(currentPage);
// البحث في الجدول
function searchTable() {
    const input = document.getElementById('searchInput');
    const filter = input.value.toLowerCase();
    const rows = document.getElementById('childrenTable').getElementsByTagName('tr');

    for (let i = 1; i < rows.length; i++) {  // بدءًا من السطر الأول بعد العنوان
        const row = rows[i];
        let cells = row.getElementsByTagName('td');
        let matchFound = false;

        // البحث في الأعمدة المطلوبة (الاسم الأول والاسم الأخير مثلاً)
        if (cells) {
            const fname = cells[0].textContent.toLowerCase();
            const lname = cells[2].textContent.toLowerCase();

            if (fname.indexOf(filter) > -1 || lname.indexOf(filter) > -1) {
                matchFound = true;
            }
        }

        // إظهار أو إخفاء الصف بناءً على وجود تطابق
        if (matchFound) {
            row.style.display = "";
        } else {
            row.style.display = "none";
        }
    }
}
