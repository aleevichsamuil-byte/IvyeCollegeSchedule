// Базовые маршруты REST API
const API_SCHEDULE = '/api/schedule';
const API_DIRECTORY = '/api/directory';

// Кэш справочника колледжа в памяти браузера
let directoryData = { groups: {}, classrooms: {} };

// Инициализация страницы после загрузки DOM
document.addEventListener('DOMContentLoaded', async () => {
    initTabs();
    initEventListeners();
    await loadDirectory();
    await loadSchedule();
});

// Переключение вкладок "Расписание" и "Справочник"
function initTabs() {
    document.querySelectorAll('.tab-btn').forEach(btn => {
        btn.addEventListener('click', () => {
            document.querySelectorAll('.tab-btn').forEach(b => b.classList.remove('active'));
            document.querySelectorAll('.tab-content').forEach(c => c.classList.remove('active'));
            btn.classList.add('active');
            document.getElementById(btn.dataset.tab).classList.add('active');
        });
    });
}

// Вывод всплывающего уведомления об успехе или ошибке
function showAlert(message, type = 'success') {
    const box = document.getElementById('alert-box');
    box.textContent = message;
    box.className = `alert ${type}`;
    setTimeout(() => box.classList.add('hidden'), 4500);
}

// Получение справочника через REST API (GET /api/directory)
async function loadDirectory() {
    try {
        const response = await fetch(API_DIRECTORY);
        directoryData = await response.json();
        populateSelects();
        renderDirectoryLists();
    } catch (err) {
        showAlert('Ошибка загрузки справочника колледжа', 'error');
    }
}

// Заполнение выпадающих списков групп и аудиторий
function populateSelects() {
    const groups = Object.keys(directoryData.groups);
    const groupSelect = document.getElementById('group-select');
    const filterGroup = document.getElementById('filter-group');
    const dirGroupSelect = document.getElementById('dir-group-select');

    const prevDirGroup = dirGroupSelect.value;

    groupSelect.innerHTML = groups.map(g => `<option value="${g}">${g}</option>`).join('');
    filterGroup.innerHTML = `<option value="">Все группы</option>` + groups.map(g => `<option value="${g}">${g}</option>`).join('');
    dirGroupSelect.innerHTML = groups.map(g => `<option value="${g}">${g}</option>`).join('');

    if (prevDirGroup && groups.includes(prevDirGroup)) dirGroupSelect.value = prevDirGroup;

    const rooms = Object.keys(directoryData.classrooms);
    const dirRoomSelect = document.getElementById('dir-room-select');
    const prevDirRoom = dirRoomSelect.value;
    dirRoomSelect.innerHTML = rooms.map(r => `<option value="${r}">Каб. ${r}</option>`).join('');
    if (prevDirRoom && rooms.includes(prevDirRoom)) dirRoomSelect.value = prevDirRoom;

    updateSubjectsDropdown();

    // Собираем все уникальные существующие предметы для автодополнения и выбора из списка
    const allSubjects = new Set([
        ...Object.values(directoryData.groups).flat(),
        ...Object.values(directoryData.classrooms).flat()
    ]);
    const sortedSubjects = Array.from(allSubjects).sort((a, b) => a.localeCompare(b, 'ru'));
    document.getElementById('all-subjects-datalist').innerHTML =
        sortedSubjects.map(s => `<option value="${s}">`).join('');
}

// Фильтрация предметов по выбранной группе и обработка режима ПО
function updateSubjectsDropdown() {
    const type = document.getElementById('type-select').value;
    const group = document.getElementById('group-select').value;
    const subjectSelect = document.getElementById('subject-select');
    const roomSelect = document.getElementById('classroom-select');

    if (type === 'PracticalTraining') {
        subjectSelect.innerHTML = `<option value="ПО">Производственное обучение</option>`;
        subjectSelect.disabled = true;
        roomSelect.innerHTML = `<option value="">Мастерские</option>`;
        roomSelect.disabled = true;
        return;
    }

    subjectSelect.disabled = false;
    roomSelect.disabled = false;

    const subjects = directoryData.groups[group] || [];
    subjectSelect.innerHTML = subjects.map(s => `<option value="${s}">${s}</option>`).join('');
    updateClassroomsDropdown();
}

