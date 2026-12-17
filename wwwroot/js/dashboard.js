fetch('/api/assets/summary')
    .then(response => {
        if (!response.ok) throw new Error('Unable to load equipment overview.');
        return response.json();
    })
    .then(data => {
        for (const key of ['total', 'available', 'assigned', 'repair']) {
            document.getElementById('summary-' + key).textContent = data[key];
        }
    })
    .catch(error => document.getElementById('summary-error').textContent = error.message);
