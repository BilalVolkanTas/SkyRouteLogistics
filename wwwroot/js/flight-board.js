(() => {
  const status = document.getElementById('status');
  const board = document.getElementById('board');
  const rows = document.getElementById('flights');
  const number = new Intl.NumberFormat('tr-TR');

  function cell(text, className) {
    const td = document.createElement('td');
    td.textContent = text;
    if (className) td.className = className;
    return td;
  }

  function showMessage(text) {
    status.textContent = text;
    status.hidden = false;
    board.hidden = true;
  }

  async function load() {
    showMessage('Yükleniyor…');
    try {
      const response = await fetch('/api/flights');
      if (!response.ok) throw new Error(`HTTP ${response.status}`);
      const flights = await response.json();

      if (flights.length === 0) {
        showMessage('Henüz uçuş eklenmemiş.');
        return;
      }

      rows.replaceChildren(...flights.map((flight) => {
        const tr = document.createElement('tr');
        tr.append(
          cell(flight.flightNumber, 'fw-bold'),
          cell(flight.departure),
          cell(flight.destination),
          cell(number.format(flight.containerCount), 'text-end'),
          cell(number.format(flight.totalWeight), 'text-end'),
        );
        return tr;
      }));
      status.hidden = true;
      board.hidden = false;
    } catch (error) {
      console.error(error);
      showMessage('Uçuşlar yüklenemedi. Lütfen tekrar deneyin.');
    }
  }

  document.getElementById('refresh').addEventListener('click', load);
  load();
})();