// Подбор разрешённых аудиторий главного корпуса для выбранного предмета
function updateClassroomsDropdown() {
    const type = document.getElementById('type-select').value;
    if (type === 'PracticalTraining') return;

    const subject = document.getElementById('subject-select').value;
    const roomSelect = document.getElementById('classroom-select');

    const allowedRooms = Object.entries(directoryData.classrooms)
        .filter(([_, subjects]) => subjects.includes(subject))
        .map(([room]) => room);

    if (allowedRooms.length === 0) {
        roomSelect.innerHTML = `<option value="">Нет закреплённого кабинета</option>`;
    } else {
        roomSelect.innerHTML = allowedRooms.map(r => `<option value="${r}">Ауд. ${r}</option>`).join('');
    }
}

// Загрузка расписания через REST API (GET /api/schedule)
async function loadSchedule() {
    const group = document.getElementById('filter-group').value;
    const day = document.getElementById('filter-day').value;

    const params = new URLSearchParams();
    if (group) params.append('group', group);
    if (day) params.append('day', day);

    const response = await fetch(`${API_SCHEDULE}?${params.toString()}`);
    const items = await response.json();
    renderScheduleTable(items);
}

// Отрисовка таблицы расписания
function renderScheduleTable(items) {
    const tbody = document.getElementById('schedule-tbody');
    if (items.length === 0) {
        tbody.innerHTML = `<tr><td colspan="7" style="text-align:center;">Занятий не найдено</td></tr>`;
        return;
    }

    tbody.innerHTML = items.map(item => {
        const isPO = item.type === 'PracticalTraining';
        return `
            <tr>
                <td>${item.dayOfWeek}</td>
                <td>${item.lessonNumber}</td>
                <td><strong>${item.groupName}</strong></td>
                <td>${isPO ? '<span class="badge-po">Производственное</span>' : '<span class="badge-theory">Теория</span>'}</td>
                <td>${item.subject}</td>
                <td>${isPO ? 'Мастерские' : (item.classroom || '—')}</td>
                <td>
                    <button class="btn btn-primary btn-sm" onclick="startEdit('${item.id}')">Изменить</button>
                    <button class="btn btn-warning btn-sm" onclick="startReplace('${item.id}')">Замена</button>
                    <button class="btn btn-danger btn-sm" onclick="deleteLesson('${item.id}')">Удалить</button>
                </td>
            </tr>
        `;
    }).join('');
}

// Отправка данных формы в REST API (POST / PUT / PUT replace)
async function handleScheduleSubmit(e) {
    e.preventDefault();

    const id = document.getElementById('lesson-id').value;
    const mode = document.getElementById('form-mode').value;
    const type = document.getElementById('type-select').value;

    const payload = {
        dayOfWeek: document.getElementById('day-select').value,
        lessonNumber: parseInt(document.getElementById('pair-select').value),
        groupName: document.getElementById('group-select').value,
        type: type,
        subject: type === 'PracticalTraining' ? 'ПО' : document.getElementById('subject-select').value,
        classroom: type === 'PracticalTraining' ? null : document.getElementById('classroom-select').value
    };

    let url = API_SCHEDULE;
    let method = 'POST';

    if (mode === 'edit') {
        url = `${API_SCHEDULE}/${id}`;
        method = 'PUT';
    } else if (mode === 'replace') {
        url = `${API_SCHEDULE}/${id}/replace`;
        method = 'PUT';
    }

    const response = await fetch(url, {
        method: method,
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload)
    });

    if (response.ok) {
        showAlert(mode === 'replace' ? 'Замена в расписании успешно выполнена!' : 'Расписание успешно сохранено!');
        resetForm();
        await loadSchedule();
    } else {
        const err = await response.json();
        showAlert(err.message || 'Ошибка при сохранении занятия', 'error');
    }
}

