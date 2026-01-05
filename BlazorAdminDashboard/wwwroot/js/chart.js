window.renderChart = () => {
    const ctx = document.getElementById('myChart');
    new Chart(ctx, {
        type: 'bar',
        data: {
            labels: ['Users', 'Orders', 'Revenue'],
            datasets: [{
                data: [120, 340, 75000]
            }]
        }
    });
};
