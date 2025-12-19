 // Выбор строки в таблице
function selectRow(row) {
    // Снимаем выделение со всех строк
    document.querySelectorAll('#cpuTable tbody tr').forEach(r => {
        r.classList.remove('table-primary');
    });

    // Выделяем выбранную строку
    row.classList.add('table-primary');

    // Заполняем форму данными выбранного процессора
    const cpuId = row.getAttribute('data-id');
    if (cpuId) {
        loadCPUData(cpuId);
    }
}

// Загрузка данных процессора для редактирования
async function loadCPUData(id) {
        try {
            const response = await fetch(`@Url.Action("GetCPU", "CPU")/${id}`);
if (!response.ok) throw new Error('Ошибка загрузки данных');

const cpu = await response.json();

// Заполнение формы
document.getElementById('formTitle').textContent = 'Редактирование процессора';
document.getElementById('cpuId').value = cpu.id;
document.getElementById('name').value = cpu.name;
document.getElementById('manufacturer').value = cpu.manufacturer;
document.getElementById('model').value = cpu.model;
document.getElementById('socketName').value = cpu.socketName;
document.getElementById('ramTypeId').value = cpu.ramTypeID;
document.getElementById('countCores').value = cpu.countCores;
document.getElementById('countThreads').value = cpu.countThreads;
document.getElementById('baseFrequency').value = cpu.baseFrequency;
document.getElementById('price').value = cpu.price;

// Сброс валидации
resetValidation();

// Прокрутка к форме
document.querySelector('.col-lg-4').scrollIntoView({behavior: 'smooth' });

        } catch (error) {
    console.error('Ошибка при загрузке данных:', error);
showAlert('Не удалось загрузить данные процессора', 'danger');
        }
    }

// Редактирование процессора (обработчик кнопки)
function editCPU(id, event) {
    event.stopPropagation(); // Предотвращаем всплытие события
const row = document.querySelector(`tr[data-id="${id}"]`);
if (row) {
    selectRow(row);
        }
    }

// Сброс формы
function resetForm() {
    document.getElementById('formTitle').textContent = 'Добавление процессора';
document.getElementById('cpuForm').reset();
document.getElementById('cpuId').value = '0';
document.getElementById('ramTypeId').selectedIndex = 0;

        // Снимаем выделение строк
        document.querySelectorAll('#cpuTable tbody tr').forEach(r => {
    r.classList.remove('table-primary');
        });

resetValidation();
    }

// Сброс валидации
function resetValidation() {
    document.querySelectorAll('.is-invalid').forEach(el => el.classList.remove('is-invalid'));
document.getElementById('cpuForm').classList.remove('was-validated');
    }

// Поиск в таблице
function searchCPUs() {
        const searchTerm = document.getElementById('searchInput').value.toLowerCase();
const rows = document.querySelectorAll('#cpuTable tbody tr');
let visibleCount = 0;

        rows.forEach(row => {
            const cpuName = row.cells[0].textContent.toLowerCase();
if (cpuName.includes(searchTerm)) {
    row.style.display = '';
visibleCount++;
            } else {
    row.style.display = 'none';
            }
        });

// Показать сообщение, если ничего не найдено
const tbody = document.querySelector('#cpuTable tbody');
if (visibleCount === 0 && searchTerm !== '') {
            if (!tbody.querySelector('.no-results')) {
                const noResultsRow = document.createElement('tr');
noResultsRow.className = 'no-results';
noResultsRow.innerHTML = `
<td colspan="8" class="text-center py-4 text-muted">
    <i class="fas fa-search fa-2x mb-3"></i>
    <p class="mb-0">По запросу "${searchTerm}" ничего не найдено</p>
</td>
`;
tbody.appendChild(noResultsRow);
            }
        } else {
            const noResultsRow = tbody.querySelector('.no-results');
if (noResultsRow) {
    noResultsRow.remove();
            }
        }
    }

// Очистка поиска
function clearSearch() {
    window.location.href = '@Url.Action("Index", "CPU")';
    }

// Показать модальное окно удаления
function showDeleteModal(id, name, event) {
    event.stopPropagation(); // Предотвращаем всплытие события

document.getElementById('cpuNameToDelete').textContent = name;
document.getElementById('cpuIdToDelete').value = id;

const modal = new bootstrap.Modal(document.getElementById('deleteModal'));
modal.show();
    }

// Подтверждение удаления
function confirmDelete() {
        const id = document.getElementById('cpuIdToDelete').value;
document.getElementById('deleteId').value = id;
document.getElementById('deleteForm').submit();
    }

// Валидация формы при отправке
document.getElementById('cpuForm').addEventListener('submit', function(event) {
        if (!this.checkValidity()) {
    event.preventDefault();
event.stopPropagation();
        }
this.classList.add('was-validated');
    });

// Поиск при вводе в реальном времени
document.getElementById('searchInput').addEventListener('input', searchCPUs);

// Обработка Enter для поиска с перезагрузкой страницы
document.getElementById('searchInput').addEventListener('keypress', function(e) {
        if (e.key === 'Enter') {
    e.preventDefault();
const searchTerm = this.value;
if (searchTerm.trim()) {
    window.location.href = '@Url.Action("Index", "CPU")' + '?search=' + encodeURIComponent(searchTerm);
            } else {
    window.location.href = '@Url.Action("Index", "CPU")';
            }
        }
    });

// Инициализация при загрузке страницы
document.addEventListener('DOMContentLoaded', function() {
    // Если есть выбранный CPU (после неудачной валидации или редактирования)
    @if (Model.CurrentCPU != null && Model.CurrentCPU.ID > 0)
{
    <text>
        document.getElementById('formTitle').textContent = 'Редактирование процессора';
        // Выделяем строку в таблице
        const selectedRow = document.querySelector(`tr[data-id="${Model.CurrentCPU.ID}"]`);
        if (selectedRow) {
            selectedRow.classList.add('table-primary');
        // Прокручиваем к выделенной строке
        selectedRow.scrollIntoView({behavior: 'smooth', block: 'center' });
                }
    </text>
}

        // Фокус на поле поиска
document.getElementById('searchInput').focus();

// Инициализация поиска
searchCPUs();
    });

// Функция показа уведомления
function showAlert(message, type) {
        const alertDiv = document.createElement('div');
alertDiv.className = `alert alert-${type} alert-dismissible fade show position-fixed top-0 end-0 m-3`;
alertDiv.style.zIndex = '1050';
alertDiv.innerHTML = `
${message}
<button type="button" class="btn-close" data-bs-dismiss="alert"></button>
`;

document.body.appendChild(alertDiv);

        setTimeout(() => {
            const bsAlert = new bootstrap.Alert(alertDiv);
bsAlert.close();
        }, 3000);
    }