// Перевод формы в режим редактирования записи
async function startEdit(id) {
    const res = await fetch(`${API_SCHEDULE}/${id}`);
    const item = await res.json();

    document.getElementById('form-title').textContent = 'Редактировать пункт расписания';
    document.getElementById('lesson-id').value = item.id;
    document.getElementById('form-mode').value = 'edit';
    document.getElementById('day-select').value = item.dayOfWeek;
    document.getElementById('pair-select').value = item.lessonNumber;
    document.getElementById('group-select').value = item.groupName;
    document.getElementById('type-select').value = item.type;

    document.getElementById('day-select').disabled = false;
    document.getElementById('pair-select').disabled = false;
    document.getElementById('group-select').disabled = false;

    updateSubjectsDropdown();
    if (item.type === 'Theory') {
        document.getElementById('subject-select').value = item.subject;
        updateClassroomsDropdown();
        document.getElementById('classroom-select').value = item.classroom;
    }

    document.getElementById('cancel-edit-btn').classList.remove('hidden');
}

// Перевод формы в режим оперативной замены занятия
async function startReplace(id) {
    await startEdit(id);
    document.getElementById('form-title').textContent = 'Замена в расписании (выберите новый предмет или ПО)';
    document.getElementById('form-mode').value = 'replace';
    document.getElementById('day-select').disabled = true;
    document.getElementById('pair-select').disabled = true;
    document.getElementById('group-select').disabled = true;
}

// Удаление пункта расписания (DELETE /api/schedule/{id})
async function deleteLesson(id) {
    if (!confirm('Удалить выбранное занятие из расписания?')) return;
    const response = await fetch(`${API_SCHEDULE}/${id}`, { method: 'DELETE' });
    if (response.ok) {
        showAlert('Пункт расписания удалён');
        await loadSchedule();
    }
}

// Сброс формы в исходное состояние создания записи
function resetForm() {
    document.getElementById('form-title').textContent = 'Добавить занятие в расписание';
    document.getElementById('lesson-id').value = '';
    document.getElementById('form-mode').value = 'create';
    document.getElementById('day-select').disabled = false;
    document.getElementById('pair-select').disabled = false;
    document.getElementById('group-select').disabled = false;
    document.getElementById('cancel-edit-btn').classList.add('hidden');
    updateSubjectsDropdown();
}

// Отрисовка списков предметов для выбранной группы и аудитории
function renderDirectoryLists() {
    const selectedGroup = document.getElementById('dir-group-select').value;
    const groupSubjects = directoryData.groups[selectedGroup] || [];
    document.getElementById('group-subjects-list').innerHTML = groupSubjects.map(s => `
        <li class="tag-item">
            <span>${s}</span>
            <button class="tag-remove" onclick="removeSubjectFromGroup('${selectedGroup}', '${s}')">&times;</button>
        </li>
    `).join('');

    const selectedRoom = document.getElementById('dir-room-select').value;
    const roomSubjects = directoryData.classrooms[selectedRoom] || [];
    document.getElementById('room-subjects-list').innerHTML = roomSubjects.map(s => `
        <li class="tag-item">
            <span>${s}</span>
            <button class="tag-remove" onclick="removeSubjectFromRoom('${selectedRoom}', '${s}')">&times;</button>
        </li>
    `).join('');
}

async function removeSubjectFromGroup(group, subject) {
    await fetch(`${API_DIRECTORY}/groups/${encodeURIComponent(group)}/subjects/${encodeURIComponent(subject)}`, { method: 'DELETE' });
    await loadDirectory();
}

async function removeSubjectFromRoom(room, subject) {
    await fetch(`${API_DIRECTORY}/classrooms/${encodeURIComponent(room)}/subjects/${encodeURIComponent(subject)}`, { method: 'DELETE' });
    await loadDirectory();
}

