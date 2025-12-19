// Выбор строки в таблице
function selectRow(row) {
    // Снимаем выделение со всех строк
    document.querySelectorAll('#ItemTable tbody tr').forEach(r => {
        r.classList.remove('table-primary');
    });

    // Выделяем выбранную строку
    row.classList.add('table-primary');

    // Заполняем форму данными выбранного процессора
    const itemId = row.getAttribute('data-id');
    if (itemId) {
        loaditemData(itemId);
    }
}

// Загрузка данных процессора для редактирования
async function loadItemData(id) {
    try {
        const response = await fetch(`@Url.Action("GetItem", "Drive")/${id}`);
        if (!response.ok) throw new Error('Ошибка загрузки данных');

        const item = await response.json();

        // Заполнение формы
        document.getElementById('formTitle').textContent = 'Редактирование';
        document.getElementById('itemId').value = item.id;
        document.getElementById('name').value = item.name;
        document.getElementById('manufacturer').value = item.manufacturer;
        document.getElementById('model').value = item.model;
        document.getElementById('capacity').value = item.capacity;
        document.getElementById('speedDataTransfer').value = item.speedData;
        document.getElementById('connectionInterface').value = item.connectionInterface;
        document.getElementById('price').value = item.price;

        // Сброс валидации
        resetValidation();

        // Прокрутка к форме
        document.querySelector('.col-lg-4').scrollIntoView({ behavior: 'smooth' });

    } catch (error) {
        console.error('Ошибка при загрузке данных:', error);
        showAlert('Не удалось загрузить данные', 'danger');
    }
}

// Редактирование процессора (обработчик кнопки)
function editItem(id, event) {
    event.stopPropagation(); // Предотвращаем всплытие события
    const row = document.querySelector(`tr[data-id="${id}"]`);
    if (row) {
        selectRow(row);
    }
}

// Сброс формы
function resetForm() {
    document.getElementById('formTitle').textContent = 'Добавление комплектующего';
    document.getElementById('ItemForm').reset();
    document.getElementById('itemId').value = '0';

    // Снимаем выделение строк
    document.querySelectorAll('#ItemTable tbody tr').forEach(r => {
        r.classList.remove('table-primary');
    });

    resetValidation();
}

// Сброс валидации
function resetValidation() {
    document.querySelectorAll('.is-invalid').forEach(el => el.classList.remove('is-invalid'));
    document.getElementById('ItemForm').classList.remove('was-validated');
}

// Поиск в таблице
function searcItems() {
    const searchTerm = document.getElementById('searchInput').value.toLowerCase();
    const rows = document.querySelectorAll('#ItemTable tbody tr');
    let visibleCount = 0;

    rows.forEach(row => {
        const itemName = row.cells[0].textContent.toLowerCase();
        if (itemName.includes(searchTerm)) {
            row.style.display = '';
            visibleCount++;
        } else {
            row.style.display = 'none';
        }
    });

    // Показать сообщение, если ничего не найдено
    const tbody = document.querySelector('#ItemTable tbody');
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
    window.location.href = '@Url.Action("Index", "Drive")';
}

// Показать модальное окно удаления
function showDeleteModal(id, name, event) {
    event.stopPropagation(); // Предотвращаем всплытие события

    document.getElementById('itemNameToDelete').textContent = name;
    document.getElementById('itemIdToDelete').value = id;

    const modal = new bootstrap.Modal(document.getElementById('deleteModal'));
    modal.show();
}

// Подтверждение удаления
function confirmDelete() {
    const id = document.getElementById('itemIdToDelete').value;
    document.getElementById('deleteId').value = id;
    document.getElementById('deleteForm').submit();
}

// Валидация формы при отправке
document.getElementById('ItemForm').addEventListener('submit', function (event) {
    if (!this.checkValidity()) {
        event.preventDefault();
        event.stopPropagation();
    }
    this.classList.add('was-validated');
});

// Поиск при вводе в реальном времени
document.getElementById('searchInput').addEventListener('input', searchItems);

// Обработка Enter для поиска с перезагрузкой страницы
document.getElementById('searchInput').addEventListener('keypress', function (e) {
    if (e.key === 'Enter') {
        e.preventDefault();
        const searchTerm = this.value;
        if (searchTerm.trim()) {
            window.location.href = '@Url.Action("Index", "Drive")' + '?search=' + encodeURIComponent(searchTerm);
        } else {
            window.location.href = '@Url.Action("Index", "Drive")';
        }
    }
});

// Инициализация при загрузке страницы
document.addEventListener('DOMContentLoaded', function () {
    // Если есть выбранный Item (после неудачной валидации или редактирования)
    @if (Model.SelectedItem != null && Model.SelectedItem.ID > 0) {
        <text>
            document.getElementById('formTitle').textContent = 'Редактирование процессора';
            // Выделяем строку в таблице
            const selectedRow = document.querySelector(`tr[data-id="${Model.SelectedItem.ID}"]`);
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
    searchItems();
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