// Привязка обработчиков событий ко всем кнопкам и фильтрам интерфейса
function initEventListeners() {
    document.getElementById('group-select').addEventListener('change', updateSubjectsDropdown);
    document.getElementById('type-select').addEventListener('change', updateSubjectsDropdown);
    document.getElementById('subject-select').addEventListener('change', updateClassroomsDropdown);
    document.getElementById('schedule-form').addEventListener('submit', handleScheduleSubmit);
    document.getElementById('cancel-edit-btn').addEventListener('click', resetForm);

    document.getElementById('filter-group').addEventListener('change', loadSchedule);
    document.getElementById('filter-day').addEventListener('change', loadSchedule);
    document.getElementById('reset-filters-btn').addEventListener('click', () => {
        document.getElementById('filter-group').value = '';
        document.getElementById('filter-day').value = '';
        loadSchedule();
    });

    document.getElementById('dir-group-select').addEventListener('change', renderDirectoryLists);
    document.getElementById('dir-room-select').addEventListener('change', renderDirectoryLists);

    // Добавление и удаление учебной группы
    document.getElementById('add-group-btn').addEventListener('click', async () => {
        const name = document.getElementById('new-group-input').value.trim();
        if (!name) return;
        await fetch(`${API_DIRECTORY}/groups/${encodeURIComponent(name)}`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify([])
        });
        document.getElementById('new-group-input').value = '';
        showAlert(`Группа «${name}» добавлена`);
        await loadDirectory();
    });

    document.getElementById('delete-group-btn').addEventListener('click', async () => {
        const name = document.getElementById('dir-group-select').value;
        if (!name || !confirm(`Удалить группу «${name}»?`)) return;
        const res = await fetch(`${API_DIRECTORY}/groups/${encodeURIComponent(name)}`, { method: 'DELETE' });
        if (res.ok) {
            showAlert(`Группа «${name}» удалена`);
            await loadDirectory();
        } else {
            const err = await res.json();
            showAlert(err.message || 'Невозможно удалить группу', 'error');
        }
    });

    // Привязка предмета к группе
    document.getElementById('add-group-subject-btn').addEventListener('click', async () => {
        const group = document.getElementById('dir-group-select').value;
        const subject = document.getElementById('new-group-subject-input').value.trim();
        if (!group || !subject) return;
        await fetch(`${API_DIRECTORY}/groups/${encodeURIComponent(group)}/subjects`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(subject)
        });
        document.getElementById('new-group-subject-input').value = '';
        showAlert(`Предмет «${subject}» привязан к группе ${group}`);
        await loadDirectory();
    });

    // Добавление и удаление аудитории
    document.getElementById('add-room-btn').addEventListener('click', async () => {
        const room = document.getElementById('new-room-input').value.trim();
        if (!room) return;
        await fetch(`${API_DIRECTORY}/classrooms/${encodeURIComponent(room)}`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify([])
        });
        document.getElementById('new-room-input').value = '';
        showAlert(`Аудитория ${room} добавлена`);
        await loadDirectory();
    });

    document.getElementById('delete-room-btn').addEventListener('click', async () => {
        const room = document.getElementById('dir-room-select').value;
        if (!room || !confirm(`Удалить аудиторию ${room}?`)) return;
        const res = await fetch(`${API_DIRECTORY}/classrooms/${encodeURIComponent(room)}`, { method: 'DELETE' });
        if (res.ok) {
            showAlert(`Аудитория ${room} удалена`);
            await loadDirectory();
        } else {
            const err = await res.json();
            showAlert(err.message || 'Невозможно удалить аудиторию', 'error');
        }
    });

    // Сопоставление предмета с аудиторией
    document.getElementById('add-room-subject-btn').addEventListener('click', async () => {
        const room = document.getElementById('dir-room-select').value;
        const subject = document.getElementById('new-room-subject-input').value.trim();
        if (!room || !subject) return;
        await fetch(`${API_DIRECTORY}/classrooms/${encodeURIComponent(room)}/subjects`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(subject)
        });
        document.getElementById('new-room-subject-input').value = '';
        showAlert(`Предмет «${subject}» сопоставлен с аудиторией ${room}`);
        await loadDirectory();
    });
}
